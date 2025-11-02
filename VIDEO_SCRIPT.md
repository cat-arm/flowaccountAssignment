# Video Demo Script - 2 Minutes

## Introduction (0:00 - 0:15)

"Hello! Welcome to Flow Suite, a production-ready full-stack application for managing products with variants and bundles. I'll give you a quick tour of the architecture and demonstrate the key features.

This is a monorepo with a .NET 8 Web API backend and an Angular 18 frontend. The backend uses Entity Framework Core with SQLite for development, and the frontend uses Angular Material for a modern UI."

## Architecture Overview (0:15 - 0:45)

"The backend follows clean architecture principles with Domain, Infrastructure, Application, and API layers.

Our domain model includes:

- Product masters with variant options like Color and Size
- Product variants with SKU, price, and stock
- Bundles that can contain both product masters and variants
- Stock movements for tracking inventory changes

The database schema includes proper relationships, indexes, and constraints. For bundle stock calculation, we use the formula: MIN of floor(stock_i / qty_i) for all items. When a bundle contains a MASTER item, we sum all active variants' stocks for that master."

## Demo Flow (0:45 - 1:45)

"Let's see it in action. First, I'll open the Products page. [Navigate to Products]

Here we have two seed products: T-Shirt and Jeans. The T-Shirt has variants for different colors and sizes.

Now, let's create a new product. [Click Create Product]
I'll add a product called 'Sneakers' with color and size options. [Fill form and save]

Next, I'll bulk-create variants. [Open Generate Variants dialog]
I can create multiple variants at once with different SKUs, prices, and stock quantities. [Add variants and submit]

Now let's check the Variants page. [Navigate to Variants]
I can see all variants, edit prices and stock inline, or adjust stock with a reason. [Demonstrate inline edit]

Notice the low stock indicators - variants with stock below 3 units are highlighted in yellow with a warning icon. I can also filter to show only low stock items using the checkbox. [Demonstrate low stock filter]

Moving to Bundles. [Navigate to Bundles]
Here's our 'Back-to-School Set' bundle. Let me check its stock. [Click Check Stock button]
The system calculates available stock based on all bundle items.

Now let's reserve a bundle. [Click Reserve button]
I'll reserve 2 units. This triggers a transaction that:

- Locks the affected variants
- Validates sufficient stock
- Decrements quantities atomically
- Records stock movements

[Submit reservation and show success] Great! The reservation succeeded, and stock movements were logged."

## Closing (1:45 - 2:00)

"The application includes full CRUD operations, pagination, sorting, filtering, and comprehensive validation. All endpoints are documented in Swagger, and the codebase follows best practices with clean architecture, dependency injection, and proper error handling.

Thank you for watching! The code is ready for production deployment."

## Key Points to Highlight

1. **Clean Architecture**: Domain, Infrastructure, Application, API layers
2. **Database Schema**: Proper relationships and indexes
3. **Bundle Stock Algorithm**: MIN(floor(stock_i / qty_i))
4. **Transactional Reserve**: Atomic operations with rollback
5. **Low Stock Management**: Automatic detection, visual indicators, and filtering
6. **Settings API**: Configurable stock thresholds
7. **Full CRUD**: Products, Variants, Bundles
8. **UI/UX**: Material Design, responsive, user-friendly
