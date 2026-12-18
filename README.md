# Agri-Energy Connect (Prototype)

A prototype web application that connects farmers with green energy and sustainable farming solutions. Built with C# and ASP.NET Core Razor Pages as a learning project.

## What the system does

**Farmers** can:
- Log in securely
- Add products (name, category, production date)
- View only their own products

**Employees** can:
- Log in securely
- Add new farmer profiles (this also creates the farmer's login)
- View all farmers and the products of a specific farmer
- Search and filter products by farmer, product type and date range

Each role can only open its own pages. Other pages show "Access denied".

## Demo accounts

| Role | Email | Password |
|------|-------|----------|
| Employee | employee@agri.com | Employee@123 |
| Farmer | thandi@agri.com | Farmer@123 |
| Farmer | pieter@agri.com | Farmer@123 |

These are practice passwords for demonstration only.

## Setting up your computer

1. Install the .NET SDK from https://dotnet.microsoft.com/download
2. Install Visual Studio Code from https://code.visualstudio.com and add the C# Dev Kit extension (or use Visual Studio on Windows).
3. Install Git from https://git-scm.com

## Building and running

Open a terminal and run:

    git clone https://github.com/Niyonzima10/AgriEnergyConnect.git
    cd AgriEnergyConnect
    dotnet tool install --global dotnet-ef
    dotnet ef database update
    dotnet run

Then open the address shown in the terminal (for example http://localhost:5041) in your browser.

On first start, the app creates the database file and fills it with sample farmers and products.

## Technology

- C# and ASP.NET Core Razor Pages
- Entity Framework Core with a SQLite database
- ASP.NET Core Identity for login, password hashing and roles
- Bootstrap for the responsive layout

## Database

Two main tables: **Farmers** and **Products**. Each product belongs to one farmer (one farmer has many products). Login accounts and roles are stored in the standard Identity tables.

## Validation and security

- Required fields, length limits, email and phone format checks
- Production dates cannot be in the future
- Passwords are hashed, never stored as plain text
- Farmers only see their own products, enforced on the server
- Errors while saving show a friendly message instead of crashing

## Possible future improvements

- Green energy marketplace and product comparison
- Discussion forums and training resources
- Funding and grants information
- Automated tests
