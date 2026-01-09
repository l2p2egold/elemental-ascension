import { Router } from 'express';
import type { Request, Response } from 'express';
import { CharacterStore } from './store.js';
import type {
  CreateCharacterRequest,
  CreateCharacterResponse,
  ErrorResponse,
  ListCharactersResponse,
  SelectCharacterResponse,
} from './types.js';

function getDeviceId(req: Request): string | null {
  const v = req.header('x-ea-device-id');
  const id = typeof v === 'string' ? v.trim() : '';
  return id ? id : null;
}

function err(res: Response, code: string, message: string, status = 400) {
  const payload: ErrorResponse = { ok: false, error: { code, message } };
  return res.status(status).json(payload);
}

export function createCharactersRouter(store: CharacterStore) {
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
    const name = String(body.name ?? '').trim();
    if (!name) return err(res, 'invalid_name', 'Character name is required.', 400);

    const character = store.create(deviceId, {
      name,
      raceId: body.raceId ? String(body.raceId) : undefined,
      classId: body.classId ? String(body.classId) : undefined,
      elementId: body.elementId ? String(body.elementId) : undefined,
    });

    const payload: CreateCharacterResponse = { ok: true, character };
    res.status(201).json(payload);
  });

  // POST /v1/characters/:id/select
  r.post('/:id/select', (req, res) => {
    const deviceId = getDeviceId(req);
    if (!deviceId) return err(res, 'missing_device', 'Missing x-ea-device-id header.', 401);

    const id = String(req.params.id ?? '').trim();
    if (!id) return err(res, 'invalid_id', 'Missing character id.', 400);

    const ok = store.select(deviceId, id);
    if (!ok) return err(res, 'not_found', 'Character not found for this device.', 404);

    const payload: SelectCharacterResponse = { ok: true, selectedId: id };
    res.json(payload);
  });

  return r;
}
