# Prominno Product Management API

## Overview

A .NET 8 Web API for managing products and sellers. The API supports Admin and Seller authentication using JWT tokens, seller management with skill assignments, and product management with multi-brand support. Admins can create and list sellers, while sellers can create, list, delete their own products and generate product PDFs.

## Key Features

- Admin authentication (email + password)
- Seller authentication (email + password)
- JWT authentication with role-based authorization (`Admin` / `Seller`)
- Seller creation with multiple skills
- Seller listing with pagination
- Product creation with multiple brands
- Brand-specific price, detail, and image per product
- Product listing with pagination
- Seller product ownership validation
- Product deletion (owner only)
- Product PDF generation using QuestPDF
- Global exception handling middleware
- Swagger API documentation with JWT support
- Database seeding (default admin account and skills)

## Technology Stack

| Technology | Purpose |
|---|---|
| .NET 8 | Runtime framework |
| ASP.NET Core Web API | Web framework |
| Entity Framework Core 8.0 | ORM |
| SQL Server | Database |
| JWT (Microsoft.IdentityModel.Tokens) | Authentication |
| BCrypt.Net-Next 4.2.0 | Password hashing |
| QuestPDF 2026.7.3 | PDF generation |
| Swashbuckle.AspNetCore 6.6.2 | Swagger / OpenAPI documentation |

## Architecture

The project follows a **3-tier architecture**:

```
API Layer (ProminnoProductAPI.API)
    ↓
Business Layer (ProminnoProductAPI.Business)
    ↓
Data Layer (ProminnoProductAPI.Data)
    ↓
SQL Server
```

- **API Layer** — Controllers, middleware, and application startup. Handles HTTP requests, routing, and responses.
- **Business Layer** — Services, interfaces, and DTOs. Contains the business logic, validations, JWT token generation, and PDF generation.
- **Data Layer** — DbContext, entities, repositories, migrations, and database seeding. Handles all database operations using the Repository Pattern.

## Project Structure

```
ProminnoProductAPI
│
├── ProminnoProductAPI.sln
│
├── ProminnoProductAPI.API
│   ├── Controllers
│   │   ├── AuthController.cs
│   │   ├── ProductController.cs
│   │   └── SellerController.cs
│   ├── Middleware
│   │   └── GlobalExceptionMiddleware.cs
│   ├── Properties
│   │   └── launchSettings.json
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   └── Program.cs
│
├── ProminnoProductAPI.Business
│   ├── DTOs
│   │   ├── Auth
│   │   │   ├── LoginRequestDto.cs
│   │   │   └── LoginResponseDto.cs
│   │   ├── Product
│   │   │   ├── CreateProductRequestDto.cs
│   │   │   ├── PagedProductResponseDto.cs
│   │   │   ├── ProductBrandRequestDto.cs
│   │   │   ├── ProductBrandResponseDto.cs
│   │   │   └── ProductResponseDto.cs
│   │   └── Seller
│   │       ├── CreateSellerRequestDto.cs
│   │       ├── SellerListResponseDto.cs
│   │       └── SellerResponseDto.cs
│   ├── Interfaces
│   │   ├── IAuthService.cs
│   │   ├── IProductService.cs
│   │   └── ISellerService.cs
│   └── Services
│       ├── AuthService.cs
│       ├── ProductService.cs
│       └── SellerService.cs
│
└── ProminnoProductAPI.Data
    ├── Context
    │   └── ApplicationDbContext.cs
    ├── Entities
    │   ├── Admin.cs
    │   ├── Brand.cs
    │   ├── Product.cs
    │   ├── ProductBrand.cs
    │   ├── Seller.cs
    │   ├── SellerSkill.cs
    │   └── Skill.cs
    ├── Migrations
    │   └── 20260814043334_InitialCreate.cs
    ├── Repositories
    │   ├── Implementations
    │   │   ├── AuthRepository.cs
    │   │   ├── ProductRepository.cs
    │   │   └── SellerRepository.cs
    │   └── Interfaces
    │       ├── IAuthRepository.cs
    │       ├── IProductRepository.cs
    │       └── ISellerRepository.cs
    └── Seed
        └── DbSeeder.cs
```

