# Quick Start Guide

## Prerequisites

- .NET 8 SDK installed
- Node.js 18+ and npm installed
- SQLite (included with .NET SDK)

## Step 1: Backend Setup

```bash
cd flow-suite/backend/Flow.Api
dotnet restore
dotnet run
```

The API will be available at:

- **HTTP**: http://localhost:5187
- **Swagger UI**: http://localhost:5187/swagger

The database (SQLite) will be created automatically on first run, and seed data will be populated.

## Step 2: Frontend Setup (in a new terminal)

```bash
cd flow-suite/frontend
npm install
npm start
```

The Angular app will be available at:

- **Frontend**: http://localhost:4200

## Testing the Setup

### 1. Check Backend (Swagger)

Open http://localhost:5187/swagger and try:

- `GET /api/products` - Should return 2 products (T-Shirt, Jeans)
- `GET /api/bundles` - Should return 2 bundles
- `GET /api/settings/stock` - Should return stock threshold settings

### 2. Check Frontend

Open http://localhost:4200 and navigate to:

- **Products** - See seeded products
- **Variants** - See all product variants with low stock indicators and filtering
- **Bundles** - See bundles with stock calculation

## Common Issues

### Backend

- **Port 5187 already in use**: Change port in `Properties/launchSettings.json`
- **Database locked**: Delete `flow.db` and restart
- **Migration errors**: Delete `flow.db` and restart (auto-migration runs on startup in dev)

### Frontend

- **Port 4200 already in use**: Angular CLI will prompt for alternative port
- **CORS errors**: Ensure backend CORS is configured for `http://localhost:4200`
- **API connection errors**: Verify backend is running and check `src/environments/environment.ts`

## Development Commands

### Backend

```bash
# Run with hot reload (watch mode)
dotnet watch run

# Create new migration
dotnet ef migrations add MigrationName

# Apply migrations manually
dotnet ef database update

# Build
dotnet build

# Run tests (if tests exist)
dotnet test
```

### Frontend

```bash
# Run development server
npm start

# Build for production
npm run build

# Run tests
npm test
```

## Production Deployment

### Backend

1. Update `appsettings.Production.json` with SQL Server connection string
2. Build: `dotnet publish -c Release`
3. Deploy to your hosting provider
4. Run migrations: `dotnet ef database update`

### Frontend

1. Update `src/environments/environment.prod.ts` with production API URL
2. Build: `npm run build`
3. Deploy `dist/flow-web` folder to your hosting provider
