import path from 'node:path';
import { randomBytes } from 'node:crypto';
import { JsonDb } from '../../storage/jsondb.js';
import type { CharacterId, CreateCharacterRequest, EACharacter } from './types.js';

type CharactersDb = {
  characters: EACharacter[];
  selectedByDevice: Record<string, CharacterId>;
};

export class CharacterStore {
  private readonly db: JsonDb<CharactersDb>;

  constructor(dataDir: string) {
    const filePath = path.join(dataDir, 'characters.json');
    const defaultValue: CharactersDb = { characters: [], selectedByDevice: {} };
    this.db = new JsonDb<CharactersDb>(filePath, defaultValue);
  }

  list(deviceId: string): { characters: EACharacter[]; selectedId?: CharacterId } {
    const d = this.db.read();
    const characters = d.characters.filter((c) => c.deviceId === deviceId);
    const selectedId = d.selectedByDevice[deviceId];
    return { characters, selectedId };
  }

  create(deviceId: string, req: CreateCharacterRequest): EACharacter {
    const d = this.db.read();

    const name = String(req.name ?? '').trim();
    if (!name) throw new Error('name required');

    const exists = d.characters.some(
      (c) => c.deviceId === deviceId && c.name.toLowerCase() === name.toLowerCase(),
    );

    // If duplicate name on same device, auto-suffix.
    if (exists) {
      const n = randomBytes(2).toString('hex');
      req.name = `${name}-${n}`;
    }

    const character: EACharacter = {
      id: randomBytes(12).toString('hex'),
      deviceId,
      name: String(req.name ?? '').trim(),
      raceId: req.raceId ?? 'human',
      classId: req.classId ?? 'novice',
      elementId: req.elementId ?? 'neutral',
      level: 1,
      createdAt: new Date().toISOString(),
    };

    d.characters.push(character);

    // Auto-select first character for this device
    if (!d.selectedByDevice[deviceId]) {
      d.selectedByDevice[deviceId] = character.id;
    }

    this.db.write(d);
    return character;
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
