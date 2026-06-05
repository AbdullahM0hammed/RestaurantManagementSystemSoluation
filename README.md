<div align="center">

# 🍽️ Restaurant Management System — API

A backend REST API for managing restaurant operations, built with **ASP.NET Core 8** using **Clean Architecture**.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp)
![EF Core](https://img.shields.io/badge/EF_Core-512BD4)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver)
![JWT](https://img.shields.io/badge/JWT-Auth-000000?logo=jsonwebtokens)
![Swagger](https://img.shields.io/badge/Swagger-Docs-85EA2D?logo=swagger)
![License](https://img.shields.io/badge/License-MIT-green)

</div>

---

## 🏗️ Architecture

Clean Architecture with 4 layers:

```
RestaurantManagementSystem.Domain          →  Entities, Interfaces
RestaurantManagementSystem.Application     →  Use Cases, DTOs, Services
RestaurantManagementSystem.Infrastructure  →  EF Core, Repositories, Identity
RestaurantManagement.Web                   →  Controllers, Middleware, Config
```

---

## ✨ Features

**Auth**
- JWT Bearer token authentication
- Role-based access control — `Admin` / `Staff` / `Customer`
- Secure registration & login via ASP.NET Core Identity

**Menu**
- Full CRUD for menu items (name, price, category, availability)
- Filter by category: Breakfast · Main Course · Beverages · Desserts

**Orders**
- Place and track orders with real-time status
- Status flow: `Pending` → `In Progress` → `Served` → `Completed`
- Order history per customer

**Admin**
- Manage users, menu, and all orders
- Role assignment and access control

---

## 🛠️ Tech Stack

`ASP.NET Core 8` · `Entity Framework Core` · `SQL Server` · `ASP.NET Core Identity` · `JWT` · `Swagger`

---

## 🗂️ API Endpoints (Overview)

| Module | Endpoints |
|---|---|
| Auth | `POST /api/auth/register` · `POST /api/auth/login` |
| Menu | `GET /api/menu` · `POST /api/menu` · `PUT /api/menu/{id}` · `DELETE /api/menu/{id}` |
| Orders | `POST /api/orders` · `GET /api/orders` · `PUT /api/orders/{id}/status` |

> Full docs available at `/swagger` after running the project.

---

## 🚀 Getting Started

```bash
git clone https://github.com/AbdullahM0hammed/RestaurantManagementSystemSoluation.git
cd RestaurantManagementSystemSoluation
```

Update the connection string in `appsettings.json`, then:

```bash
dotnet ef database update --project RestaurantManagementSystem.Infrastructure \
                          --startup-project RestaurantManagement.Web
dotnet run --project RestaurantManagement.Web
```

Visit: `https://localhost:5001/swagger`

---

## 🔮 Planned

- [ ] Payment integration
- [ ] Table reservation
- [ ] SignalR for real-time order updates
- [ ] Email notifications

---

<div align="center">
  <sub>Built by <a href="https://github.com/AbdullahM0hammed">Abdullah Mohammed</a></sub>
</div>
