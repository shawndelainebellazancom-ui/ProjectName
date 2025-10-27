# API Documentation

## Prompts API

### Endpoints
- `GET /api/prompts` - Get all prompts
- `GET /api/prompts/{id}` - Get prompt by ID
- `POST /api/prompts` - Create new prompt
- `PUT /api/prompts/{id}` - Update prompt
- `PATCH /api/prompts/{id}/state` - Update state only
- `DELETE /api/prompts/{id}` - Soft delete
- `DELETE /api/prompts/{id}?permanent=true` - Hard delete

### DTOs
See source code for complete DTO definitions. 