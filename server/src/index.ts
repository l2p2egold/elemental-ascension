import express from 'express';
import { bootstrap } from './bootstrap.js';
import { config } from './config.js';
import cors from 'cors';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { CharacterStore, createCharactersRouter } from './v1/characters/index.js';
import { registerHealth } from './health.js';
import { registerOpenApi } from './openapi.js';

const app = express();
bootstrap(app);
registerHealth(app);
registerOpenApi(app);
app.use(cors());
app.use(express.json());

// Health endpoint (works with LoginHealthProbe expectations: { ok: true })
app.get('/health', (_req, res) => {
  res.json({ ok: true, service: 'elemental-ascension-server' });
});

// Resolve server root robustly (independent of current working directory)
const here = path.dirname(fileURLToPath(import.meta.url)); // server/src (or server/dist after build)
const serverRoot = path.resolve(here, '..'); // server/
const dataDir = process.env.EA_DATA_DIR ?? path.join(serverRoot, 'data');

const characterStore = new CharacterStore(dataDir);
app.use('/v1/characters', createCharactersRouter(characterStore));

const port = Number(process.env.PORT ?? 8081);

const server = app.listen(port, () => {
  // eslint-disable-next-line no-console
  console.log(`[ea-server] listening on :${port}`);
});

// Cleaner error if PORT is already in use (TypeScript-safe).
server.on('error', (err: unknown) => {
  const code = (err as NodeJS.ErrnoException | undefined)?.code;
  // eslint-disable-next-line no-console
  console.error(`[ea-server] listen error on :${port}`, code ?? err);
  process.exit(1);
});
