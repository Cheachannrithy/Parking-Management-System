# Parking Management System

A web application for managing parking slots, vehicle check-ins and check-outs, parking fees, payments, and parking history.

## Features

- **Dashboard:** View parking capacity, available and occupied slots, today's income, and recent activity.
- **Vehicle Check-In:** Register a vehicle and assign an available parking slot.
- **Parked Vehicles:** View vehicles currently inside the parking lot.
- **Vehicle Check-Out:** Calculate parking fees and record the payment method.
- **Receipt:** View and print receipts for completed parking sessions.
- **Parking History:** Search completed parking records by plate number, owner, or date.
- **Slot Management:** View, add, edit, delete, and set parking slots to Maintenance.
- **Rate Management:** Set hourly parking rates for each vehicle type.
- **User Management:** Create Admin and Staff accounts, reset passwords, and disable accounts.
- **Reports:** View income and vehicle counts for a selected date range.
- **Authentication:** Separate Admin and Staff accounts with role-based access.

## User Roles

| Admin | Staff |
|---|---|
| Manage parking slots and rates | Check in vehicles |
| Manage user accounts | Check out vehicles and record payments |
| View reports and parking history | View parked vehicles and parking history |
| Access all system features | View parking slots |

## Technology

- C# and ASP.NET Core MVC (.NET 8)
- Entity Framework Core 8
- Microsoft SQL Server
- Razor Views, HTML, CSS, and JavaScript

## Requirements

- Visual Studio 2022 or .NET 8 SDK
- Microsoft SQL Server (LocalDB, Express, or full SQL Server)

## Setup and Run

1. Clone or download this repository.
2. Open `appsettings.json` and update `DefaultConnection` to match your SQL Server instance.
3. Open the project folder in Visual Studio 2022, or open a terminal in the project folder.
4. Restore packages and run the application:

```bash
dotnet restore
dotnet run
```

5. Open the local URL shown in the terminal and sign in.

The application creates the database and tables on first run and adds initial demo data, including 6 car slots, 4 motorbike slots, and default hourly rates.

## Demo Accounts

| Role | Username | Password |
|---|---|---|
| Admin | `admin` | `admin123` |
| Staff | `staff` | `staff123` |

Change these demo passwords before using the application in a real environment.

## How to Use

**Admin**
1. Sign in with the Admin account.
2. Manage parking slots, hourly rates, and user accounts.
3. Monitor vehicles and parking activity from the dashboard.
4. View parking history and reports.

**Staff**
1. Sign in with the Staff account.
2. Check in vehicles by entering the vehicle details and selecting an available slot.
3. Check out vehicles, collect the calculated fee, and record the payment method.
4. View parking history and print receipts.

## Project Structure

```text
Controllers/   MVC controllers
Data/          Database context and seeding
Models/        Application data models
Services/      Fee calculation and password helpers
Views/         Razor views
wwwroot/       CSS, JavaScript, and static files
Program.cs     Application configuration
appsettings.json
```

## Database Note

The application uses `Database.EnsureCreated()` to create the database and tables on first run, then seeds the initial accounts, parking slots, and rates. It does not automatically apply EF Core migrations.

---

**Note:** This is an educational project. Change the default demo passwords and review the security settings before deploying it publicly.
