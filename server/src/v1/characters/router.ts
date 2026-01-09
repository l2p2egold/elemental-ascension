import type { Request, Response } from 'express';
import { Router } from 'express';
import { CharacterStore } from './store';
import type {
  CreateCharacterRequest,
  CreateCharacterResponse,
  ErrorResponse,
  ListCharactersResponse,
  SelectCharacterResponse,
} from './types';

function getDeviceId(req: Request): string | null {
  const h = req.header('x-ea-device-id');
  if (!h) return null;
  const v = h.trim();
  if (!v) return null;
  if (v.length > 200) return null;
  return v;
}

function err(res: Response, code: string, message: string, status = 400) {
  const payload: ErrorResponse = { ok: false, error: { code, message } };
  res.status(status).json(payload);
}

export function createCharactersRouter(store: CharacterStore): Router {
  const r = Router();

  // GET /v1/characters
  r.get('/', (req, res) => {
    const deviceId = getDeviceId(req);
    if (!deviceId) return err(res, 'missing_device', 'Missing x-ea-device-id header.', 401);

    const { characters, selectedId } = store.list(deviceId);
    const payload: ListCharactersResponse = { ok: true, characters, selectedId };
    res.json(payload);
  });

  // POST /v1/characters
  r.post('/', (req, res) => {
    const deviceId = getDeviceId(req);
    if (!deviceId) return err(res, 'missing_device', 'Missing x-ea-device-id header.', 401);

    const body = (req.body ?? {}) as Partial<CreateCharacterRequest>;
    if (typeof body.name !== 'string') {
      return err(res, 'invalid_body', 'Body must include { name: string }.', 400);
    }

    const out = store.create(deviceId, {
      name: body.name,
      raceId: typeof body.raceId === 'string' ? body.raceId : undefined,
      classId: typeof body.classId === 'string' ? body.classId : undefined,
      elementId: typeof body.elementId === 'string' ? body.elementId : undefined,
    });

    if (out.error) return err(res, 'invalid_name', out.error, 400);

    const payload: CreateCharacterResponse = { ok: true, character: out.character! };
    res.status(201).json(payload);
  });

  // POST /v1/characters/:id/select
  r.post('/:id/select', (req, res) => {
    const deviceId = getDeviceId(req);
    if (!deviceId) return err(res, 'missing_device', 'Missing x-ea-device-id header.', 401);

    const id = String(req.params.id || '').trim();
    if (!id) return err(res, 'invalid_id', 'Missing character id.', 400);

    const ok = store.select(deviceId, id);
    if (!ok) return err(res, 'not_found', 'Character not found for this device.', 404);

    const payload: SelectCharacterResponse = { ok: true, selectedId: id };
    res.json(payload);
  });

  return r;
}
