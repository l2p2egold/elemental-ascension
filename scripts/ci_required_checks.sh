#!/usr/bin/env bash
set -euo pipefail

if ! command -v jq >/dev/null 2>&1; then
  echo "FAIL: jq is required (brew install jq)" >&2
  exit 2
fi

TIMEOUT=180
INTERVAL=3
REQUIRE_GREEN=0

usage() {
  cat <<'USAGE' >&2
usage: scripts/ci_required_checks.sh [--timeout SEC] [--interval SEC] [--green] <PR_NUMBER>

Checks that required GitHub check-runs exist for the PR head SHA.
By default it waits up to 180s for check-runs to appear.
With --green it also requires required checks to be completed + successful.
USAGE
  exit 2
}

while [[ $# -gt 0 ]]; do
  case "$1" in
    --timeout) TIMEOUT="${2:-}"; shift 2 ;;
    --interval) INTERVAL="${2:-}"; shift 2 ;;
    --green) REQUIRE_GREEN=1; shift ;;
    -h|--help) usage ;;
    --) shift; break ;;
    -*) echo "FAIL: unknown flag: $1" >&2; usage ;;
    *) break ;;
  esac
done

PR="${1:-}"
[[ -n "$PR" ]] || usage

need=("checks" "e2e" "build")

OWNER_REPO="$(gh repo view --json nameWithOwner --jq .nameWithOwner)"
SHA="$(gh pr view "$PR" --repo "$OWNER_REPO" --json headRefOid --jq .headRefOid)"

echo "[ci_required_checks] repo=$OWNER_REPO pr=$PR sha=$SHA"
echo "[ci_required_checks] waiting for check-runs (timeout=${TIMEOUT}s interval=${INTERVAL}s)..."

deadline=$(( $(date +%s) + TIMEOUT ))

while :; do
  count="$(gh api "repos/$OWNER_REPO/commits/$SHA/check-runs" \
    -H "Accept: application/vnd.github+json" \
    --jq '.total_count' 2>/dev/null || echo 0)"

  if [[ "$count" -gt 0 ]]; then
    break
  fi

  now="$(date +%s)"
  if [[ "$now" -ge "$deadline" ]]; then
    echo "FAIL: no check-runs appeared within ${TIMEOUT}s for sha=$SHA" >&2
    exit 1
  fi
  sleep "$INTERVAL"
done

rows="$(gh api "repos/$OWNER_REPO/commits/$SHA/check-runs" \
  -H "Accept: application/vnd.github+json" \
  --jq '[.check_runs[] | {name, status, conclusion}]')"

echo "[ci_required_checks] check-runs:"
echo "$rows" | jq -r '.[] | "  - \(.name): \(.status)/\(.conclusion // "null")"' | sort -u

missing=0
bad=0

for n in "${need[@]}"; do
  hit="$(echo "$rows" | jq -r --arg n "$n" '.[] | select(.name==$n) | @base64' | head -n1 || true)"
  if [[ -z "$hit" ]]; then
    echo "  - $n: MISSING" >&2
    missing=1
    continue
  fi

  dec() { echo "$1" | base64 --decode; }
  status="$(dec "$hit" | jq -r .status)"
  concl="$(dec "$hit" | jq -r '.conclusion // "null"')"
  echo "  - $n: $status/$concl"

  if [[ "$REQUIRE_GREEN" -eq 1 ]]; then
    [[ "$status" == "completed" ]] || bad=1
    case "$concl" in
      success|neutral|skipped) : ;;
      *) bad=1 ;;
    esac
  fi
done

if [[ "$missing" -ne 0 ]]; then
  echo "FAIL: required check-run names missing (contexts drifted)." >&2
  exit 1
fi

if [[ "$REQUIRE_GREEN" -eq 1 && "$bad" -ne 0 ]]; then
  echo "FAIL: required checks not green." >&2
  exit 1
fi

echo "OK: required check-run names present."
