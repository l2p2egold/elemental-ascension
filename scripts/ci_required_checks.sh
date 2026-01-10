#!/usr/bin/env bash
set -euo pipefail

usage() {
  cat <<'USAGE'
usage: scripts/ci_required_checks.sh [--green] [--timeout SECONDS] [--interval SECONDS] <PR_NUMBER>

Checks that required check-run NAMES exist on the PR head SHA:
  - checks
  - e2e
  - build

With --green, waits until required check-runs are completed and successful.

Defaults:
  --timeout  600
  --interval 5
USAGE
}

REQUIRE_GREEN=0
TIMEOUT=600
INTERVAL=5

while [[ $# -gt 0 ]]; do
  case "$1" in
    --green) REQUIRE_GREEN=1; shift ;;
    --timeout) TIMEOUT="${2:-}"; shift 2 ;;
    --interval) INTERVAL="${2:-}"; shift 2 ;;
    -h|--help) usage; exit 0 ;;
    *) break ;;
  esac
done

PR="${1:-}"
if [[ -z "$PR" || ! "$PR" =~ ^[0-9]+$ ]]; then
  echo "FAIL: PR number required (numeric)." >&2
  usage >&2
  exit 2
fi

need=("checks" "e2e" "build")

if ! command -v jq >/dev/null 2>&1; then
  echo "FAIL: jq is required (brew install jq)" >&2
  exit 2
fi

OWNER_REPO="$(gh repo view --json nameWithOwner --jq .nameWithOwner)"
SHA="$(gh pr view "$PR" --repo "$OWNER_REPO" --json headRefOid --jq .headRefOid)"

echo "[ci_required_checks] repo=$OWNER_REPO pr=$PR sha=$SHA"
echo "[ci_required_checks] require_green=$REQUIRE_GREEN timeout=${TIMEOUT}s interval=${INTERVAL}s"

deadline=$(( $(date +%s) + TIMEOUT ))

fetch_rows() {
  gh api "repos/$OWNER_REPO/commits/$SHA/check-runs" \
    -H "Accept: application/vnd.github+json" \
    --jq '[.check_runs[] | {name, status, conclusion}]'
}

is_good_conclusion() {
  case "$1" in
    success|neutral|skipped) return 0 ;;
    *) return 1 ;;
  esac
}

while :; do
  now=$(date +%s)
  if (( now > deadline )); then
    echo "FAIL: timed out waiting for required check-runs." >&2
    rows="$(fetch_rows || echo '[]')"
    echo "$rows" | jq -r '.[] | "\(.name): \(.status)/\(.conclusion // "null")"' | sort -u | sed 's/^/  - /' >&2
    exit 1
  fi

  rows="$(fetch_rows || echo '[]')"

  missing=0
  bad=0

  # Print current state (dedup)
  echo "[ci_required_checks] required check-run status:"
  for n in "${need[@]}"; do
    hit="$(echo "$rows" | jq -r --arg n "$n" '.[] | select(.name==$n) | @base64' | head -n1 || true)"
    if [[ -z "$hit" ]]; then
      echo "  - $n: MISSING"
      missing=1
      continue
    fi

    dec() { echo "$1" | base64 --decode; }
    status="$(dec "$hit" | jq -r .status)"
    concl="$(dec "$hit" | jq -r '.conclusion // "null"')"
    echo "  - $n: $status/$concl"

    if [[ "$REQUIRE_GREEN" -eq 1 ]]; then
      [[ "$status" == "completed" ]] || bad=1
      is_good_conclusion "$concl" || bad=1
    fi
  done

  if [[ "$missing" -ne 0 ]]; then
    echo "[ci_required_checks] waiting: required check-run names not all present yet..."
    sleep "$INTERVAL"
    continue
  fi

  if [[ "$REQUIRE_GREEN" -eq 1 ]]; then
    if [[ "$bad" -ne 0 ]]; then
      echo "[ci_required_checks] waiting: required checks not green yet..."
      sleep "$INTERVAL"
      continue
    fi
    echo "OK: required checks green."
    exit 0
  fi

  echo "OK: required check-run names present."
  exit 0
done
