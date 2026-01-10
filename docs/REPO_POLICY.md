# Repository Policy

## Main branch

- Direct pushes to `main` are blocked by branch protection.
- All changes must go through Pull Requests.
- Required checks: `checks`, `e2e`, `build`.

## Merging

Preferred:

- Use auto-merge (merge queue / policy compatible):
  - `gh pr merge <PR> --squash --delete-branch --auto`

Safe merge helper:

- `scripts/merge_safe.sh <PR>`
  - waits for checks
  - verifies check-runs are green
  - merges via auto-merge (or admin mode if requested)

## If a PR is blocked

- Confirm required checks are present:
  - `scripts/ci_required_checks.sh <PR>`
- Confirm branch protection contexts match workflow check-run names:
  - `gh api repos/<owner>/<repo>/branches/main/protection --jq '.required_status_checks.contexts'`
