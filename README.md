# Inventory Tracker API

A robust ASP.NET Core 8 Web API for tracking product inventory across various warehouses, featuring JWT authentication, bulk uploads, and real-time stock management.

## Tech Stack
- **Framework**: ASP.NET Core 8
- **Database**: MySQL (via Pomelo Entity Framework Core)
- **Excel Processing**: EPPlus 8
- **Authentication**: JWT Bearer
- **Documentation**: Swagger/OpenAPI

## Features
- **User Authentication**: Role-based access control (Admin, WarehouseManager, Vendor).
- **Inventory Management**: Track stock levels, low-stock alerts, and category/vendor summaries.
- **Stock Movements**: Handle Stock-In, Stock-Out, and internal Transfers between warehouses.
- **Bulk Upload**: Upload product stock movements via Excel files using EPPlus.
- **Swagger Integration**: Interactive API documentation with built-in JWT authorization support.

## API Endpoints

### Auth
- `POST /api/Auth/register`: Register a new user.
- `POST /api/Auth/login`: Authenticate and receive a JWT token.

### Bulk Upload
- `POST /api/BulkUpload/upload`: Bulk process stock movements from an Excel file. (Requires `WarehouseManager` role)

### Inventory
- `GET /api/Inventory`: Get all inventory items with search and pagination support.
- `GET /api/Inventory/group-by-category`: Get inventory summary grouped by product category.
- `GET /api/Inventory/group-by-vendor`: Get inventory summary grouped by vendor.
- `GET /api/Inventory/balance`: Get current stock balance for all products.
- `GET /api/Inventory/low-stock`: List items that are below their reorder level.

### Products
- `POST /api/Products`: Create a new product. (Requires `Vendor` role)
- `GET /api/Products/my-products`: Get list of products created by the current vendor.

### Stock
- `POST /api/Stock`: Process individual stock movements (Stock-In, Stock-Out, Transfer).

### Warehouses
- `GET /api/Warehouses`: List all warehouses.
- `POST /api/Warehouses`: Create a new warehouse.

## How to Test via Swagger
1. Run the application.
2. Navigate to `http://localhost:5033/swagger`.
3. Login via `/api/Auth/login` to get your JWT token.
4. Click the **Authorize** button at the top right of the Swagger UI.
5. Enter the token in the format: `Bearer {your_token_here}`.
6. Now you can test the protected endpoints!

## Configuration
Ensure your `appsettings.json` has the correct `ConnectionStrings` and `Jwt` settings:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=InventoryTrackerDb;User=root;Password=yourpassword;"
},
"Jwt": {
  "Key": "YourSecretKeyGoesHere",
  "Issuer": "InventoryTracker",
  "Audience": "InventoryTrackerUsers"
}
```

Video :- https://drive.google.com/file/d/1k4gB0acpYx9FKZp-hEw5Wb_LkORhEkMm/view?usp=sharing
