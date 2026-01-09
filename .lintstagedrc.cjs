module.exports = {
  'server/**/*.{ts,tsx,js,jsx}': ['node tools/git/run-server-lint.js --fix', 'prettier --write'],

  '**/*.{md,mdx,json,yml,yaml,css,scss,html}': ['prettier --write'],

  '**/*.cs': ['node tools/git/run-csharpier.js --write'],
};
