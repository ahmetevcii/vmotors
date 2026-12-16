# VMotors: Car Gallery Management System

A web application for managing a car gallery: stock, customers and sales, with a public showroom where visitors can browse cars and send requests (test drive, purchase, price offer).
Built as a project for the **CIF205 Web Design and Programming** course.

> **Türkçe özet:** VMotors, oto galeri stoklarını, müşterileri ve satışları yönetmek için yazılmış bir ASP.NET Core MVC uygulamasıdır. Herkese açık bir vitrin, rol tabanlı bir yönetim paneli (Admin / Kullanıcı) ve talep/bildirim akışı içerir. CIF205 dersi için hazırlanmıştır.

## Features

- **Public site:** home page, car gallery with search and filters, car detail pages. No login needed.
- **Accounts and roles:** cookie-based sign-in with two roles, `Admin` and `Kullanici` (user). Registration from the site.
- **Admin panel:** CRUD for cars, customers, sales and users; sales report; request management (approve / reject); notifications.
- **User panel:** users create requests (test drive, purchase, price offer) and edit or cancel their own pending requests.
- **Notifications:** when a user acts, the admin gets a toast notification (the page polls `/Bildirimler/Yeni` every 10 seconds with `fetch`).
- **Business rules:** profit = sale price minus purchase price (calculated, not stored); a sale marks the car as sold and deleting it puts the car back in stock; cars or customers with sales cannot be deleted; duplicate plates or phone numbers are rejected; at least one admin must always exist.

## Screenshots

Home page (hero, featured cars, brands) and a car detail page, as served by the running app (guest view).

![Home page](docs/screenshots/ana-sayfa.png)

![Car detail page](docs/screenshots/arac-detay.png)

## Tech stack

| Layer | Technology |
| --- | --- |
| App | ASP.NET Core MVC (.NET 8), C# |
| Views | Razor, HTML5, Bootstrap 5.3 (dark theme), Bootstrap Icons |
| Data | SQLite with Entity Framework Core 8 (single file, no server needed) |
| Auth | Cookie authentication, role-based authorization, hashed passwords (`PasswordHasher`) |
| Security | Anti-forgery validation on all POST requests (global filter) |

## Run it

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download) (the project also rolls forward to a newer installed major version).

```bash
git clone https://github.com/ahmetevcii/vmotors.git
cd vmotors
dotnet run
```

Or open the folder in **Visual Studio 2022+** and press **Run** (the `VMotors` profile starts the site on port 5080).

Open <http://localhost:5080>. On first run the SQLite database (`vmotors.db`) is created and filled with sample data (28 cars). To reset it, stop the app, delete `vmotors.db` and run again.

### Demo accounts (sample data only)

| Role | Email | Password |
| --- | --- | --- |
| Admin | admin@vmotors.com | Admin123! |
| User | ahmet@vmotors.com | Kullanici123! |

These are fake accounts created by the sample data for demonstration. Do not reuse these passwords anywhere.

## Project structure

```
Program.cs          app setup: services, authentication, routing, database initialization
Models/             entities and view models
Data/               EF Core context and sample data
Controllers/        public gallery, account, admin CRUD, requests, notifications
Views/              Razor views (public layout and admin/user panel layout)
Helpers/            search, formatting, notifications, password hashing
wwwroot/            CSS, JavaScript, fonts, images and local Bootstrap copies
```

## Known limitations

- The database schema is created with `EnsureCreated` and one manual `CREATE TABLE IF NOT EXISTS`; there are no EF Core migrations.
- Demo credentials and sample data are built in; it is not production-ready.
- Notifications use polling, not real-time push.
- No automated tests are included.

## Image credits

The car photos in `wwwroot/img/araclar/` come from Wikimedia Commons under free licences (mostly CC BY-SA). See [`KAYNAK.txt`](wwwroot/img/araclar/KAYNAK.txt) for the file names to look up the photographer and licence of each image.

## Author

Ahmet Evci. [Blog](https://ahmetevcii.github.io) | [LinkedIn](https://www.linkedin.com/in/ahmet-evci-473137248/)
