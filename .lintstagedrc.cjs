module.exports = {
  'server/**/*.{ts,tsx,js,jsx}': ['npm --prefix server run lint -- --fix', 'prettier --write'],

  '**/*.{md,mdx,json,yml,yaml,css,scss,html}': ['prettier --write'],

  '**/*.cs': ['dotnet tool restore', 'dotnet tool run csharpier --write'],
};
