export type CharacterId = string;

export type EACharacter = {
  id: CharacterId;
  deviceId: string;
  name: string;
  raceId: string; // keep string for now, move to enums later
  classId: string; // idem
  elementId: string; // idem (7-element system later)
  level: number; // start 1
  createdAt: string; // ISO
};

export type ListCharactersResponse = {
  ok: true;
  characters: EACharacter[];
  selectedId?: CharacterId;
};

export type CreateCharacterRequest = {
  name: string;
  raceId?: string;
  classId?: string;
  elementId?: string;
};

export type CreateCharacterResponse = {
  ok: true;
  character: EACharacter;
};

export type SelectCharacterResponse = {
  ok: true;
  selectedId: CharacterId;
};

export type ErrorResponse = {
  ok: false;
  error: {
    code: string;
    message: string;
  };
};
