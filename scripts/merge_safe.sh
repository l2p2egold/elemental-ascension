#!/usr/bin/env bash
set -euo pipefail

MODE="auto"
PR=""

usage() {
  cat <<'EOF'
usage: scripts/merge_safe.sh [--auto|--admin] <PR_NUMBER>

Behavior:
  - waits for required GitHub check-runs to exist
  - verifies required check-runs are completed and successful
  - merges (auto-merge by default; admin bypass if --admin)

Required check-run names:
  - checks
  - e2e
  - build
EOF
}

while [[ $# -gt 0 ]]; do
  case "$1" in
    -h|--help) usage; exit 0 ;;
    --admin) MODE="admin"; shift ;;
    --auto) MODE="auto"; shift ;;
    *)
      if [[ -z "$PR" ]]; then
        PR="$1"; shift
      else
        echo "FAIL: unexpected extra argument: $1" >&2
        usage
        exit 2
      fi
      ;;
  esac
done

if [[ -z "$PR" ]] || ! [[ "$PR" =~ ^[0-9]+$ ]]; then
  echo "FAIL: PR number required (numeric)." >&2
  usage
  exit 2
fi

if ! command -v jq >/dev/null 2>&1; then
  echo "FAIL: jq is required (brew install jq)" >&2
  exit 2
fi

required=("checks" "e2e" "build")

OWNER_REPO="$(gh repo view --json nameWithOwner --jq .nameWithOwner)"
SHA="$(gh pr view "$PR" --repo "$OWNER_REPO" --json headRefOid --jq .headRefOid)"

echo "[merge_safe] repo=$OWNER_REPO pr=$PR sha=$SHA mode=$MODE"
echo "[merge_safe] waiting for checks UI (best-effort)..."
gh pr checks "$PR" --repo "$OWNER_REPO" --watch || true

# Poll until check-runs exist (GH sometimes lags right after PR creation)
json=""
for i in $(seq 1 30); do
  json="$(gh api "repos/$OWNER_REPO/commits/$SHA/check-runs" \
    -H "Accept: application/vnd.github+json")" || true
  count="$(echo "$json" | jq -r '.check_runs | length' 2>/dev/null || echo 0)"
  if [[ "$count" -gt 0 ]]; then
    break
  fi
  sleep 2
done

count="$(echo "$json" | jq -r '.check_runs | length' 2>/dev/null || echo 0)"
if [[ "$count" -eq 0 ]]; then
  echo "FAIL: no check-runs reported for this PR SHA yet." >&2
  echo "Hint: re-run: gh pr checks $PR --watch" >&2
  exit 1
fi

missing=0
bad=0

echo "[merge_safe] required check-run status:"
for name in "${required[@]}"; do
  status="$(echo "$json" | jq -r --arg n "$name" \
    '.check_runs[] | select(.name==$n) | .status' | head -n1)"
  conclusion="$(echo "$json" | jq -r --arg n "$name" \
    '.check_runs[] | select(.name==$n) | .conclusion' | head -n1)"

  if [[ -z "${status:-}" ]]; then
    echo "  - $name: MISSING"
    missing=1
    continue
  fi

  echo "  - $name: $status/$conclusion"
  if [[ "$status" != "completed" ]]; then
    bad=1
  fi
  case "$conclusion" in
    success|neutral|skipped) : ;;
    *) bad=1 ;;
  esac
done

if [[ "$missing" -ne 0 ]]; then
  echo "FAIL: required check-run names missing. Workflows renamed or contexts drifted." >&2
  exit 1
fi

if [[ "$bad" -ne 0 ]]; then
  echo "FAIL: required checks not green." >&2
  exit 1
fi

echo "OK: required checks green; merging..."
if [[ "$MODE" == "admin" ]]; then
  gh pr merge "$PR" --repo "$OWNER_REPO" --squash --delete-branch --admin
else
  gh pr merge "$PR" --repo "$OWNER_REPO" --squash --delete-branch --auto
fi
