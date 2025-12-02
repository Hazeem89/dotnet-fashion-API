# Freaky Fashion API

A RESTful Web API for managing an e-commerce fashion platform, built with ASP.NET Core and Entity Framework Core.

## Tech Stack

- **.NET 9.0** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core 9.0** - ORM for data access
- **SQL Server** - Relational database
- **C# 12** - Programming language with nullable reference types
- **OpenAPI/Swagger** - API documentation (Development environment)

## Features

- **Category Management**
  - Create, read, and delete product categories
  - Automatic URL slug generation for SEO-friendly URLs
  - Hierarchical product organization
  - Referential integrity protection

- **Product Management**
  - Full CRUD operations for products
  - Automatic unique slug generation with conflict resolution
  - Category association
  - Price validation and formatting

- **Data Validation**
  - Input validation using Data Annotations
  - Business logic validation
  - Meaningful error messages

- **Clean Architecture**
  - DTO pattern for API contracts
  - Entity models separate from API responses
  - Async/await throughout for better performance

## Prerequisites

Before running this project, ensure you have:

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/sql-server) (LocalDB, Express, or full version)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)
- [Entity Framework Core CLI tools](https://docs.microsoft.com/ef/core/cli/dotnet) (optional, for migrations)

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd FreakyFashion
```

### 2. Configure Database Connection

Update the connection string in `appsettings.json` if needed:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=FreakyFashionDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 3. Apply Database Migrations

Run the following command to create the database and apply migrations:

```bash
dotnet ef database update
```

This will create:
- `Categories` table
- `Products` table
- Necessary indexes and foreign key relationships

### 4. Run the Application

```bash
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:8000`

### 5. Test the API

Use [Insomnia](https://insomnia.rest/) or another API client to test the endpoints at `http://localhost:8000`.

## API Endpoints

### Categories

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/categories` | Get all categories with their products |
| GET | `/api/categories?slug={slug}` | Get categories filtered by URL slug |
| GET | `/api/categories/{id}` | Get a specific category by ID |
| POST | `/api/categories` | Create a new category |
| DELETE | `/api/categories/{id}` | Delete a category (only if no products exist) |

### Products

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/products` | Get all products |
| GET | `/api/products?slug={slug}` | Get products filtered by URL slug |
| GET | `/api/products/{id}` | Get a specific product by ID |
| POST | `/api/products` | Create a new product |
| DELETE | `/api/products/{id}` | Delete a product |

## Request/Response Examples

### Create a Category

**Request:**
```http
POST /api/categories
Content-Type: application/json

{
  "name": "Men's Clothing",
  "image": "https://example.com/mens-clothing.jpg"
}
```

**Response:** `201 Created`
```json
{
  "id": 1,
  "name": "Men's Clothing",
  "image": "https://example.com/mens-clothing.jpg",
  "urlSlug": "mens-clothing",
  "createdAt": "2025-12-02T10:30:00Z",
  "products": []
}
```

### Create a Product

**Request:**
```http
POST /api/products
Content-Type: application/json

{
  "name": "Black T-Shirt",
  "description": "Premium cotton black t-shirt",
  "price": 29.99,
  "image": "https://example.com/black-tshirt.jpg",
  "categories": [1]
}
```

**Response:** `201 Created`
```json
{
  "id": 1,
  "name": "Black T-Shirt",
  "description": "Premium cotton black t-shirt",
  "price": 29.99,
  "image": "https://example.com/black-tshirt.jpg",
  "urlSlug": "black-t-shirt",
  "createdAt": "2025-12-02T10:35:00Z",
  "categoryId": 1
}
```

### Get All Categories with Products

**Request:**
```http
GET /api/categories
```

**Response:** `200 OK`
```json
[
  {
    "id": 1,
    "name": "Men's Clothing",
    "image": "https://example.com/mens-clothing.jpg",
    "urlSlug": "mens-clothing",
    "createdAt": "2025-12-02T10:30:00Z",
    "products": [
      {
        "id": 1,
        "name": "Black T-Shirt",
        "description": "Premium cotton black t-shirt",
        "price": 29.99,
        "image": "https://example.com/black-tshirt.jpg",
        "urlSlug": "black-t-shirt",
        "createdAt": "2025-12-02T10:35:00Z",
        "categoryId": 1
      }
    ]
  }
]
```

## Database Schema

### Categories Table

| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | Primary Key, Auto-increment |
| Name | nvarchar(100) | Required |
| Image | nvarchar(500) | Optional |
| UrlSlug | nvarchar(100) | Required, Unique Index |
| CreatedAt | datetime2 | Default: GETUTCDATE() |

### Products Table

| Column | Type | Constraints |
|--------|------|-------------|
| Id | int | Primary Key, Auto-increment |
| Name | nvarchar(200) | Required |
| Description | nvarchar(1000) | Optional |
| Price | decimal(18,2) | Required |
| Image | nvarchar(500) | Optional |
| UrlSlug | nvarchar(200) | Required, Unique Index |
| CategoryId | int | Foreign Key (Categories.Id), Restrict Delete |
| CreatedAt | datetime2 | Default: GETUTCDATE() |

**Relationships:**
- One Category can have many Products
- Each Product must belong to exactly one Category
- Cascade delete is disabled (Restrict) to prevent accidental data loss

## Project Structure

```
FreakyFashion/
├── Controllers/           # API endpoint controllers
│   ├── CategoriesController.cs
│   └── ProductsController.cs
├── Data/                 # Database context
│   └── ApplicationDbContext.cs
├── Models/
│   ├── Entities/        # Database entity models
│   │   ├── Category.cs
│   │   └── Product.cs
│   └── DTOs/           # Data Transfer Objects
│       ├── CategoryDto.cs
│       ├── CreateCategoryDto.cs
│       ├── CreateProductDto.cs
│       └── ProductDto.cs
├── Helpers/             # Utility classes
│   └── SlugHelper.cs
├── Migrations/          # EF Core migrations
├── Program.cs          # Application entry point
├── appsettings.json    # Configuration
├── FreakyFashion.csproj
└── README.md           # Project documentation
```

## Key Implementation Details

### URL Slug Generation

The API automatically generates SEO-friendly URL slugs from product and category names:
- Converts to lowercase
- Removes special characters and accents
- Replaces spaces with hyphens
- Handles duplicates by appending numbers

**Examples:**
- "Men's Clothing" → `mens-clothing`
- "Black T-Shirt" → `black-t-shirt`
- "Summer Sale!!!" → `summer-sale`

### Data Validation

**Category Creation:**
- Name: Required, max 100 characters
- Image: Optional, max 500 characters

**Product Creation:**
- Name: Required, max 200 characters
- Description: Optional, max 1000 characters
- Price: Required, range 0.01 - 999,999.99
- Image: Optional, max 500 characters
- Categories: At least one category required

### Error Handling

The API returns appropriate HTTP status codes:
- `200 OK` - Successful GET request
- `201 Created` - Successful POST request
- `204 No Content` - Successful DELETE request
- `400 Bad Request` - Validation errors or business rule violations
- `404 Not Found` - Resource not found

## Development

### Running Migrations

Create a new migration:
```bash
dotnet ef migrations add MigrationName
```

Apply migrations:
```bash
dotnet ef database update
```

Rollback to a specific migration:
```bash
dotnet ef database update PreviousMigrationName
```

### Building the Project

```bash
dotnet build
```

### Running Tests

```bash
dotnet test
```
