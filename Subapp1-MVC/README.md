## QuizCraft – Subapp 1 (MVC)

This repository contains an ASP.NET Core MVC application targeting .NET 10.

The project template (empty files) was initially generated with AI in VS Code. The application was then developed and modified by the group.

## Prerequisites

* .NET SDK 10.0 or newer
* Node.js and npm (installed locally for future frontend tooling)

## Run the website

1. Open a terminal in the project folder.
2. Run: dotnet run
3. Open the URL shown in the terminal in your browser.

To stop the application, press `Ctrl+C`.

## Build the project

dotnet build

## Module access

Guests can play Module 1 only. Opening a later module redirects guests to login. Signed-in users unlock modules by passing the previous module quiz; guest quiz attempts are not saved.

## Illustrations

The illustrations used in the application are from unDraw. They are freely available for use.

## Sources and inspiration

The project is based on the ITPE3200 course material and ASP.NET Core MVC concepts taught in the course.

AI tools were used during development for explanations, suggestions, and assistance with understanding and writing code. The group reviewed and adapted the generated suggestions to fit the project.

## Configure the admin account for local development

The application creates the admin account only when `SeedAdmin` settings are configured. The password must be at least 8 characters and contain at least one lowercase letter and one digit. Store local values with .NET User Secrets; do not commit passwords or other credentials:

```bash
dotnet user-secrets set "SeedAdmin:UserName" "your-admin-username" --project WebApp.csproj
dotnet user-secrets set "SeedAdmin:Email" "you@example.com" --project WebApp.csproj
dotnet user-secrets set "SeedAdmin:Password" "use-a-unique-strong-password" --project WebApp.csproj
```

For deployment, configure `SeedAdmin__UserName`, `SeedAdmin__Email`, and `SeedAdmin__Password` as environment variables in the hosting environment.
