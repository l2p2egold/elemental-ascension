const { execSync } = require('node:child_process');

function run(cmd) {
  return execSync(cmd, { encoding: 'utf8' }).trim();
}

function getRepoRoot() {
  return run('git rev-parse --show-toplevel');
}

function getStagedNameStatus() {
  const out = [];
  const raw = execSync('git diff --cached --name-status', { encoding: 'utf8' }).trim();
  if (!raw) return out;

  for (const line of raw.split('\n')) {
    const parts = line.split('\t');
    const status = parts[0];

    if (status.startsWith('R') || status.startsWith('C')) {
      out.push({ status, oldPath: parts[1], path: parts[2] });
    } else {
      out.push({ status, path: parts[1] });
    }
  }
  return out;
}

function isFileTracked(repoRelPath) {
  try {
    execSync(`git cat-file -e ":${repoRelPath}"`, { stdio: 'ignore' });
    return true;
  } catch {
    return false;
  }
}

module.exports = { run, getRepoRoot, getStagedNameStatus, isFileTracked };
