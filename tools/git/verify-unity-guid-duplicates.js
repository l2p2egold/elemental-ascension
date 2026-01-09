const fs = require('node:fs');
const path = require('node:path');
const { getRepoRoot } = require('./git-util');
const { findUnityRoot } = require('./unity-path');

function walk(dir, out) {
  let entries;
  try {
    entries = fs.readdirSync(dir, { withFileTypes: true });
  } catch {
    return;
  }
  for (const ent of entries) {
    const p = path.join(dir, ent.name);
    if (ent.isDirectory()) {
      if (ent.name === 'Library' || ent.name === 'Temp' || ent.name === 'Obj') continue;
      walk(p, out);
    } else if (ent.isFile() && ent.name.endsWith('.meta')) {
      out.push(p);
    }
  }
}

function extractGuid(metaText) {
  const m = metaText.match(/^\s*guid:\s*([0-9a-fA-F]+)\s*$/m);
  return m ? m[1] : null;
}

function main() {
  const repoRoot = getRepoRoot();
  const unityRoot = findUnityRoot(repoRoot);

  if (!unityRoot) {
    console.log(
      '[guid] Unity project root not found. Set EA_UNITY_PROJECT_PATH if needed. Skipping.',
    );
    process.exit(0);
  }

  const assetsDir = path.join(unityRoot, 'Assets');
  if (!fs.existsSync(assetsDir)) {
    console.log('[guid] Assets/ not found under Unity root. Skipping.');
    process.exit(0);
  }

  const metaFiles = [];
  walk(assetsDir, metaFiles);

  const map = new Map(); // guid -> [paths]
  for (const metaAbs of metaFiles) {
    let txt;
    try {
      txt = fs.readFileSync(metaAbs, 'utf8');
    } catch {
      continue;
    }
    const guid = extractGuid(txt);
    if (!guid) continue;

    const rel = path.relative(repoRoot, metaAbs);
    const arr = map.get(guid) || [];
    arr.push(rel);
    map.set(guid, arr);
  }

  const dupes = [...map.entries()].filter(([, paths]) => paths.length > 1);
  if (dupes.length) {
    console.error('Unity GUID duplicate check failed:\n');
    for (const [guid, paths] of dupes) {
      console.error(`  - guid ${guid}`);
      for (const p of paths) console.error(`      ${p}`);
    }
    console.error(
      '\nFix: duplicates usually come from copying meta files. Reimport or regenerate metas.',
    );
    process.exit(1);
  }

  console.log('[guid] OK');
}

main();
