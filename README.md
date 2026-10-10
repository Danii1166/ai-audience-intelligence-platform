# AI Audience Intelligence Platform

ASP.NET Core 8 API + Angular 19 client for ICP/persona generation, weighted lead scoring (Fit / Intent / Engagement), and retrieval chat over audience segments.

## Solution layout

| Project | Role |
|---------|------|
| `AudienceIntel.Domain` | Entities: Audience, Lead, LeadScore, PersonaProfile, ChatTurn |
| `AudienceIntel.Application` | Ports + use cases: UploadAudience, ScoreLeads, GeneratePersona, AskAudienceQuestion |
| `AudienceIntel.Infrastructure` | In-memory seed (~8 B2B leads), WeightedLeadScoringService, TemplatePersonaGenerator, RetrievalAudienceChatService, Null/Echo `ILlmClient` |
| `AudienceIntel.Api` | HTTP endpoints on port **5091**, CORS, health, problem details |
| `AudienceIntel.UnitTests` | Scoring monotonicity/weights, persona segment traits, out-of-scope chat refusal |
| `web/` | Angular 19 dashboard, lead table, persona card, chat panel |

## Prerequisites

- .NET 8 SDK
- Node.js 20+ (for Angular CLI)

```bash
export DOTNET_ROOT=$HOME/.dotnet
export PATH=$HOME/.dotnet:$PATH
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export NG_CLI_ANALYTICS=false
```

## Run API

```bash
dotnet run --project src/AudienceIntel.Api
```

- Base URL: `http://localhost:5091`
- Health: `GET /health`
- Swagger: `/swagger` (Development)
- Seeded audience id: `11111111-1111-1111-1111-111111111111`

### Key endpoints

- `GET /api/audiences`
- `POST /api/audiences` — upload JSON lead records
- `GET /api/audiences/{id}/leads`
- `POST /api/audiences/{id}/score`
- `POST /api/audiences/{id}/persona` / `GET .../persona`
- `POST /api/audiences/{id}/chat` / `GET .../chat`

### Scoring weights

Configured in `appsettings.json` under `LeadScoring` (must sum to 1.0):

- Fit `0.40`, Intent `0.35`, Engagement `0.25`

`Llm:Mode` is `Null` by default (`Echo` available for plumbing). Chat answers from lead/persona context without an external model; `ILlmClient` is ready for Azure OpenAI later.

## Run Angular

```bash
cd web
npm start
```

App expects `apiBaseUrl` `http://localhost:5091` (see `src/environments/environment.ts`).

## Test / build

```bash
dotnet build AudienceIntel.sln
dotnet test AudienceIntel.sln
cd web && npm run build
```

## Design notes

- Clean architecture boundaries: Domain ← Application ← Infrastructure / Api
- Retrieval chat refuses out-of-scope prompts
- UI: charcoal + electric blue, Manrope + IBM Plex Mono for metrics

## Testing

- **xUnit** — `dotnet test` (see `tests/`)
- **Jasmine + Karma** — `cd web && npm run test:ci`

Details: [TESTING.md](./TESTING.md)

## Docker

```bash
docker compose up --build
```

- API: `Dockerfile` (ASP.NET Core 8)
- Web: `Dockerfile.web` (Angular build + nginx)
