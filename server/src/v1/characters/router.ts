import express from 'express';
import type { Request, Response } from 'express';
import type {
  ApiError,
  CreateCharacterRequest,
  CreateCharacterResponse,
  DeleteCharacterResponse,
  ListCharactersResponse,
  SelectCharacterResponse,
} from './types.js';
import { CharacterStore } from './store.js';

function getDeviceId(req: Request): string | null {
  const v = req.header('x-ea-device-id');
  const s = String(v ?? '').trim();
  return s.length > 0 ? s : null;
}

function err(res: Response, code: string, message: string, status: number): Response {
  const error: ApiError = { code, message };
  return res.status(status).json({ ok: false, error });
}

export function createCharactersRouter(store: CharacterStore): express.Router {
  const r = express.Router();

  // GET /v1/characters
  r.get('/', (req, res) => {
    const deviceId = getDeviceId(req);
    if (!deviceId) return err(res, 'missing_device', 'Missing x-ea-device-id header.', 401);

    const { characters, selectedId } = store.list(deviceId);
    const payload: ListCharactersResponse = { ok: true, characters, selectedId };
    return res.json(payload);
  });

  // POST /v1/characters
  r.post('/', express.json(), (req, res) => {
    const deviceId = getDeviceId(req);
    if (!deviceId) return err(res, 'missing_device', 'Missing x-ea-device-id header.', 401);

    const body = (req.body ?? {}) as Partial<CreateCharacterRequest>;
    const name = String(body.name ?? '').trim();
    if (!name) return err(res, 'invalid_name', 'Missing character name.', 400);

    const character = store.create(deviceId, {
      name,
      raceId: body.raceId ? String(body.raceId) : undefined,
      classId: body.classId ? String(body.classId) : undefined,
      elementId: body.elementId ? String(body.elementId) : undefined,
    });

    const payload: CreateCharacterResponse = { ok: true, character };
    return res.status(201).json(payload);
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
    return res.json(payload);
  });

  // DELETE /v1/characters/:id
  r.delete('/:id', (req, res) => {
    const deviceId = getDeviceId(req);
    if (!deviceId) return err(res, 'missing_device', 'Missing x-ea-device-id header.', 401);

    const id = String(req.params.id ?? '').trim();
    if (!id) return err(res, 'invalid_id', 'Missing character id.', 400);

    const out = store.delete(deviceId, id);
    if (!out.deleted) return err(res, 'not_found', 'Character not found for this device.', 404);

    const payload: DeleteCharacterResponse = {
      ok: true,
      deletedId: id,
      selectedId: out.selectedId,
    };
    return res.json(payload);
  });

  return r;
}
