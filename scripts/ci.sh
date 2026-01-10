#!/usr/bin/env sh
set -eu

echo "[ci] repo=$(pwd)"
echo "[ci] node=$(node -v 2>/dev/null || echo 'missing')"
echo "[ci] npm=$(npm -v 2>/dev/null || echo 'missing')"

echo "[ci] npm ci"
npm ci --ignore-scripts --no-fund --no-audit
echo "[ci] format check"
npm run format:check

if [ -f "server/package.json" ]; then
  echo "[ci] server install"
  if [ -f "server/package-lock.json" ]; then
    npm --prefix server ci --ignore-scripts --no-fund --no-audit
  else
    npm --prefix server install --ignore-scripts --no-fund --no-audit
  fi

  echo "[ci] server lint"
  npm --prefix server run lint --if-present
  echo "[ci] server tests"
  npm --prefix server run test --if-present
else
  echo "[ci] server/package.json not found; skipping server lint/tests"
fi

echo "[ci] unity meta/guid checks (best-effort)"
node tools/git/verify-unity-meta.js --staged || true
node tools/git/verify-unity-guid-duplicates.js || true

echo "[ci] OK"
