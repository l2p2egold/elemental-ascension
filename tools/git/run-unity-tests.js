const fs = require('node:fs');
const path = require('node:path');
const { execSync } = require('node:child_process');
const { getRepoRoot, getStagedNameStatus } = require('./git-util');
const { findUnityRoot } = require('./unity-path');

function main() {
  const args = new Set(process.argv.slice(2));
  const editmode = args.has('--editmode');
  const changedOnly = args.has('--changed');

  if (!editmode) {
    console.log('[unity-tests] Expected --editmode. Exiting (no-op).');
    process.exit(0);
  }

  const repoRoot = getRepoRoot();
  const unityRoot = findUnityRoot(repoRoot);
  if (!unityRoot) {
    console.log(
      '[unity-tests] Unity project root not found. Set EA_UNITY_PROJECT_PATH if needed. Skipping.',
    );
    process.exit(0);
  }

  if (!changedOnly) {
    console.log('[unity-tests] Expected --changed. Exiting (no-op).');
    process.exit(0);
  }

  const staged = getStagedNameStatus()
    .filter((e) => e.status !== 'D' && e.path)
    .map((e) => e.path);

  const csTouched = staged.some((p) => p.endsWith('.cs') && p.includes('/Assets/'));
  if (!csTouched) {
    console.log('[unity-tests] No staged C# changes under Assets/. Skipping.');
    process.exit(0);
  }

  const unityEditor = process.env.EA_UNITY_EDITOR;
  if (!unityEditor || !fs.existsSync(unityEditor)) {
    console.log('[unity-tests] EA_UNITY_EDITOR not set or not found. Skipping.');
    process.exit(0);
  }

  const resultsPath = path.join(repoRoot, '.tmp_unity_test_results.xml');
  const logPath = path.join(repoRoot, '.tmp_unity_test_log.txt');

  const cmd = [
    `"${unityEditor}"`,
    '-batchmode',
    '-nographics',
    '-quit',
    `-projectPath "${unityRoot}"`,
    '-runTests',
    '-testPlatform editmode',
    `-testResults "${resultsPath}"`,
    `-logFile "${logPath}"`,
  ].join(' ');

  console.log('[unity-tests] Running Unity EditMode tests...');
  execSync(cmd, { stdio: 'inherit', shell: true });

  console.log('[unity-tests] OK');
}

main();
