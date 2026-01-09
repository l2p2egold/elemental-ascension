import path from 'node:path';
import crypto from 'node:crypto';
import { JsonDb } from '../../storage/jsondb';
import type { EACharacter, CharacterId, CreateCharacterRequest } from './types';

type DbShape = {
  characters: EACharacter[];
  selectedByDevice: Record<string, CharacterId | undefined>;
};

function nowIso() {
  return new Date().toISOString();
}

function makeId(): string {
  // short, URL-safe enough for now
  return crypto.randomBytes(12).toString('hex');
}

function sanitizeName(name: string): string {
  return name.trim().replace(/\s+/g, ' ');
}

function validateName(name: string): string | null {
  // Conservative: letters, numbers, spaces, underscore, hyphen.
  // Adjust later for diacritics if desired.
  if (name.length < 3 || name.length > 20) return 'Name must be 3–20 characters.';
  if (!/^[A-Za-z0-9 _-]+$/.test(name)) return 'Name contains invalid characters.';
  return null;
}

export class CharacterStore {
  private readonly db: JsonDb<DbShape>;

  constructor(dataDir: string) {
    const filePath = path.join(dataDir, 'characters.json');
    this.db = new JsonDb<DbShape>(filePath, { characters: [], selectedByDevice: {} });
  }

  list(deviceId: string): { characters: EACharacter[]; selectedId?: CharacterId } {
    const d = this.db.read();
    const characters = d.characters.filter((c) => c.deviceId === deviceId);
    const selectedId = d.selectedByDevice[deviceId];
    return { characters, selectedId };
  }

  create(
    deviceId: string,
    req: CreateCharacterRequest,
  ): { character?: EACharacter; error?: string } {
    const d = this.db.read();

    const name = sanitizeName(req.name ?? '');
    const err = validateName(name);
    if (err) return { error: err };

    // Unique per device (case-insensitive)
    const exists = d.characters.some(
      (c) => c.deviceId === deviceId && c.name.toLowerCase() === name.toLowerCase(),
    );
    if (exists) return { error: 'A character with that name already exists for this device.' };

    const character: EACharacter = {
      id: makeId(),
      deviceId,
      name,
      raceId: req.raceId ?? 'human',
      classId: req.classId ?? 'novice',
      elementId: req.elementId ?? 'neutral',
      level: 1,
      createdAt: nowIso(),
    };

    d.characters.push(character);

    // Auto-select first character
    if (!d.selectedByDevice[deviceId]) {
      d.selectedByDevice[deviceId] = character.id;
    }

    this.db.write(d);
    return { character };
  }

  select(deviceId: string, id: CharacterId): boolean {
    const d = this.db.read();
    const owned = d.characters.some((c) => c.deviceId === deviceId && c.id === id);
    if (!owned) return false;
    d.selectedByDevice[deviceId] = id;
    this.db.write(d);
    return true;
  }
}
