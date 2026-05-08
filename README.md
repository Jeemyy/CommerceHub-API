# Ecommerce API (.NET 8)

A production-ready, scalable e-commerce REST API built with **ASP.NET Core 8**, **Entity Framework Core**, **ASP.NET Identity** + **JWT Bearer** authentication, **AutoMapper**, and a clean **Service + Repository** architecture.

> Default DB provider: **SQLite** (zero-config). Switch to **MySQL** by setting `DatabaseProvider` to `MySql` in `appsettings.json`.

---

## Features

- Authentication & Authorization (JWT, Email Verification, Password Reset, RBAC: Admin / Vendor / Customer)
- User profile + multi-address book
- Product CRUD (Admin/Vendor) with categories, sub-categories, images, variants
- Stock management, search, filter, sort, pagination
- Cart system (add, update, remove, clear)
- Wishlist
- Orders with status flow (Pending → Processing → Shipped → Delivered / Cancelled)
- Mock payment gateway (Stripe-ready)
- Shipping methods + cost calculation
- Coupons (percentage / fixed, expiration, usage limits, per-user limit)
- Admin dashboard (users, products, orders, revenue stats)
- Standard JSON response envelope: `{ success, message, data }`
- Global exception middleware
- API rate limiting (100 req / min / user-or-IP)
- Swagger UI with JWT auth integration

---

## Tech Stack

| Layer | Tech |
|-------|------|
| Framework | ASP.NET Core 8 (Web API) |
| ORM | Entity Framework Core 8 |
| Auth | ASP.NET Identity + JWT Bearer |
| Mapping | AutoMapper |
| Validation | DataAnnotations + ModelState (FluentValidation pre-installed) |
| Docs | Swashbuckle / Swagger |
| DB | SQLite (default) / MySQL (Pomelo) |
| Payments | Stripe.net (mock service included) |

---

## Project Structure

```
Ecommerce.Api/
├── Controllers/          # API endpoints (thin)
├── Services/
│   ├── Interfaces/       # Service contracts
│   └── Implementations/  # Business logic
├── Repositories/
│   ├── Interfaces/
│   └── Implementations/  # Generic + Product repository
├── Models/               # EF entities + Enums
├── DTOs/                 # Request/Response DTOs
├── Data/                 # AppDbContext + DbSeeder
├── Mappings/             # AutoMapper profile
├── Middleware/           # ExceptionMiddleware
├── Migrations/           # EF migrations (generated on first run)
├── Program.cs            # Composition root
└── appsettings.json
```

**Request flow:** `Controller → Service → Repository / DbContext → DTO (AutoMapper) → ApiResponse<T>`

---

## Getting Started

### Prerequisites
- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)

### Run
```bash
cd Ecommerce.Api
dotnet restore
dotnet ef database update    # optional — seeder also calls MigrateAsync()
dotnet run
```

Open Swagger at: **http://localhost:5000/swagger**

### Switching DB Provider
Edit `appsettings.json`:
```json
"DatabaseProvider": "MySql",
"ConnectionStrings": { "Default": "server=localhost;database=ecommerce;user=root;password=secret" }
```
Then `dotnet ef migrations add Init && dotnet ef database update`.

---

## Seeded Test Accounts

| Role     | Email                  | Password       |
|----------|------------------------|----------------|
| Admin    | admin@example.com      | Password123!   |
| Vendor   | vendor@example.com     | Password123!   |
| Customer | customer@example.com   | Password123!   |

Sample data: 4 categories (Electronics, Clothing + sub-categories), 2 products, 2 shipping methods, coupon `WELCOME10`.

---

## Database Tables (Migrations)

EF Core generates migrations automatically. The schema includes:

| # | Table                     | Description |
|---|---------------------------|-------------|
| 1 | AspNetUsers               | Identity users (extended with FullName, IsActive) |
| 2 | AspNetRoles               | Identity roles (Admin, Vendor, Customer) |
| 3 | AspNetUserRoles           | User ↔ Role join |
| 4 | AspNetUserClaims          | Identity claims |
| 5 | AspNetUserLogins          | External logins |
| 6 | AspNetUserTokens          | Identity tokens |
| 7 | AspNetRoleClaims          | Role claims |
| 8 | Addresses                 | Multiple shipping addresses per user |
| 9 | Categories                | Self-referencing tree (parent/children) |
| 10| Products                  | Catalog items, vendor-owned |
| 11| ProductImages             | Multiple images per product |
| 12| ProductVariants           | Size/color/SKU variants |
| 13| Carts                     | One per user |
| 14| CartItems                 | Items in a cart |
| 15| Orders                    | Order header + status |
| 16| OrderItems                | Line items |
| 17| Payments                  | Payment record per order |
| 18| ShippingMethods           | Flat-rate shipping options |
| 19| Coupons                   | Discount codes |
| 20| WishlistItems             | User ↔ product wishlist |

---

## API Endpoints

> **Auth markers:** 🟢 Public · 🔵 Authenticated · 🟣 Vendor · 🔴 Admin

### Authentication — `/api/auth`
| Method | Endpoint                  | Auth | Description |
|--------|---------------------------|------|-------------|
| POST   | `/api/auth/register`      | 🟢 | Register new user |
| POST   | `/api/auth/login`         | 🟢 | Login → JWT |
| POST   | `/api/auth/logout`        | 🔵 | Logout (client discards token) |
| POST   | `/api/auth/forgot-password` | 🟢 | Request reset token |
| POST   | `/api/auth/reset-password`  | 🟢 | Reset using token |
| POST   | `/api/auth/send-verification?email=` | 🟢 | Send email confirmation |
| POST   | `/api/auth/verify-email`  | 🟢 | Confirm email |

