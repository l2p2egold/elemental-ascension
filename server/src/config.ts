function req(name: string, fallback?: string): string {
  const v = process.env[name] ?? fallback;
  if (!v || !String(v).trim()) throw new Error(`Missing required env: ${name}`);
  return String(v);
}

function num(name: string, fallback?: string): number {
  const v = req(name, fallback);
  const n = Number(v);
  if (!Number.isFinite(n) || n <= 0) throw new Error(`Invalid number env: ${name}=${v}`);
  return n;
}

export const config = {
  port: num('PORT', '3000'),
  databaseUrl: req('DATABASE_URL'),
  redisUrl: req('REDIS_URL'),
  env: req('NODE_ENV', 'development'),
} as const;
