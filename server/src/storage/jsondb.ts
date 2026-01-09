import fs from 'node:fs';
import path from 'node:path';

export type JsonValue = any;

function ensureDir(p: string) {
  fs.mkdirSync(p, { recursive: true });
}

function atomicWrite(filePath: string, data: string) {
  const dir = path.dirname(filePath);
  ensureDir(dir);
  const tmp = `${filePath}.tmp-${process.pid}-${Date.now()}`;
  fs.writeFileSync(tmp, data, 'utf8');
  fs.renameSync(tmp, filePath);
}

export class JsonDb<T extends JsonValue> {
  private readonly filePath: string;
  private readonly defaultValue: T;

  constructor(filePath: string, defaultValue: T) {
    this.filePath = filePath;
    this.defaultValue = defaultValue;
  }

  read(): T {
    try {
      if (!fs.existsSync(this.filePath)) return this.defaultValue;
      const raw = fs.readFileSync(this.filePath, 'utf8');
      if (!raw.trim()) return this.defaultValue;
      return JSON.parse(raw) as T;
    } catch {
      return this.defaultValue;
    }
  }

  write(value: T): void {
    atomicWrite(this.filePath, JSON.stringify(value, null, 2) + '\n');
  }
}
