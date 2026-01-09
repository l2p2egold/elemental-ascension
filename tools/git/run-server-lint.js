const fs = require('node:fs');
const path = require('node:path');
const { execSync } = require('node:child_process');
const { getRepoRoot } = require('./git-util');

function main() {
  const argv = process.argv.slice(2);

  const fix = argv.includes('--fix');
  const files = argv.filter((a) => !a.startsWith('-'));

  // If lint-staged called us, it will append files. Guard anyway.
  const touchesServer = files.length ? files.some((f) => f.startsWith('server/')) : true;
  if (!touchesServer) {
    console.log('[server-lint] No server/ files in this batch. Skipping.');
    process.exit(0);
  }

  const repoRoot = getRepoRoot();
  const serverPkg = path.join(repoRoot, 'server', 'package.json');

  if (!fs.existsSync(serverPkg)) {
    console.log('[server-lint] server/package.json not found. Skipping.');
    process.exit(0);
  }

  const cmd = fix ? 'npm --prefix server run lint -- --fix' : 'npm --prefix server run lint';

  console.log(`[server-lint] Running: ${cmd}`);
  execSync(cmd, { stdio: 'inherit' });
}

main();
