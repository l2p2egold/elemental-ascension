import path from 'node:path';
import { randomBytes } from 'node:crypto';
import { JsonDb } from '../../storage/jsondb.js';
import type { CharacterId, CreateCharacterRequest, EACharacter } from './types.js';

type DbShape = {
  characters: EACharacter[];
  selectedByDevice: Record<string, CharacterId>;
};

function isoNow(): string {
  return new Date().toISOString();
}

function genId(): string {
  // 24-hex chars, stable-ish like Mongo ObjectId length
  return randomBytes(12).toString('hex');
}

function cleanId(v: unknown): string {
  return String(v ?? '').trim();
}

function cleanName(v: unknown): string {
  const s = String(v ?? '').trim();
  return s.length > 0 ? s : 'Hero';
}

function cleanOr(v: unknown, fallback: string): string {
  const s = String(v ?? '').trim();
  return s.length > 0 ? s : fallback;
}

export class CharacterStore {
  private readonly db: JsonDb<DbShape>;

  constructor(dataDir: string) {
    const file = path.join(dataDir, 'characters.json');
    this.db = new JsonDb<DbShape>(file, { characters: [], selectedByDevice: {} });
  }

  list(deviceId: string): { characters: EACharacter[]; selectedId?: CharacterId } {
    const d = this.db.read();
    const characters = d.characters.filter((c) => c.deviceId === deviceId);
    const selectedId = d.selectedByDevice[deviceId];
    return { characters, selectedId };
  }

  create(deviceId: string, req: CreateCharacterRequest): EACharacter {
    const d = this.db.read();

    const id = genId();
    const baseName = cleanName(req.name);

    // keep names usable even if user spams the same name
    const existing = new Set(
      d.characters.filter((c) => c.deviceId === deviceId).map((c) => c.name),
    );
    const finalName = existing.has(baseName) ? `${baseName}-${id.slice(0, 4)}` : baseName;

    const character: EACharacter = {
      id,
      deviceId,
      name: finalName,
      raceId: cleanOr(req.raceId, 'human'),
      classId: cleanOr(req.classId, 'novice'),
      elementId: cleanOr(req.elementId, 'neutral'),
      level: 1,
      createdAt: isoNow(),
    };

    d.characters.push(character);

    // auto-select first character for this device
    if (!d.selectedByDevice[deviceId]) {
      d.selectedByDevice[deviceId] = character.id;
    }

    this.db.write(d);
    return character;
  }

  select(deviceId: string, id: CharacterId): boolean {
    const d = this.db.read();
    const cid = cleanId(id);

    const owned = d.characters.some((c) => c.deviceId === deviceId && c.id === cid);
    if (!owned) return false;

    d.selectedByDevice[deviceId] = cid;
    this.db.write(d);
    return true;
  }

  delete(deviceId: string, id: CharacterId): { deleted: boolean; selectedId?: CharacterId } {
    const d = this.db.read();
    const cid = cleanId(id);

    const beforeLen = d.characters.length;
    d.characters = d.characters.filter((c) => !(c.deviceId === deviceId && c.id === cid));
    const deleted = d.characters.length !== beforeLen;

    if (!deleted) {
      return { deleted: false, selectedId: d.selectedByDevice[deviceId] };
    }

    // If we deleted the selected character, reselect first remaining (or clear).
    if (d.selectedByDevice[deviceId] === cid) {
      const remaining = d.characters.filter((c) => c.deviceId === deviceId);
      if (remaining.length > 0) {
        d.selectedByDevice[deviceId] = remaining[0].id;
      } else {
        delete d.selectedByDevice[deviceId];
      }
    }

    this.db.write(d);
    return { deleted: true, selectedId: d.selectedByDevice[deviceId] };
  }
}
