import type { Express } from 'express';
import helmet from 'helmet';
import morgan from 'morgan';
import cors from 'cors';

export function bootstrap(app: Express) {
  // Security headers (safe defaults)
  app.use(helmet());

  // CORS (dev-friendly; tighten later)
  app.use(cors({ origin: true, credentials: true }));

  // Request logging
  app.use(morgan('combined'));
}
