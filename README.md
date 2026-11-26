# Campus Workshops (Bonus Lab)

ASP.NET Core web application for browsing and managing campus workshops with Entity Framework Core and SQLite.

## Features Implemented
- **Workshop Catalog:** Browse upcoming workshops and filter by category.
- **Editor Authentication & Authorization:** Local editor sign-in (LocalEditor with .editor-password.hash) and [Authorize] protection on ManageController routes.
- **Workshop Management:** Create new workshops and edit existing workshop details (such as remaining seats) with SQLite (campus.db) persistence.
- **Sign-Out Protection:** Signing out ends the editor session and redirects anonymous requests to /Manage/* to /Account/Login.

## Project Structure
- Controllers/ - AccountController.cs, ManageController.cs, and WorkshopsController.cs.
- Models/ - Domain and view models (Workshop, CatalogViewModel, CreateWorkshopsViewModel, LoginInput).
- Security/ - LocalEditor.cs and .editor-password.hash for local editor verification.
- Views/ - Razor views for catalog browsing, login, and workshop management.
- Data/ - CatalogDB.cs, WorkshopSeed.cs, and campus.db.
- Program.cs and WorkshopsSite.csproj - App startup, authentication/database setup, and .NET project configuration.

## Run Locally
1. Open PowerShell in BonusApp and run dotnet run.
2. Open the local URL printed in PowerShell, browse the catalog, sign in via /Account/Login as the local editor, and test creating or editing workshops under /Manage.