### Profile & Addresses — `/api/profile`
| Method | Endpoint                          | Auth |
|--------|-----------------------------------|------|
| GET    | `/api/profile`                    | 🔵 |
| PUT    | `/api/profile`                    | 🔵 |
| GET    | `/api/profile/addresses`          | 🔵 |
| POST   | `/api/profile/addresses`          | 🔵 |
| PUT    | `/api/profile/addresses/{id}`     | 🔵 |
| DELETE | `/api/profile/addresses/{id}`     | 🔵 |

### Categories — `/api/categories`
| Method | Endpoint                 | Auth |
|--------|--------------------------|------|
| GET    | `/api/categories`        | 🟢 |
| POST   | `/api/categories`        | 🔴 |
| DELETE | `/api/categories/{id}`   | 🔴 |

### Products — `/api/products`
| Method | Endpoint                 | Auth |
|--------|--------------------------|------|
| GET    | `/api/products?search=&categoryId=&minPrice=&maxPrice=&minRating=&sort=newest|price_asc|price_desc&page=1&pageSize=20` | 🟢 |
| GET    | `/api/products/{id}`     | 🟢 |
| POST   | `/api/products`          | 🔴/🟣 |
| PUT    | `/api/products/{id}`     | 🔴/🟣 |
| DELETE | `/api/products/{id}`     | 🔴 |

### Cart — `/api/cart`
| Method | Endpoint                 | Auth |
|--------|--------------------------|------|
| GET    | `/api/cart`              | 🔵 |
| POST   | `/api/cart/items`        | 🔵 |
| PUT    | `/api/cart/items/{id}`   | 🔵 |
| DELETE | `/api/cart/items/{id}`   | 🔵 |
| DELETE | `/api/cart`              | 🔵 |

### Wishlist — `/api/wishlist`
| Method | Endpoint                       | Auth |
|--------|--------------------------------|------|
| GET    | `/api/wishlist`                | 🔵 |
| POST   | `/api/wishlist/{productId}`    | 🔵 |
| DELETE | `/api/wishlist/{productId}`    | 🔵 |

### Orders — `/api/orders`
| Method | Endpoint                          | Auth |
|--------|-----------------------------------|------|
| POST   | `/api/orders`                     | 🔵 |
| GET    | `/api/orders?page=&pageSize=`     | 🔵 |
| GET    | `/api/orders/{id}`                | 🔵 |
| GET    | `/api/orders/{id}/invoice`        | 🔵 |

### Shipping — `/api/shipping-methods`
| Method | Endpoint                | Auth |
|--------|-------------------------|------|
| GET    | `/api/shipping-methods` | 🟢 |

### Coupons — `/api/coupons` (Admin)
| Method | Endpoint            | Auth |
|--------|---------------------|------|
| GET    | `/api/coupons`      | 🔴 |
| POST   | `/api/coupons`      | 🔴 |
| DELETE | `/api/coupons/{id}` | 🔴 |

### Admin — `/api/admin`
| Method | Endpoint                                | Auth |
|--------|-----------------------------------------|------|
| GET    | `/api/admin/dashboard`                  | 🔴 |
| GET    | `/api/admin/orders?page=&pageSize=`     | 🔴 |
| PUT    | `/api/admin/orders/{id}/status`         | 🔴 |
| GET    | `/api/admin/users?page=&pageSize=`      | 🔴 |

---

## Standard Response Envelope

```json
{
  "success": true,
  "message": "OK",
  "data": { /* payload */ }
}
```

### Example: Login
```http
POST /api/auth/login
{ "email": "admin@example.com", "password": "Password123!" }
```
```json
{
  "success": true,
  "message": "Login OK",
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresAt": "2026-05-09T12:34:56Z",
    "email": "admin@example.com",
    "fullName": "Admin User",
    "roles": ["Admin"]
  }
}
```

### Example: Create Order
```http
POST /api/orders        Authorization: Bearer <token>
{ "shippingAddressId": 1, "shippingMethodId": 1, "couponCode": "WELCOME10", "paymentProvider": "mock" }
```
```json
{
  "success": true,
  "message": "Order created",
  "data": {
    "id": 1, "orderNumber": "ORD-638...",
    "status": "Processing", "subtotal": 919.98, "shippingCost": 5.00,
    "discount": 92.00, "total": 832.98,
    "items": [
      { "productId": 1, "productName": "SuperPhone X", "quantity": 1, "unitPrice": 899.99, "subtotal": 899.99 }
    ],
    "paymentStatus": "Paid"
  }
}
```

---

## Security
- JWT signed with `HmacSha256` — replace `Jwt:Key` in production.
- Passwords hashed by ASP.NET Identity (PBKDF2).
- Role-based authorization via `[Authorize(Roles = "...")]`.
- Global rate limiting (fixed window, 100/min) per user/IP.
- Centralized exception → standardized error response.
- Input validation via DataAnnotations + ModelState; ready for FluentValidation.

## Performance
- EF eager loading (`Include`) on detail endpoints.
- Pagination on every list endpoint.
- AsNoTracking on read-only queries (where applicable).
- Indexed unique columns: product slug, category slug, coupon code, order number.

## License
MIT
