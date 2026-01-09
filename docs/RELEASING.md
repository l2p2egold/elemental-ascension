# Releasing

This repository uses **release-please**.

## Flow

1. Merge changes to `main` using PRs.
2. Release-please opens a **Release PR** that bumps versions and updates changelog.
3. Merge the Release PR.
4. A tag `vX.Y.Z` and a GitHub Release are created by the next release-please run.

## Manual trigger

You can run it from CLI:

- `gh workflow run release-please.yml --ref main`
