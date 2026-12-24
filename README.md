# BL_Room_Reservation — Full-Stack Ticketing & Space Booking Platform

A modern full-stack ticketing and room reservation web application built with **ASP.NET Core** and **Blazor Interactive Auto (SSR + WebAssembly)**, combining **SEO-friendly Static Server-Side Rendering** for the public catalog with a **client-side interactive SVG seat map** and real-time shopping cart.

Designed for cinemas, coworking spaces, conference halls, theaters, and sports venues.

---

## Key Features

### Customer & Booking Experience
- **SEO-Indexed Event Catalog (SSR):** Browse events and spaces (`/`, `/events`, `/events/{slug}`) rendered as pure HTML on the server with dynamic meta tags (`<PageTitle>`, `<HeadContent>`) and URL query-based filtering by category or keyword.
- **Interactive SVG Seat Selection:** Pick exact seats or coworking desks on a dynamically generated scalable `<svg>` room grid (`RowsCount` × `ColumnsCount`) with color-coded availability and seat categories (`Standard`, `VIP` with surcharge, and `Accessible PMR`).
- **Real-Time Cart & Persistent Navbar Badge:** Live seat selection synchronized across components via `CartStateService` with an instant cart badge and subtotal indicator in the top navigation bar.
- **10-Minute Exclusive Seat Lock & Anti-Double-Booking:** Proceeding to checkout locks selected seats in the database for 10 minutes with a live countdown timer, backed by a composite unique database index `(EventSessionId, SeatId)` and automatic release of expired carts.
- **Multi-Currency Pricing:** Supports multiple ISO currencies (`EUR`, `USD`, `GBP`, `CHF`, `CAD`) formatted dynamically per session via `CurrencyHelper`.
- **Self-Service Booking Management:** View pending and confirmed bookings (`/my-reservations`), finalize locked reservations, or cancel upcoming bookings to immediately release seats back onto the SVG map.

### Manager & Admin Operations
- **Sales & Occupancy Dashboard (`/manage/dashboard`):** Real-time KPIs (total revenue, tickets sold, confirmed orders, average occupancy rate), progress bars per upcoming session, and recent confirmed orders.
- **Events & Session Scheduling (`/manage/events`):** Create SEO-friendly catalog events (with automatic unique slug generation) and schedule room time slots with automatic conflict detection (including a 15-minute buffer between sessions).
- **Room & SVG Layout Builder (`/admin/rooms`):** Create new rooms (`CinemaHall`, `CoworkingSpace`, `ConferenceRoom`, `Theater`, `SportsHall`) with automatic generation of the full seat coordinate grid, and toggle room availability.
- **Role-Based Access Control & User Management (`/admin/users`):** Strict role separation across `Admin`, `Manager`, and `User` with cookie-based authentication, registration, profile management, and password reset.

---

## Tech Stack

- **Framework:** .NET / ASP.NET Core & Blazor Interactive Auto (`Static SSR` + `WebAssembly` + `Shared`)
- **Database & ORM:** Entity Framework Core with `IDbContextFactory` (SQL Server)
- **Authentication & Authorization:** Cookie Authentication & Role-Based Access Control (`Admin`, `Manager`, `User`)
- **Emails:** MailKit / SMTP (`Migadu`) for transactional notifications & account emails
- **Graphics & UI:** Bootstrap 5 & Custom Inline SVG Seat Maps / Icons

---

## Prerequisites

- [.NET SDK](https://microsoft.com) ( .NET 10)
- SQL Server (LocalDB, Express, or Full instance)
- An **SMTP provider** account (e.g., Migadu) for email notifications

---

## Configuration (`appsettings.json` / `appsettings.Development.json`)

Before running the application, configure your SQL Server connection string and SMTP email settings in `BL_Room_Reservation/appsettings.json` (or `BL_Room_Reservation/appsettings.Development.json` to keep secrets out of Git):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BL_Room_ReservationDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  },
  "EmailSettings": {
    "Host": "smtp.migadu.com",
    "Port": 587,
    "Username": "no-reply@xx",
    "Password": "xx",
    "From": "no-reply@xx"
  }
}
```

---

## Default Seeded Credentials & Roles

When running the application, Entity Framework Core and `DbInitializer` automatically seed the three system roles (`Admin`, `Manager`, `User`), a default administrator account, and sample rooms, SVG seat grids, events, sessions, and test bookings (in `Development` mode):

| Role | Email | Password | Access Level |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@admin.com` | `Test1234?` | Full system access: Rooms & SVG Layouts, Users, Events, Sessions, Sales Dashboard |
| **Manager** | *(Assigned by Admin or Register)* | — | Manage Events, Schedule Sessions, View Sales & Occupancy Dashboard |
| **User** | *(Created via `/register`)* | — | Browse Catalog, Select Seats on SVG Map, Manage Personal Bookings |

> **Security Note:** Be sure to change the default `admin@admin.com` password immediately before deploying to a production environment.

---

## Getting Started

1. **Clone the repository:**
   ```bash
   git clone <your-repository-url>
   cd BL_Room_Reservation
   ```

2. **Database Setup (Entity Framework Core Migrations):**
   - **Via .NET CLI:**
     ```bash
     dotnet ef migrations add InitialCreate --project BL_Room_Reservation
     dotnet ef database update --project BL_Room_Reservation
     ```
   - **Or via Visual Studio (Package Manager Console with Default Project set to `BL_Room_Reservation`):**
     ```powershell
     Add-Migration InitialCreate
     Update-Database
     ```

3. **Run the application:**
   ```bash
   dotnet run --project BL_Room_Reservation
   ```

4. **Open your browser** at the HTTPS URL displayed in the console (e.g., `https://localhost:7109`).

---

## Project Structure

- **`BL_Room_Reservation`** — ASP.NET Core host, REST API controllers, EF Core `AppDbContext` & entity configurations, `DbInitializer` seeder, server-side services, authentication endpoints, and SEO SSR pages (`/`, `/events`, `/events/{slug}`).
- **`BL_Room_Reservation.Client`** — Blazor WebAssembly interactive UI components and pages (`InteractiveSeatMap`, `/booking/{SessionId}`, `/my-reservations`, `/manage/dashboard`, `/manage/events`, `/admin/rooms`, `/admin/users`), HTTP client services, and `CartStateService`.
- **`BL_Room_Reservation.Shared`** — Shared DTOs, enums (`UserRole`, `RoomType`, `SeatCategory`, `ReservationStatus`), validation models, `ServiceResponse<T>`, `CurrencyHelper`, and service interfaces.
