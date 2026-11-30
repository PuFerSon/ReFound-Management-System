# ReFound — Campus Lost & Found Management System

ReFound is a web-based campus lost and found management and item recovery system built with **ASP.NET Core MVC**, **Entity Framework Core (SQLite)**, and local **Ollama** AI matching.

## Features

- **Found Items Catalog:** Browse, filter, and inspect found items with photo uploads, category tags, and status tracking (`Unclaimed` / `Claimed`).
- **Lost Item Reports:** Authenticated students and staff can submit lost item reports with optional photos and contact details.
- **Claim Request Workflow:** Logged-in users can submit claims on unclaimed items; Admins review, approve (automatically marking the item `Claimed` and rejecting competing pending claims), or reject requests.
- **AI-Assisted Smart Search & Proactive Matching:** Integrates with a local Ollama model (`refound-model`) for semantic search on found items and automatic potential match suggestions on lost item reports, with automatic keyword-scoring fallback when Ollama is offline.
- **Role-Based Access & Security:** Cookie authentication with `Student` and `Admin` roles, PBKDF2 password hashing, anti-forgery protection, file upload validation (`.jpg`, `.jpeg`, `.png`, `.webp` up to 5 MB), security response headers, and fixed-window rate limiting on AI endpoints.
- **Admin Inventory Export:** Export the found items catalog to CSV.

## Tech Stack

- **Backend:** C# / ASP.NET Core MVC (.NET)
- **Database:** SQLite with Entity Framework Core Migrations
- **Frontend:** Razor Views, Bootstrap 5
- **AI Integration:** Local Ollama REST API (`http://localhost:11434`)

## Project Structure

```text
ReFound/
├── Constants/          # Role and status constants (AppConstants.cs)
├── Controllers/        # MVC controllers (Account, FoundItems, LostItemReports, ClaimRequests, Home)
├── Data/               # ApplicationDbContext and database configuration
├── Migrations/         # EF Core SQLite migrations
├── Models/             # Entity models and ViewModels
├── Services/           # Shared services (ImageStorageService)
├── Validation/         # Custom validation attributes (NotFutureDateAttribute)
├── Views/              # Razor UI views
├── wwwroot/            # Static assets and uploaded item photos (/uploads)
├── appsettings.json    # Connection string and Ollama configuration
└── Program.cs          # Middleware, auth, CSP headers, and rate limiting setup
```

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (8.0 or later)
- [Ollama](https://ollama.com/) *(optional — the app automatically falls back to keyword matching if Ollama is not running)*

### 1. Clone and Configure

```bash
git clone [https://github.com/PuFerSon/ReFound-Management-System.git](https://github.com/PuFerSon/ReFound-Management-System.git)
cd ReFound-Management-System/ReFound
```

Default settings in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=ReFound.db"
  },
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "Model": "refound-model"
  }
}
```

### 2. Apply Database Migrations

```bash
dotnet ef database update
```

### 3. Set Up & Run Ollama (Optional)

ReFound uses a custom Ollama model (`refound-model`) built from the repository's `Modelfile` to rank semantic matches for both **Smart Search** (`/FoundItems/SmartSearch`) and **Proactive Lost-Item Matching** (`/LostItemReports/Details/{id}`).

1. **Install Ollama** from [ollama.com](https://ollama.com/) and verify it is available in your terminal:
   ```bash
   ollama --version
   ```
2. **Build the custom `refound-model`** from the folder containing `Modelfile` (Ollama will automatically pull the base model defined in `FROM` if it isn't downloaded yet):
   ```bash
   ollama create refound-model -f Modelfile
   ```
3. **Ensure the Ollama server is running** on `http://localhost:11434` (the Ollama desktop app starts this automatically in the background, or you can start it manually):
   ```bash
   ollama serve
   ```
4. **Verify the model is ready:**
   ```bash
   ollama list
   ```
   Confirm `refound-model` appears in the output. *(If Ollama is stopped or unreachable, ReFound catches the connection timeout and seamlessly falls back to local keyword scoring.)*

### 4. Run the Application

```bash
dotnet run
```

Open the local URL shown in the console (or press **F5** in Visual Studio).

- **Admin Account:**
  - **Email:** `zapper50015@gmail.com`
  - **Password:** `admin123`
- **Student Accounts:** Register any new account through `/Account/Register` (new registrations default to the `Student` role).
