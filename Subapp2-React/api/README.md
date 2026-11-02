# QuizCraft API (Subapp 2 backend)

ASP.NET 10 Web API for the React version of QuizCraft. It runs on its own, with its own SQLite databases.

## Run it

```bash
cd Subapp2-React/api
dotnet build        # 0 warnings
dotnet run          # http://localhost:5290
```

On first start the API creates `SpillDatabase.db` and `IdentityDatabase.db`, applies the migrations and seeds:
the starter questions from Subapp 1, 6 tags linked to the quiz questions, and the admin account.

| Account | Username | Password |
|---|---|---|
| Admin (seeded) | `admin` | `Admin123!` |
| Player | register with `POST /api/auth/register` | min. 6 characters, one lowercase letter and one number |

Check that it works: open `http://localhost:5290/openapi/v1.json`, or run the requests in `QuizCraft.Api.http`.

If you change the model later:
```bash
dotnet ef migrations add <Name> --context SpillDbContext --output-dir Migrations/Spill
```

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
5. Logged-in users get **403** when they start or submit a quiz in a locked module. Guests can play everything, but nothing is saved.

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

- The JWT key in `appsettings.json` is for development. For a real deployment, move it to user secrets or an environment variable (`Jwt__Key`).
- CORS allows `http://localhost:5173`. With the Vite proxy (`/api -> http://localhost:5290`) CORS isn't needed at all.
