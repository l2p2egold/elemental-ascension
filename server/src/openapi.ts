import type { Express } from 'express';
import swaggerUi from 'swagger-ui-express';

export function registerOpenApi(app: Express) {
  const spec = {
    openapi: '3.0.0',
    info: {
      title: 'Elemental Ascension API',
      version: '0.1.0',
    },
    paths: {
      '/health': {
        get: {
          summary: 'Readiness / liveness',
          responses: { '200': { description: 'OK' } },
        },
      },
    },
  };

  app.get('/openapi.json', (_req, res) => res.json(spec));
  app.use('/docs', swaggerUi.serve, swaggerUi.setup(spec));
}
