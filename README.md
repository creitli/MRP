RESTful HTTP-Server in C# (.NET 10, HttpListener) mit PostgreSQL-Persistenz (Docker). Projekt für die Lehrveranstaltung SWEN1, FH Technikum Wien.

GitHub: https://github.com/creitli/MRP
Voraussetzungen
    - .NET 10 SDK
    - Docker (unter Windows: Docker Desktop mit WSL 2)
    - curl und bash für das Testskript (unter Windows: Git Bash)
    
Starten:

1. Datenbank starten
docker compose up -d
2. Server starten
dotnet run --project src/Backend
    - host: localhost:8080
3. testen
bash tests/curl-tests.sh

Projektstruktur

MRP/
├── db/init.sql                 Datenbankschema
├── docker-compose.yml          PostgreSQL-Container
├── src/Backend/
│   ├── Server/                 HttpListener-Wrapper, Request/Response-Objekt
│   ├── Handlers/               Routing und HTTP ↔ Service (JSON, Statuscodes)
│   ├── Services/               Geschäftslogik, Validierung, Berechtigungen
│   ├── Repositories/           SQL-Zugriff (Npgsql), je mit Interface
│   ├── Models/                 Datenklassen
│   ├── Exceptions/             fachliche Exceptions → HTTP-Statuscodes
│   └── Program.cs              Composition Root (Objekte erzeugen und verbinden)
├── tests/curl-tests.sh         Integrationstests mit curl
├── protocol.md                 Entwicklungsprotokoll
└── README.md





