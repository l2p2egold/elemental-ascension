export type CharacterId = string;

export type ApiError = {
  code: string;
  message: string;
};

export type EACharacter = {
  id: CharacterId;
  deviceId: string;
  name: string;
  raceId: string;
  classId: string;
  elementId: string;
  level: number;
  createdAt: string;
};

export type ListCharactersResponse = {
  ok: boolean;
  characters: EACharacter[];
  selectedId?: CharacterId;
  error?: ApiError;
};

export type CreateCharacterRequest = {
  name: string;
  raceId?: string;
  classId?: string;
  elementId?: string;
};

export type CreateCharacterResponse = {
  ok: boolean;
  character?: EACharacter;
  error?: ApiError;
};

export type SelectCharacterResponse = {
  ok: boolean;
  selectedId?: CharacterId;
  error?: ApiError;
};

export type DeleteCharacterResponse = {
  ok: boolean;
  deletedId?: CharacterId;
  selectedId?: CharacterId;
  error?: ApiError;
};
