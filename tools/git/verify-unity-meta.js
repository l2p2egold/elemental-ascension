const fs = require('node:fs');
const path = require('node:path');
const { getRepoRoot, getStagedNameStatus, isFileTracked } = require('./git-util');
const { findUnityRoot } = require('./unity-path');

function exists(p) {
  try {
    fs.accessSync(p);
    return true;
  } catch {
    return false;
  }
}

function main() {
  const repoRoot = getRepoRoot();
  const unityRoot = findUnityRoot(repoRoot);

  if (!unityRoot) {
    console.log(
      '[meta] Unity project root not found. Set EA_UNITY_PROJECT_PATH if needed. Skipping.',
    );
    process.exit(0);
  }

  const args = new Set(process.argv.slice(2));
  const stagedOnly = args.has('--staged');

  if (!stagedOnly) {
    console.log('[meta] Expected --staged. Exiting (no-op).');
    process.exit(0);
  }

  const staged = getStagedNameStatus()
    .filter((e) => e.status !== 'D' && e.path)
    .map((e) => e.path);

  const failures = [];
  const stagedSet = new Set(staged);

  // Only enforce for Unity Assets/ content (not .meta itself)
  for (const repoRel of staged) {
    if (
      !repoRel.startsWith(path.relative(repoRoot, unityRoot) + path.sep) &&
      !repoRel.startsWith(path.relative(repoRoot, unityRoot))
    ) {
      // If unityRoot isn't at repoRoot, above may not match; fall back to a simpler rule:
      // enforce only when path includes "/Assets/"
    }
    if (!repoRel.includes('/Assets/')) continue;
    if (repoRel.endsWith('.meta')) continue;

    const metaRel = `${repoRel}.meta`;
    const metaAbs = path.resolve(repoRoot, metaRel);

    const stagedHas = stagedSet.has(metaRel);
    const trackedHas = isFileTracked(metaRel);
    const diskHas = exists(metaAbs);

    if (!stagedHas && !trackedHas && !diskHas) {
      failures.push(
        `[meta] Missing .meta for staged Unity asset: ${repoRel} (expected ${metaRel})`,
      );
    }
  }

  if (failures.length) {
    console.error('Unity meta integrity check failed:\n');
    for (const f of failures) console.error('  - ' + f);
    console.error('\nFix: ensure Unity generated .meta files are included and staged.');
    process.exit(1);
  }

  console.log('[meta] OK');
}

main();
