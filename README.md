<div align="center">

# 🍽️ Restaurant Management System — API

A backend REST API for managing restaurant operations, built with **ASP.NET Core 8** following **Clean Architecture** principles.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp)
![EF Core](https://img.shields.io/badge/EF_Core-8.x-512BD4)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver)
![JWT](https://img.shields.io/badge/JWT-Auth-000000?logo=jsonwebtokens)
![Swagger](https://img.shields.io/badge/Swagger-Docs-85EA2D?logo=swagger)

</div>

---

## 📌 Scope

- ✅ Menu management — Categories & Menu Items
- ✅ User registration & login via JWT
- ✅ Authenticated users can view the menu and create orders
- ✅ Admin can manage menu and update order status
- ❌ No Frontend · No Payment · No Microservices

---

## 🏗️ Architecture

Clean Architecture — dependency direction always points **inward**:

```
RestaurantManagement.Web
 └── RestaurantManagementSystem.Application
 └── RestaurantManagementSystem.Infrastructure
      └── RestaurantManagementSystem.Application
           └── RestaurantManagementSystem.Domain
```

| Layer | Responsibility |
|---|---|
| **Domain** | Entities, Enums — no EF, no Identity, no external dependencies |
| **Application** | DTOs, Service & Repository interfaces, FluentValidation, AutoMapper |
| **Infrastructure** | EF Core, Repositories, UnitOfWork, Identity, JWT, Seeder |
| **Web/API** | Controllers, Middleware, Swagger, JWT setup, Program.cs |

> 🔒 **Golden Rule:** Domain knows nothing. Application knows only Domain. Infrastructure implements Application interfaces. Web wires everything together.

---

## 🗂️ Domain Model

```
Category  ──< MenuItem ──< OrderItem >── Order
```

| Entity | Key Fields |
|---|---|
| `Category` | Id, Name, Description |
| `MenuItem` | Name, Price, IsAvailable, CategoryId |
| `Order` | CustomerId, CustomerName, Status, TotalAmount |
| `OrderItem` | MenuItemId, Quantity, **UnitPrice**, **TotalPrice** |

**OrderStatus:** `Pending` → `Preparing` → `Ready` → `Delivered` / `Cancelled`

> `UnitPrice` is stored on `OrderItem` to preserve the price at order time, even if the menu item price changes later.

---

## 🔁 Request Flow

```
Controller → Service → UnitOfWork → Repository → AppDbContext → SQL Server
```

**Create Order:**
```
POST /api/orders [Authorize]
  → Read UserId + UserName from JWT claims
  → Validate request (FluentValidation)
  → Load MenuItems & check availability
  → Calculate UnitPrice / TotalPrice / TotalAmount
  → Save Order
```

**Validation Error:**
```
Bad DTO → FluentValidation → ApplicationValidationException → GlobalExceptionMiddleware → 400 + errors dict
```

---

## 🔐 Authentication & Roles

| Role | Permissions |
|---|---|
| **Public** | View menu, Register, Login |
| **User** | Create order, View own orders |
| **Admin** | Full CRUD on categories & menu items, Manage all orders |

**JWT Claims:** `sub`, `ClaimTypes.NameIdentifier`, `ClaimTypes.Name`, `ClaimTypes.Email`, `ClaimTypes.Role`, `exp`

---

## 📡 API Endpoints

**Public**
```
GET    /api/categories
GET    /api/categories/{id}
GET    /api/menu-items
GET    /api/menu-items/available
GET    /api/menu-items/search?pageNumber=1&pageSize=5&searchTerm=pizza&categoryId=1&isAvailable=true
POST   /api/auth/register
POST   /api/auth/login
```

**User** `[Authorize]`
```
POST   /api/orders
GET    /api/orders/my
```

**Admin** `[Authorize(Roles="Admin")]`
```
POST   /api/categories
PUT    /api/categories/{id}
DELETE /api/categories/{id}
POST   /api/menu-items
PUT    /api/menu-items/{id}
DELETE /api/menu-items/{id}
GET    /api/orders/{id}
GET    /api/orders/customer/{customerId}
PATCH  /api/orders/{id}/status
DELETE /api/orders/{id}
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server)

### Setup

```bash
git clone https://github.com/AbdullahM0hammed/RestaurantManagementSystemSoluation.git
cd RestaurantManagementSystemSoluation
```

Update `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=RestaurantDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "YOUR_SECRET_KEY",
    "Issuer": "RestaurantAPI",
    "Audience": "RestaurantClient",
    "ExpiresInDays": 7
  }
}
```

Apply migrations and run:
```bash
dotnet ef database update --project RestaurantManagementSystem.Infrastructure --startup-project RestaurantManagement.Web
dotnet run --project RestaurantManagement.Web
```

Visit: `https://localhost:5001/swagger`

### Seeded Admin Account
```
Email:    admin@restaurant.com
Password: Admin@12345
```

---

## 📦 NuGet Packages

| Layer | Packages |
|---|---|
| Application | `AutoMapper` · `FluentValidation` · `MediatR` *(experimental)* |
| Infrastructure | `EF Core SqlServer` · `EF Core Design` · `Identity EF Core` · `System.IdentityModel.Tokens.Jwt` |
| Web/API | `JwtBearer` · `Swashbuckle.AspNetCore` |

---

## 🔍 Pagination & Filtering

Applied on `MenuItems` via query parameters:

```http
GET /api/menu-items/search?pageNumber=1&pageSize=5&searchTerm=pizza&categoryId=1&isAvailable=true
```

Returns a `PagedResult<T>` with: `Items`, `PageNumber`, `PageSize`, `TotalCount`, `TotalPages`, `HasPreviousPage`, `HasNextPage`

---

<div align="center">
  <sub>Built by <a href="https://github.com/AbdullahM0hammed">Abdullah Mohammed</a></sub>
</div>
