# QuizCraft React client

## Run locally

Install the .NET 10 SDK and Node.js with npm. From the repository root, open two terminals.

In the first terminal, start the API:

```bash
cd Subapp2-React/api
dotnet run --launch-profile http
```

The API listens at `http://localhost:5290`. Keep this terminal running. On first startup, it creates and seeds its local SQLite databases.

In the second terminal, install the client dependencies and start React:

```bash
cd Subapp2-React/client
npm ci
npm run dev
```

Open the local URL printed by Vite in the terminal. The client sends `/api` requests through the Vite proxy to the API on port `5290`, so both processes must be running.

For API setup details and seeded account information, see the [API README](../api/README.md).
