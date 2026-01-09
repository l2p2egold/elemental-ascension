const fs = require('node:fs');
const path = require('node:path');

function exists(p) {
  try {
    fs.accessSync(p);
    return true;
  } catch {
    return false;
  }
}

function isUnityRoot(absDir) {
  return (
    exists(path.join(absDir, 'Assets')) &&
    exists(path.join(absDir, 'ProjectSettings')) &&
    exists(path.join(absDir, 'ProjectSettings', 'ProjectVersion.txt'))
  );
}

function findUnityRoot(repoRoot) {
  const envRel = process.env.EA_UNITY_PROJECT_PATH;
  const candidates = [envRel, 'client/EAClient', 'client', 'Client', 'unity', 'Unity'].filter(
    Boolean,
  );

  for (const rel of candidates) {
    const abs = path.resolve(repoRoot, rel);
    if (exists(abs) && isUnityRoot(abs)) return abs;
  }

  // Shallow scan up to depth 5 (skips heavy dirs)
  const skip = new Set([
    '.git',
    'node_modules',
    'Library',
    'Temp',
    'Obj',
    'Build',
    'build',
    'dist',
    '.backup_day7',
  ]);
  const maxDepth = 5;

  function walk(dir, depth) {
    if (depth > maxDepth) return null;

    if (isUnityRoot(dir)) return dir;

    let entries;
    try {
      entries = fs.readdirSync(dir, { withFileTypes: true });
    } catch {
      return null;
    }

    for (const ent of entries) {
      if (!ent.isDirectory()) continue;
      if (skip.has(ent.name)) continue;
      const found = walk(path.join(dir, ent.name), depth + 1);
      if (found) return found;
    }

    return null;
  }

  return walk(repoRoot, 0);
}

module.exports = { findUnityRoot };