## Authentication & Authorization

The API uses **JWT Bearer tokens** for authentication:

- **Admin Login** — An admin logs in via `POST /api/Auth/admin-login` with email and password. On success, a JWT token is returned with the `Admin` role.
- **Seller Login** — A seller logs in via `POST /api/Auth/seller-login` with email and password. On success, a JWT token is returned with the `Seller` role.

Passwords are hashed using **BCrypt** and verified during login.

The JWT token contains claims for user ID (`sub`, `NameIdentifier`), email, and role. It is signed using HMAC-SHA256.

**Admin-only endpoints** — Seller creation and seller listing require the `Admin` role.

**Seller-only endpoints** — Product creation, listing, deletion, and PDF generation require the `Seller` role. The seller ID is extracted from the JWT token's `NameIdentifier` claim.

> **Note:** Do not commit real JWT keys or passwords to source control. Use environment variables or user secrets for sensitive configuration.

## Main API Endpoints

| Method | Endpoint | Description | Authorization |
|---|---|---|---|
| POST | `/api/Auth/admin-login` | Admin login | None |
| POST | `/api/Auth/seller-login` | Seller login | None |
| POST | `/api/Seller` | Create a new seller | Admin |
| GET | `/api/Seller?pageNumber=1&pageSize=10` | List sellers (paginated) | Admin |
| POST | `/api/Product` | Create a new product | Seller |
| GET | `/api/Product?pageNumber=1&pageSize=10` | List seller's products (paginated) | Seller |
| DELETE | `/api/Product/{productId}` | Delete a product | Seller (owner only) |
| GET | `/api/Product/{productId}/pdf` | Download product PDF | Seller (owner only) |

## Product Management

- A **seller** creates a product by providing a product name, description, and a list of brands.
- Each product can have **multiple brands** (via the `ProductBrand` join table).
- Each brand entry has its own **price**, **detail**, and **image** (URL string).
- If a brand name doesn't exist in the database, it is created automatically.
- The **total price** is calculated as the sum of all brand prices for that product.
- **Ownership validation** — When deleting a product or generating a PDF, the API checks that the product belongs to the authenticated seller. If not, a `401 Unauthorized` response is returned.

## Pagination

Both seller listing and product listing support pagination with query parameters:

- `pageNumber` — The page to retrieve (default: `1`, must be greater than 0).
- `pageSize` — Number of items per page (default: `10`, max: `100`).

The response includes `pageNumber`, `pageSize`, `totalCount`, and `totalPages`.

## PDF Generation

Product PDFs are generated using **QuestPDF** (Community License). The PDF contains:

- **Header:** "Product Details"
- **Product name** and **description**
- **Brand details** — Each brand is displayed in a bordered section with brand name, detail, image URL, and price (formatted in ₹).
- **Total price** — Sum of all brand prices, displayed at the bottom right.
- **Footer:** "Prominno Product API"

The PDF is returned as a downloadable file (`application/pdf`) named `product-{productId}.pdf`.

## Error Handling

The `GlobalExceptionMiddleware` catches all unhandled exceptions and returns a JSON response:

```json
{
  "success": false,
  "statusCode": 400,
  "message": "Error description here"
}
```

Exception-to-status-code mapping:

| Exception | HTTP Status Code |
|---|---|
| `UnauthorizedAccessException` | 401 Unauthorized |
| `ArgumentException` | 400 Bad Request |
| `KeyNotFoundException` | 404 Not Found |
| `InvalidOperationException` | 409 Conflict |
| All other exceptions | 500 Internal Server Error |

## Database

### Entities and Relationships

