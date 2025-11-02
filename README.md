# Flow Suite - Product Variant & Bundle Management System

A full-stack monorepo for managing products with variants and bundles, built with .NET 8 Web API and Angular 18.

## 🏗️ Architecture

### Backend

- **Framework**: .NET 8 Web API
- **ORM**: Entity Framework Core
- **Database**: SQLite (dev) / SQL Server (prod)
- **Validation**: FluentValidation
- **Mapping**: AutoMapper
- **Documentation**: Swagger
- **Logging**: Serilog

### Frontend

- **Framework**: Angular 18
- **UI Library**: Angular Material
- **State Management**: RxJS
- **Forms**: Reactive Forms
- **Architecture**: Standalone Components

## 📁 Project Structure

```
flow-suite/
├── backend/
│   └── Flow.Api/
│       ├── Domain/          # Entities, Enums
│       ├── Infrastructure/ # DbContext, Migrations, Seed
│       ├── Application/      # DTOs, Services, Validators, Mappings
│       └── Api/             # Controllers
└── frontend/
    └── flow-web/
        ├── src/
        │   ├── app/
        │   │   ├── pages/    # Products, Variants, Bundles
        │   │   ├── components/
        │   │   ├── services/
        │   │   └── models/
        │   └── environments/
        └── angular.json
```

## 🚀 Quick Start

### Prerequisites

- .NET 8 SDK
- Node.js 18+ and npm
- SQLite (for development)

### Backend Setup

```bash
cd flow-suite/backend/Flow.Api
dotnet restore
dotnet run
```

The API will start at `http://localhost:5187`. Swagger UI is available at `http://localhost:5187/swagger`.

Database migrations and seed data are applied automatically on startup (development only).

### Frontend Setup

```bash
cd flow-suite/frontend
npm install
npm start
```

The application will start at `http://localhost:4200`.

## 📚 API Endpoints

### Products

- `GET /api/products` - List products (with pagination and search)
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Soft delete product
- `POST /api/products/{id}/variants:bulk` - Bulk create variants

### Variants

- `GET /api/variants` - List variants (with pagination and search)
- `GET /api/variants/{id}` - Get variant by ID
- `PUT /api/variants/{id}` - Update variant
- `PATCH /api/variants/{id}/stock` - Adjust stock

### Bundles

- `GET /api/bundles` - List bundles (with pagination and search)
- `GET /api/bundles/{id}` - Get bundle by ID
- `POST /api/bundles` - Create bundle
- `PUT /api/bundles/{id}` - Update bundle
- `DELETE /api/bundles/{id}` - Soft delete bundle
- `GET /api/bundles/{id}/stock` - Get bundle stock
- `POST /api/bundles/{id}/reserve` - Reserve bundle (transactional)

### Settings

- `GET /api/settings/stock` - Get stock threshold settings

## 📋 Example API Requests

See [API_EXAMPLES.md](./API_EXAMPLES.md) for detailed curl examples.

## 🌱 Seed Data

The database is automatically seeded with sample data on first run. See [SEED.md](./SEED.md) for details.

## 🧪 Testing

### Backend Tests

```bash
cd flow-suite/backend/Flow.Api
dotnet test
```

### Frontend Tests

```bash
cd flow-suite/frontend
npm test
```

## 🔧 Configuration

### Backend

- Connection strings are in `appsettings.json` and `appsettings.Development.json`
- For production, update `appsettings.Production.json` with your SQL Server connection string

### Frontend

- API URL is configured in `src/environments/environment.ts`
- Default API URL: `http://localhost:5187/api`

## 📖 Documentation

- [SEED.md](./SEED.md) - Seed data details
- [API_EXAMPLES.md](./API_EXAMPLES.md) - API request examples
- [VIDEO_SCRIPT.md](./VIDEO_SCRIPT.md) - Demo video script

## 🎯 Features

- ✅ Product master management with variant options
- ✅ Bulk variant creation
- ✅ Bundle management (MASTER and VARIANT items)
- ✅ Bundle stock computation
- ✅ Transactional bundle reservation
- ✅ Stock movement tracking
- ✅ Low stock detection and indicators
- ✅ Low stock filtering in variants list
- ✅ Settings API for stock threshold configuration
- ✅ Pagination, sorting, and filtering
- ✅ Full CRUD operations
- ✅ Swagger API documentation

## 📝 Notes

- Database migrations run automatically in development
- CORS is enabled for `http://localhost:4200`
- All deletes are soft deletes (Active = false)
- Bundle stock = MIN(floor(stock_i / qty_i)) for all items
- For MASTER items, stock is sum of all active variants
- Low stock threshold is set to 3 units (configurable via `StockConstants.LowStockThreshold`)
- Variants with stock below threshold are automatically marked as low stock and highlighted in the UI
