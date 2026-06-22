# TechShop

An e-commerce web application for tech products (laptops, smartphones, tablets, smart watches, and accessories), built as a university project.

Built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core 10 (Code First)**, **ASP.NET Core Identity**, and **Bootstrap 5**. Supports 4 languages (English, Arabic, Spanish, Chinese) with currency conversion.

---

## Features

- Browse and filter products by category
- User registration, login, and profile management
- Shopping cart with AJAX (no page refresh)
- Checkout with Cash on Delivery or Credit Card (demo)
- Order history and cancellation
- Admin dashboard: manage products, categories, orders, and users
- Multi-language support (EN / AR / ES / ZH) with currency conversion

---

## Tech Stack

| | |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Database | SQL Server |
| ORM | Entity Framework Core 10 (Code First + Migrations) |
| Auth | ASP.NET Core Identity |
| Frontend | Bootstrap 5.3, jQuery, Font Awesome 6 |

---

## Setup & Run

### Prerequisites
- Visual Studio 2022 with the **ASP.NET and web development** workload
- .NET 10 SDK
- SQL Server (any recent version) with Windows Authentication

### Step 1 — Configure the Connection String

Open `appsettings.json` and update the connection string to match your SQL Server:

```json
"DefaultConnection": "Server=localhost;Database=TechShopDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

Common alternatives:
- SQL Server Express: `Server=.\SQLEXPRESS;...`
- LocalDB: `Server=(localdb)\MSSQLLocalDB;...`

### Step 2 — Run Migrations

Open **Package Manager Console** (`Tools → NuGet Package Manager → Package Manager Console`) and run:

```powershell
Add-Migration InitialCreate
Update-Database
```

This creates the `TechShopDB` database with all tables.

### Step 3 — Run the Project

Press **F5**. The app will open in the browser and automatically seed:
- 5 categories
- 10 sample products
- Default admin account

---

## Default Login

| Role | Email | Password |
|------|-------|----------|
| Admin | `admin@techshop.com` | `Admin@123` |

You can also register a new account — it will be a regular user by default.

---

## Troubleshooting

**Cannot connect to SQL Server** — Check the connection string in `appsettings.json` and make sure the SQL Server service is running.

**"Table already exists" error** — The database already has tables. Run `Drop-Database` in PMC then `Update-Database` to start fresh.

**No migrations found** — You skipped Step 2. Run `Add-Migration InitialCreate` then `Update-Database`.
