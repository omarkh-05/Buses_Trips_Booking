# Buses Trips Booking

A bus trip booking system built with **.NET 9** and **SQL Server**. It lets customers browse national and international trips, pick seats and book tickets, while administrators manage buses, drivers, routes, trips, bookings, payments and reports.

The solution contains two Windows desktop applications, a secured REST API, a three-layer core (Models / Data / Business) and a database backup service.

> This repository is also the subject of a **Software Documentation** university course project. The documentation package (plan, SRS, SDD, code/API docs, user guides) is being added under [`docs/`](docs/) milestone by milestone.

---

## Table of Contents

1. [Features](#features)
2. [Architecture](#architecture)
3. [Repository Structure](#repository-structure)
4. [Tech Stack](#tech-stack)
5. [Getting Started](#getting-started)
6. [REST API Overview](#rest-api-overview)
7. [Documentation](#documentation)
8. [Team](#team)

---

## Features

**Customer app (`ClientBusesBooking`)**

- Sign up and log in
- Browse all, national and international trips
- Choose seats on a bus seat map and book a trip
- View booking tickets and manage the customer profile

**Admin app (`BusesBooking`)**

- Manage buses and drivers
- Manage original and seasonal routes
- Manage trips, bookings, tickets, customers and payments
- Reports and user management

**REST API (`BusBookingRestApi`)**

- JWT authentication (login, register, refresh, logout) with `Admin` / `Client` roles
- Trips, trip times, seat availability, price calculation, bookings and tickets
- Swagger UI for exploring and testing the endpoints
- Rate limiting on the authentication endpoints

**Backup service (`BusBookingBackupService`)**

- Windows background service that creates timestamped `.bak` backups of the database and writes a log file

---

## Architecture

```
┌────────────────────┐   ┌────────────────────┐
│  ClientBusesBooking │   │    BusesBooking     │
│  (WinForms, client) │   │   (WinForms, admin) │
└─────────┬──────────┘   └─────────┬──────────┘
          │ HTTPS (JWT)             │
          ▼                         │
┌────────────────────┐              │
│  BusBookingRestApi  │              │
│  (ASP.NET Core)     │              │
└─────────┬──────────┘              │
          ▼                         ▼
        ┌─────────────────────────────┐
        │  BussinessLayer (business)   │
        ├─────────────────────────────┤
        │  DataLayer (EF Core)         │
        ├─────────────────────────────┤
        │  ModelsLayer (entities/DTOs) │
        └───────────────┬─────────────┘
                        ▼
                  SQL Server
                        ▲
         BusBookingBackupService (backups)
```

---

## Repository Structure

| Project                   | Type                        | Purpose                                                     |
| ------------------------- | --------------------------- | ----------------------------------------------------------- |
| `ModelsLayer`             | Class library               | Entities, API DTOs and auth request/response models         |
| `DataLayer`               | Class library               | `AppDbContext`, data access classes and EF Core migrations  |
| `BussinessLayer`          | Class library               | Business logic, authentication service and password hashing |
| `BusBookingRestApi`       | ASP.NET Core Web API        | REST API with JWT auth and Swagger                          |
| `ClientBusesBooking`      | WinForms (`net9.0-windows`) | Customer desktop application                                |
| `BusesBooking`            | WinForms (`net9.0-windows`) | Administrator desktop application                           |
| `BusBookingBackupService` | Worker service              | Database backup service                                     |
| `Icons`                   | Assets                      | Images used by the desktop applications                     |

The database has 15 entity sets, among them `Users`, `Customers`, `Buses`, `Drivers`, `Countries`, `Cities`, `Routes`, `RoutePrices`, `Trips`, `TripTimes`, `Bookings`, `Tickets` and `Payments`.

---

## Tech Stack

- **Language / runtime:** C# on .NET 9
- **Database:** Microsoft SQL Server with Entity Framework Core 9
- **Web API:** ASP.NET Core, JWT Bearer authentication, Swashbuckle (Swagger UI)
- **Desktop UI:** Windows Forms with custom controls
- **Security:** BCrypt password hashing, role and ownership-based authorization policies
- **Tooling:** Visual Studio 2022 or later, Git and GitHub

---

## Getting Started

### Prerequisites

- Windows (the desktop apps and the backup service are Windows only)
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (local instance, Express is enough) and SQL Server Management Studio (optional)
- Visual Studio 2022 or later (recommended)

### 1. Clone the repository

```bash
git clone https://github.com/omarkh-05/Buses_Trips_Booking.git
cd Buses_Trips_Booking
```

### 2. Configure the database connection

The database name is `Buses_BookingSystem`. Set the connection string in these files so it points to your own SQL Server instance and credentials:

- `DataLayer/appsettings.json` → `ConnectionStrings:Buses_BookingSystem`
- `BusBookingRestApi/appsettings.json` → `ConnectionStrings:Buses_BookingSystem`
- `BusBookingBackupService/appsettings.json` → `ConnectionStrings:DefaultConnection`

Do not commit real passwords. Prefer environment variables or user secrets for your own credentials.

### 3. Create the database

The repository contains EF Core migrations in `DataLayer/Migrations`. From the repository root, apply them with:

```bash
dotnet ef database update --project DataLayer --startup-project BusBookingRestApi
```

Alternatively, in Visual Studio open **Package Manager Console**, set `DataLayer` as the default project and run `Update-Database`.

### 4. Set the JWT secret

The API reads its signing key from the configuration key `BusBooking_JWT_Key`. Provide it as an environment variable or with user secrets, for example:

```bash
cd BusBookingRestApi
dotnet user-secrets set "BusBooking_JWT_Key" "<a-long-random-secret-at-least-32-characters>"
```

The API refuses to start if this key is missing.

### 5. Run the REST API

```bash
cd BusBookingRestApi
dotnet run
```

The API listens on `http://localhost:5281` (and `https://localhost:7018` with the HTTPS profile). In development, Swagger UI opens at `/swagger`.

### 6. Run the desktop applications

Open the solution of the project you want in Visual Studio and run it, or use the CLI:

```bash
dotnet run --project ClientBusesBooking   # customer app
dotnet run --project BusesBooking         # admin app
```

The customer app calls the API at `https://localhost:7018/` by default (see `ModelsLayer/Api DTO'S/HttpClientHelper.cs`), so start the API with the HTTPS profile first.

### 7. (Optional) Backup service

Edit the `Folders:Backup` and `Folders:Log` paths in `BusBookingBackupService/appsettings.json` to folders that exist on your machine, then run the worker (`dotnet run --project BusBookingBackupService`) or install it as a Windows service.

> The log path in `DataLayer/appsettings.json` (`LogPath:Path`) is also machine specific; update it before running the admin app.

---

## REST API Overview

Base route: `/api/{controller}`. Endpoints marked 🔒 need a Bearer token.

**Auth (`/api/Auth`)**

| Method | Endpoint    | Description                                  |
| ------ | ----------- | -------------------------------------------- |
| POST   | `/Login`    | Log in and receive access and refresh tokens |
| POST   | `/Register` | Register a new customer                      |
| POST   | `/Refresh`  | Refresh the access token                     |
| POST   | `/Logout`   | Log out and clear the refresh-token cookie   |

**Booking (`/api/BusBookingRest`)**

| Method         | Endpoint                            | Description                                    |
| -------------- | ----------------------------------- | ---------------------------------------------- |
| GET 🔒         | `/MyProfile`                        | Get the logged-in customer profile             |
| PUT 🔒         | `/UpdateProfile`                    | Update the customer profile                    |
| GET            | `/GetCustomerImage/{fileName}`      | Get a customer profile image                   |
| GET            | `/GetAllTrips`                      | List all trips                                 |
| GET            | `/GetNationalTrips`                 | List national trips                            |
| GET            | `/GetInternationalTrips`            | List international trips                       |
| GET            | `/GetAllTripTimes/{tripTimeId}`     | List the times of a trip                       |
| GET            | `/GetTripName/{TripName}`           | Get a trip ID by its name                      |
| POST           | `/GetMoneyAmount`                   | Calculate the total trip amount                |
| GET 🔒 (Admin) | `/GetTripDTOByName/{TripName}`      | Get trip details by name                       |
| POST 🔒        | `/BookFromClient`                   | Create a booking with its tickets and payments |
| GET 🔒         | `/GetAllBooksForCustomer`           | List the customer's bookings                   |
| GET 🔒         | `/GetTicketsForBooking/{bookingId}` | List the tickets of a booking                  |
| GET            | `/GetBookedSeats/{tripId}`          | List booked seats of a trip                    |
| GET            | `/GetCountries`                     | List countries                                 |
| GET            | `/GetCountrNameById/{countryId}`    | Get a country name by id                       |

Full request and response details are available in Swagger UI while the API is running.

---

## Documentation

The documentation package is organized by milestone:

| Milestone | Deliverable                                          | Folder                        |
| --------- | ---------------------------------------------------- | ----------------------------- |
| M1        | Documentation plan and gap analysis                  | `docs/M1-Documentation-Plan/` |
| M2        | Software Requirements Specification (SRS)            | `docs/M2-SRS/`                |
| M3        | Software Design Description (SDD) and UML            | `docs/M3-SDD/`                |
| M4        | Code and API documentation (OpenAPI)                 | `docs/M4-Code-API/`           |
| M5        | User manual, installation guide, FAQ, usability test | `docs/M5-Final-Package/`      |

Reference standards: IEEE 29148 (requirements) and IEEE 1016 (design).

---

## Doc Team

| Member            | Role                                        |
| ----------------- | ------------------------------------------- |
| Omar Khaled Hamed | Team leader                                 |
| Ayser Al-Mawajdeh | Requirements and architecture documentation |
| Ibrahim Hassan    | User guides and support documentation       |
