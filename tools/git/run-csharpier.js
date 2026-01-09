const { spawnSync } = require('node:child_process');

function hasDotnet() {
  const r = spawnSync('dotnet', ['--version'], { stdio: 'ignore' });
  return r.status === 0;
}

function main() {
  const argv = process.argv.slice(2);
  const write = argv.includes('--write');

  const files = argv.filter((a) => !a.startsWith('-'));
  if (!files.length) {
    console.log('[csharpier] No files provided. Skipping.');
    process.exit(0);
  }

  if (!hasDotnet()) {
    console.log('[csharpier] dotnet not found. Skipping C# formatting.');
    process.exit(0);
  }

  // Restore local tools if manifest exists; ignore failures but do not block formatting.
  spawnSync('dotnet', ['tool', 'restore'], { stdio: 'inherit' });

  const args = ['tool', 'run', 'csharpier'];
  if (write) args.push('--write');
  args.push(...files);

  const r = spawnSync('dotnet', args, { stdio: 'inherit' });
  process.exit(r.status ?? 1);
}

main();
