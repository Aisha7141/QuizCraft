# QuizCraft

QuizCraft is a gamified learning platform developed as part of the ITPE3200 course.

The platform helps students learn course material through interactive activities, quizzes, flashcards and progress tracking. Students can earn points, complete learning activities and unlock modules as they progress.

> **Group project** in ITPE3200 Web Applications at OsloMet, autumn 2026.

## Project structure

The project contains two web applications:

### Subapp 1 – ASP.NET Core MVC

An ASP.NET Core MVC application built with .NET 10. It provides a server-rendered web application with learning activities, course materials and administrative functionality.

[See the Subapp 1 README](Subapp1-MVC/README.md).

### Subapp 2 – React + ASP.NET Core Web API

A React single-page application connected to an ASP.NET Core 10 Web API. The API handles business logic, authentication, data storage and game functionality.

[See the API README](Subapp2-React/api/README.md).

[See the React client README](Subapp2-React/client/README.md).

## Technologies

- C# and ASP.NET Core 10
- ASP.NET Core MVC and Web API
- React and JavaScript
- Entity Framework Core
- SQLite
- Git and GitHub

## Prerequisites

- .NET 10 SDK
- Node.js and npm (required for the React client)
- Git

## Running the applications

Each application can be started independently. Subapp 2 requires both its API and React client to be running.

### Subapp 1 – MVC

From the repository root, run:

```bash
cd Subapp1-MVC
dotnet run
```

Open the URL shown in the terminal.

### Subapp 2 – React + API

Start the API in one terminal:

```bash
cd Subapp2-React/api
dotnet run --launch-profile http
```

Start the React client in another terminal:

```bash
cd Subapp2-React/client
npm ci
npm run dev
```

Open the local URL printed by Vite in the terminal. The client sends API requests through the Vite proxy, so keep both the API and React client running.


## Login for testing

- **Admin:** `admin` / `Admin123!` (both apps)
- **Student:** register a new account

## Running the tests

```bash
cd Subapp1-Tests
dotnet test

cd ../Subapp2-React/api.Tests
dotnet test
```

## Development

The project is developed collaboratively using Git and GitHub. Each subapplication has its own README with more detailed setup, architecture and functionality information.

AI tools were used during development for explanations, suggestions and assistance. The group reviewed and adapted AI-generated suggestions.

## My contributions

I worked across the full stack: backend, frontend, testing, configuration and documentation.

### Backend (C#, ASP.NET Core, EF Core)
- Built the **Materials feature** in the MVC app: controller, repository and view models with full CRUD
- Wrote the **search and filtering** logic as a single EF Core query (module, type and text)
- Implemented **server-side access rules** for guests in the controllers
- Used the **repository pattern** with dependency injection, so the logic could be tested without a database

### Frontend (React, Razor, CSS)
- Set up the **React app** with React Router and the routing structure
- Built the **responsive layout**: a sidebar that turns into a drawer on mobile, a top bar and a home page
- Built the **Razor views** for listing, creating, editing and deleting materials
- Designed the **home pages** in both apps

### Authentication
- Implemented **client-side authentication** in React: `AuthContext`, `AuthProvider` (JWT stored with an expiry check and role handling), an auth service and a validated login page

### Testing
- Wrote **12 unit tests** for the Materials controller (xUnit + Moq)
- Tested both apps from a clean setup and documented CRUD flows with the browser's Network tab

### Configuration
- Found and fixed a **startup crash on new machines** by adding development configuration for the JWT key and the seeded admin account

### Documentation and design
- Wrote the sections on **database design, CRUD traceability, security and testing**
- Designed the **ER diagram** and the **UML activity diagram**

## Team

Built as a group of 5 students. See the contributors list for everyone involved.
