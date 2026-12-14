# LabVault — Minimal ASP.NET Core MVC Website

A complete, minimal **ASP.NET Core MVC (.NET 8)** web application featuring **ASP.NET Core Identity**, **Role-Based Access Control (`Admin` & `User`)**, **CRUD operations**, **consistent CSS styling**, and **JavaScript interactivity**.

## Features Implemented
- **Authentication (ASP.NET Core Identity):** Login, Registration, Logout, and password security.
- **Role-Based Access Control:**
  - Two roles: `Admin` and `User`.
  - Seeded `Admin` account on startup (`admin@labvault.local` / `Admin@123!`).
  - Every newly registered user is assigned the `User` role automatically.
  - Server-side protection using `[Authorize]` and `[Authorize(Roles = "Admin")]`.
  - Role-aware UI using `User.IsInRole("Admin")`.
- **CRUD Operations (`EquipmentItem`):**
  - **Admin:** Create, Read, Update, and Delete equipment items.
  - **User:** Read-only access (can view catalog and item details, no edit or delete privileges).
- **Role-Tailored Homepage:** Different dashboard views and quick actions for `Admin` vs `User`.
- **JavaScript Interactivity (`wwwroot/js/site.js`):**
  1. **Client-Side Form Validation:** Instant validation on Login, Register, and Equipment forms.
  2. **Dynamic Content Updates (AJAX / Fetch):** Live search/filter, AJAX Quick-Add (Admin), and AJAX Delete (Admin) without refreshing the page.

## How to Run
1. Make sure you have the **.NET 8 SDK** installed.
2. Open the project folder in your terminal or Visual Studio:
   ```bash
   dotnet restore
   dotnet run
   ```
3. Open the URL shown in the terminal (e.g., `https://localhost:5001` or `http://localhost:5000`).
4. The SQLite database (`labvault.db`), roles (`Admin`, `User`), default Admin account, and sample equipment items are created automatically on startup.

## Default Admin Credentials
- **Email:** `admin@labvault.local`
- **Password:** `Admin@123!`