- **Admin** — `Id`, `Email`, `PasswordHash`
- **Seller** — `Id`, `Name`, `Email`, `MobileNo`, `Country`, `State`, `PasswordHash`
- **Skill** — `Id`, `Name`
- **SellerSkill** — Join table (composite key: `SellerId` + `SkillId`). Many-to-many between `Seller` and `Skill`.
- **Product** — `Id`, `SellerId`, `Name`, `Description`. Belongs to one `Seller`.
- **Brand** — `Id`, `Name`
- **ProductBrand** — Join table (composite key: `ProductId` + `BrandId`). Many-to-many between `Product` and `Brand`. Also stores `Detail`, `Image`, and `Price`.

### Unique Constraints

- `Admin.Email` — unique
- `Seller.Email` — unique
- `Skill.Name` — unique
- `Brand.Name` — unique

### Database Seeding

On startup, the application seeds:
- A default admin account (`admin@prominno.com`)
- Five skills: `.NET`, `React`, `SQL`, `Azure`, `Angular`

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server (or SQL Server Express)
- Visual Studio 2022 (recommended)

### Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/rutuja5916/ProminnoProductAPI.git
   ```

2. **Open the solution** in Visual Studio
   ```
   ProminnoProductAPI.sln
   ```

3. **Configure the connection string** in `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=ProminnoProductDB;Trusted_Connection=True;TrustServerCertificate=True;"
   }
   ```

4. **Configure JWT settings** in `appsettings.json`:
   ```json
   "Jwt": {
     "Key": "YourSecretKeyHere_MinimumLength",
     "Issuer": "ProminnoProductAPI",
     "Audience": "ProminnoProductAPIUsers",
     "ExpiryInMinutes": 60
   }
   ```

5. **Run EF Core migrations**
   ```bash
   dotnet ef database update --project ProminnoProductAPI.Data --startup-project ProminnoProductAPI.API
   ```

6. **Run the API**
   ```bash
   dotnet run --project ProminnoProductAPI.API
   ```

7. **Open Swagger** — Navigate to `https://localhost:7155/swagger` or `http://localhost:5147/swagger`

## Sample API Usage

### Admin Login

```http
POST /api/Auth/admin-login
Content-Type: application/json

{
  "email": "admin@prominno.com",
  "password": "Admin@123"
}
```

### Create a Seller (Admin token required)

```http
POST /api/Seller
Authorization: Bearer {admin-token}
Content-Type: application/json

{
  "name": "John Doe",
  "email": "john@example.com",
  "mobileNo": "9876543210",
  "country": "India",
  "state": "Maharashtra",
  "skillIds": [1, 3],
  "password": "Seller@123"
}
```

### Create a Product (Seller token required)

```http
POST /api/Product
Authorization: Bearer {seller-token}
Content-Type: application/json

{
  "productName": "Wireless Mouse",
  "productDescription": "Ergonomic wireless mouse",
  "brands": [
    {
      "brandName": "Logitech",
      "detail": "Logitech MX Master 3",
      "image": "https://example.com/logitech.jpg",
      "price": 2499.00
    },
    {
      "brandName": "HP",
      "detail": "HP 200 Wireless",
      "image": "https://example.com/hp.jpg",
      "price": 899.00
    }
  ]
}
```

## Swagger

Swagger UI is available in **Development** mode at:

- `https://localhost:7155/swagger`
- `http://localhost:5147/swagger`

To authenticate in Swagger, click the **Authorize** button and enter your JWT token in the format: `Bearer {token}`.

## Database Migrations

The project uses EF Core Code-First migrations. The migrations are located in `ProminnoProductAPI.Data/Migrations/`.

**Add a new migration:**
```bash
dotnet ef migrations add MigrationName --project ProminnoProductAPI.Data --startup-project ProminnoProductAPI.API
```

**Apply migrations:**
```bash
dotnet ef database update --project ProminnoProductAPI.Data --startup-project ProminnoProductAPI.API
```

## Notes

- The default admin credentials are seeded on first run. Change the password after initial setup.
- QuestPDF is configured to use the **Community License** in `Program.cs`.
- The `pageSize` parameter is capped at 100 to prevent large queries.
- Product deletion cascades to related `ProductBrand` records.
- Seller deletion cascades to related `SellerSkill` and `Product` records.

## Author

Rutuja Bodke
