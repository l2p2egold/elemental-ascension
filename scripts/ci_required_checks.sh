#!/usr/bin/env bash
set -euo pipefail

PR="${1:-}"
if [[ -z "$PR" ]]; then
  echo "usage: scripts/ci_required_checks.sh <PR_NUMBER>" >&2
  exit 2
fi

need=("checks" "e2e" "build")

OWNER_REPO="$(gh repo view --json nameWithOwner --jq .nameWithOwner)"
SHA="$(gh pr view "$PR" --repo "$OWNER_REPO" --json headRefOid --jq .headRefOid)"

echo "[ci_required_checks] repo=$OWNER_REPO pr=$PR sha=$SHA"

names="$(gh api "repos/$OWNER_REPO/commits/$SHA/check-runs" \
  -H "Accept: application/vnd.github+json" \
  --jq '.check_runs[].name' | sort -u)"

echo "[ci_required_checks] check-run names:"
echo "$names" | sed 's/^/  - /'

missing=0
for n in "${need[@]}"; do
  if ! echo "$names" | grep -qx "$n"; then
    echo "MISSING: $n" >&2
    missing=1
  fi
done

if [[ "$missing" -ne 0 ]]; then
  echo "FAIL: required check-run names missing. Update workflows or branch protection contexts." >&2
  exit 1
fi

echo "OK: required check-run names present."
