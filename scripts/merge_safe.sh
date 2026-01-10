#!/usr/bin/env bash
set -euo pipefail

PR="${1:-}"
MODE="${2:-auto}"   # auto | admin

if [[ -z "$PR" ]]; then
  echo "usage: scripts/merge_safe.sh <PR_NUMBER> [auto|admin]" >&2
  exit 2
fi

if ! command -v jq >/dev/null 2>&1; then
  echo "FAIL: jq is required (brew install jq)" >&2
  exit 2
fi

OWNER_REPO="$(gh repo view --json nameWithOwner --jq .nameWithOwner)"
SHA="$(gh pr view "$PR" --repo "$OWNER_REPO" --json headRefOid --jq .headRefOid)"

echo "[merge_safe] repo=$OWNER_REPO pr=$PR sha=$SHA mode=$MODE"
echo "[merge_safe] waiting for checks..."
gh pr checks "$PR" --repo "$OWNER_REPO" --watch >/dev/null || true

BAD="$(gh api "repos/$OWNER_REPO/commits/$SHA/check-runs" \
  -H "Accept: application/vnd.github+json" \
  --jq '[.check_runs[]
         | select(.status != "completed"
                  or (.conclusion != "success"
                      and .conclusion != "neutral"
                      and .conclusion != "skipped"))
         | {name, status, conclusion}]')"

if [[ "$BAD" != "[]" ]]; then
  echo "FAIL: checks not green:"
  echo "$BAD" | jq .
  exit 1
fi

echo "OK: checks green; merging..."
if [[ "$MODE" == "admin" ]]; then
  gh pr merge "$PR" --repo "$OWNER_REPO" --squash --delete-branch --admin
else
  gh pr merge "$PR" --repo "$OWNER_REPO" --squash --delete-branch --auto
fi
