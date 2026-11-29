# QuizCraft API (Subapp 2 backend)

ASP.NET 10 Web API for the React version of QuizCraft. It runs on its own, with its own SQLite databases.

## Run it

```bash
cd Subapp2-React/api
dotnet build        # 0 warnings
dotnet run          # http://localhost:5290
```

On first start, the API creates both SQLite databases, applies migrations and seeds the starter content. It creates an admin only when the `SeedAdmin` settings are configured.

For local development, store secrets with .NET User Secrets (never commit them):

```bash
openssl rand -base64 48
# Use the generated value as the JWT key (at least 32 characters).
dotnet user-secrets set "Jwt:Key" "<generated-random-key>" --project QuizCraft.Api.csproj
dotnet user-secrets set "SeedAdmin:UserName" "<admin-username>" --project QuizCraft.Api.csproj
dotnet user-secrets set "SeedAdmin:Email" "<admin-email>" --project QuizCraft.Api.csproj
dotnet user-secrets set "SeedAdmin:Password" "<new-admin-password>" --project QuizCraft.Api.csproj
```

The admin password must be at least 6 characters and include a lowercase letter and a digit. Use the same username as Subapp 1 if you want, but the API stores its own account. If that username already exists in the API Identity database, changing the secret does not reset its password. For deployment, configure `Jwt__Key`, `SeedAdmin__UserName`, `SeedAdmin__Email`, and `SeedAdmin__Password` as environment variables.

## Structure

```
Controllers/     HTTP only: routes, status codes, [Authorize]. Return DTOs.
Services/        Business logic: scoring, unlocking, points, shuffling, search, JWT.
Repositories/    DAL: one interface + class per entity, async EF Core queries.
DTOs/            What goes over the wire, with validation attributes. DtoMappings converts entity <-> DTO.
Models/          EF Core entities.
Data/            DbContexts and seeding.
Infrastructure/  Global exception handler, DomainException.
```

Request flow: `Controller -> Service -> Repository -> SpillDbContext`.
Simple CRUD controllers call the repository directly; anything with rules goes through a service.

## Entities

| Entity | CRUD | Notes |
|---|---|---|
| Quiz | admin | multiple choice, 1 answer + 3 alternatives |
| Tag | admin | **many-to-many with Quiz** (join table `QuizTag`) |
| FlashCard | admin | |
| FillInBlank | admin | sentence must contain exactly one `____` |
| SortMatch | admin | term + definition |
| Material | admin | links to Canvas, type = Lecture / Demo / Reading / Info |
| QuizAttempt | created by `POST /api/quizzes/submit` | one finished quiz per user |

## The complex domain rule (`Services/ProgressService.cs`)

1. Quizzes are **scored on the server**. The play endpoint never sends the correct answer.
2. An attempt **passes at 70 %** or more (rounded down).
3. **Modules unlock in order.** Module 1 is always open; module N opens when module N-1 is passed. Modules with no quiz questions don't block the chain.
4. **Points only on the first passing attempt** of a module: 10 per correct answer + 20 for a perfect score. Replays give 0, so points can't be farmed.
5. Logged-in users get **403** when they start or submit a game in a locked module. Guests can play every module through the API, but their attempts are not saved. The React interface only exposes Module 1 to guests; this restriction is not enforced by the API.

All the numbers live in `Services/GameRules.cs`.

## Endpoints

| Method | Route | Who | Notes |
|---|---|---|---|
| POST | `/api/auth/register` | anyone | returns token + user |
| POST | `/api/auth/login` | anyone | username or email; returns JWT with role claims |
| GET | `/api/auth/me` | logged in | |
| GET | `/api/quizzes/play?module=` | anyone | 5 random questions, shuffled answers, no answer key |
| POST | `/api/quizzes/submit` | anyone | scored on server; saved + points for logged-in users |
| GET | `/api/progress` | logged in | points, best %, passed and unlocked per module |
| GET | `/api/progress/attempts` | logged in | attempt history |
| GET | `/api/flashcards/play?module=` | anyone | |
| GET | `/api/fillinblanks/play?module=` | anyone | |
| GET | `/api/sortmatches/play?module=` | anyone | terms + shuffled definitions, matched by id |
| GET | `/api/search?module=&text=&type=` | anyone | searches all content; type = FlashCard, Quiz, FillInBlank, SortMatch, Material |
| GET | `/api/quizzes?module=&search=&tagId=` | admin | includes answers and tags |
| GET | `/api/flashcards?module=&search=` | anyone | same for `fillinblanks`, `sortmatches` |
| GET | `/api/materials?module=&search=&type=` | anyone | |
| GET | `/api/tags` | anyone | includes `quizCount` |
| GET | `/api/{resource}/{id}` | see above | 404 if missing |
| POST | `/api/{resource}` | admin | 201 + Location header |
| PUT | `/api/{resource}/{id}` | admin | 204, or 404 |
| DELETE | `/api/{resource}/{id}` | admin | 204, or 404 |

`{resource}` = `quizzes`, `flashcards`, `fillinblanks`, `sortmatches`, `materials`, `tags`.
Send the token as `Authorization: Bearer <token>`.

## Errors

Every error is a ProblemDetails JSON body, so the client can handle them the same way.

| Status | When | Body |
|---|---|---|
| 400 | validation failed | `errors: { "question": ["..."], "answer": ["..."] }` (camelCase field names) |
| 400 / 403 / 409 | a game rule was broken (unknown tag, locked module, duplicate tag name) | `detail` with a readable message |
| 401 | no / invalid token, wrong password | |
| 403 | logged in but not admin | |
| 404 | id does not exist | |
| 500 | anything unexpected | generic message; the real exception is only in the server log |

## Notes

- JWT signing keys and seed-admin credentials must stay in User Secrets locally or environment variables in deployment.
- CORS allows `http://localhost:5173`. With the Vite proxy (`/api -> http://localhost:5290`) CORS isn't needed at all.
