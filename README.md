# Gram Sahayak

Gram Sahayak is a multilingual, voice-first MVP assistant for understanding Indian government schemes. It is a demonstration application using clearly labelled illustrative scheme data.

## Start the backend

Requirements: .NET 10 SDK.

```powershell
cd backend/GramSahayak.Api
dotnet run --urls http://localhost:5000
```

API documentation: `http://localhost:5000/openapi/v1.json` (OpenAPI map is enabled in Development).

## Start the frontend

Requirements: Node.js 22 and npm.

```powershell
cd frontend
npm install
npm start
```

Open `http://localhost:4200`.

## Main API endpoints

- `POST /api/conversation/message`
- `GET /api/schemes`
- `GET /api/schemes/{id}`
- `GET /api/health`

## Architecture

- `backend/GramSahayak.Domain`: domain models
- `backend/GramSahayak.Application`: DTOs, interfaces and application services
- `backend/GramSahayak.Infrastructure`: JSON repository and mock AI provider
- `backend/GramSahayak.Api`: controllers and dependency injection
- `frontend/src/app/core`: API, speech and shared models

## Demo data notice

The included schemes are illustrative sample records. URLs are general official portals, not verified claims about individual benefits or eligibility. Always confirm current rules and applications with the responsible government authority.

## Extending the mock AI

Implement `IAIConversationService` with a Claude, OpenAI or other provider and replace `MockAIConversationService` in `Program.cs`. Never commit API keys; use environment variables or a secret store.

Speech recognition and synthesis use browser APIs. Type input remains available on unsupported browsers.

## Run with Docker

Requirements: Docker Desktop with Compose.

```powershell
docker compose up --build
```

Open `http://localhost:4200`. The API is published at `http://localhost:5000`.

Stop the containers:

```powershell
docker compose down
```

## Pitch deck

The Gram Sahayak product pitch deck is available at [`pitchdeck/Gram-Sahayak-Pitch-Deck.pdf`](pitchdeck/Gram-Sahayak-Pitch-Deck.pdf).

## Demo video

- [Download the MP4 demo](pitchdeck/Gram-Sahayak-Demo.mp4)
- [YouTube upload description](pitchdeck/youtube-description.txt)
- [Video thumbnail](pitchdeck/Gram-Sahayak-Demo-thumbnail.jpg)
