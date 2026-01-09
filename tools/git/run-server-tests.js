const fs = require('node:fs');
const path = require('node:path');
const { execSync } = require('node:child_process');
const { getRepoRoot, getStagedNameStatus } = require('./git-util');

function main() {
  const args = new Set(process.argv.slice(2));
  const changedOnly = args.has('--changed');
  if (!changedOnly) {
    console.log('[server-tests] Expected --changed. Exiting (no-op).');
    process.exit(0);
  }

  const repoRoot = getRepoRoot();
  const serverPkg = path.join(repoRoot, 'server', 'package.json');

  if (!fs.existsSync(serverPkg)) {
    console.log('[server-tests] server/package.json not found. Skipping.');
    process.exit(0);
  }

  const entries = getStagedNameStatus();
  const serverTouched = entries.some(
    (e) => e.status !== 'D' && e.path && e.path.startsWith('server/'),
  );

  if (!serverTouched) {
    console.log('[server-tests] No staged changes in server/. Skipping.');
    process.exit(0);
  }

  console.log('[server-tests] Running: npm --prefix server test');
  execSync('npm --prefix server test', { stdio: 'inherit' });
}

main();
