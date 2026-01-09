import express from 'express';
import cors from 'cors';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { CharacterStore, createCharactersRouter } from './v1/characters';

const app = express();
app.use(cors());
app.use(express.json());

// Health endpoint (works with your LoginHealthProbe expectations: { ok: true })
app.get('/health', (_req, res) => {
  res.json({ ok: true, service: 'elemental-ascension-server' });
});

// Resolve server root robustly (independent of current working directory)
const here = path.dirname(fileURLToPath(import.meta.url)); // server/src (or server/dist after build)
const serverRoot = path.resolve(here, '..'); // server/
const dataDir = process.env.EA_DATA_DIR ?? path.join(serverRoot, 'data');

const characterStore = new CharacterStore(dataDir);
app.use('/v1/characters', createCharactersRouter(characterStore));

const port = Number(process.env.PORT ?? 8081); // 8081 to avoid clashing with ea-stack on 8080
app.listen(port, () => {
  // eslint-disable-next-line no-console
  console.log(`[ea-server] listening on :${port}`);
});
