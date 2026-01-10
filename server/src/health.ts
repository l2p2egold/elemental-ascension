import { Pool } from 'pg';
import { createClient } from 'redis';

// Keep types loose so this works with your current server setup.
type AnyApp = {
  get: (path: string, handler: (req: any, res: any) => any) => any;
};

type CheckResult = { ok: boolean; error?: string; latency_ms?: number };

export function registerHealth(app: AnyApp) {
  app.get('/health', async (_req, res) => {
    const started = Date.now();

    const postgres = await checkPostgres(process.env.DATABASE_URL);
    const redis = await checkRedis(process.env.REDIS_URL);

    const ok = postgres.ok && redis.ok;

    res.status(ok ? 200 : 503).json({
      ok,
      time: new Date().toISOString(),
      uptime_s: Math.floor(process.uptime()),
      latency_ms: Date.now() - started,
      postgres,
      redis,
    });
  });
}

async function checkPostgres(databaseUrl?: string): Promise<CheckResult> {
  if (!databaseUrl) return { ok: true, error: 'DATABASE_URL not set (skipped)' };

  const t0 = Date.now();
  const pool = new Pool({
    connectionString: databaseUrl,
    max: 1,
    idleTimeoutMillis: 1000,
    connectionTimeoutMillis: 1000,
  });

  try {
    const client = await pool.connect();
    try {
      await client.query('SELECT 1');
    } finally {
      client.release();
    }
    return { ok: true, latency_ms: Date.now() - t0 };
  } catch (e: any) {
    return { ok: false, error: e?.message || String(e) };
  } finally {
    await pool.end().catch(() => undefined);
  }
}

async function checkRedis(redisUrl?: string): Promise<CheckResult> {
  if (!redisUrl) return { ok: true, error: 'REDIS_URL not set (skipped)' };

  const t0 = Date.now();
  const client = createClient({
    url: redisUrl,
    socket: { connectTimeout: 1000 },
  });

  try {
    await client.connect();
    await client.ping();
    return { ok: true, latency_ms: Date.now() - t0 };
  } catch (e: any) {
    return { ok: false, error: e?.message || String(e) };
  } finally {
    await client.quit().catch(() => undefined);
  }
}
