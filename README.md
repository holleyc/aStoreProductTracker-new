# Store Product Tracker

A full-stack application for tracking store inventory and products, built with Angular frontend and .NET Core Web API backend.

**Developed by:** holleyc  
**Contact:** chris57575@hotmail.com

## Features

- **Product Management**: Add, edit, delete, and view products
- **Inventory Tracking**: Track stock quantities and reorder levels
- **Pricing Management**: Manage sourced prices, selling prices, and profit margins
- **Category & Brand Organization**: Organize products by categories and brands
- **Supplier Management**: Track product suppliers
- **Dark/Light Theme**: Clean minimalistic theme switcher
- **Modern UI**: Material Design interface with Angular Material

## Technology Stack

### Backend
- **.NET Core 8** - Web API framework
- **Entity Framework Core** - ORM for database operations
- **PostgreSQL** - Database (configurable)
- **Clean Architecture** - Separation of concerns with layered architecture

### Frontend
- **Angular 17+** - Frontend framework
- **Angular Material** - UI component library
- **RxJS** - Reactive programming
- **TypeScript** - Type-safe JavaScript

## Project Structure

```
aStoreProductTracker/
├── backend/
│   ├── StoreTracker.API/         # Web API controllers and configuration
│   ├── StoreTracker.Core/        # Domain models and interfaces
│   ├── StoreTracker.Infrastructure/ # Data access and repositories
│   └── StoreTracker.Services/    # Business logic services
├── backend/frontend/             # Angular application
│   ├── src/app/components/       # UI components
│   ├── src/app/services/         # HTTP services
│   └── src/app/models/           # TypeScript interfaces
└── run-dev.sh                   # Development server script
```

## Prerequisites

- **.NET Core 8.0 SDK**
- **Node.js 18+**
- **Angular CLI** (`npm install -g @angular/cli`)
- **PostgreSQL** (or update connection string for other databases)

## Setup Instructions

### 1. Database Setup

1. Install PostgreSQL
2. Create a database named `StoreTrackerDb`
3. Update the connection string in `backend/StoreTracker.API/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=StoreTrackerDb;Username=your_username;Password=your_password"
     }
   }
   ```

### 2. Backend Setup

1. Navigate to the backend directory:
   ```bash
   cd backend
   ```

2. Restore .NET packages:
   ```bash
   dotnet restore
   ```

3. Create database migrations:
   ```bash
   dotnet ef migrations add InitialCreate --project StoreTracker.Infrastructure --startup-project StoreTracker.API
   ```

4. Update the database:
   ```bash
   dotnet ef database update --project StoreTracker.Infrastructure --startup-project StoreTracker.API
   ```

### 3. Frontend Setup

1. Navigate to the frontend directory:
   ```bash
   cd backend/frontend
   ```

2. Install npm packages:
   ```bash
   npm install
   ```

## Running the Application

### Option 1: Use the Development Script (Recommended)

From the root directory:
```bash
./run-dev.sh
```

This will start both backend and frontend servers:
- Backend API: http://localhost:5000
- Frontend: http://localhost:4200

### Option 2: Start Manually

**Start Backend:**
```bash
cd backend
dotnet run --project StoreTracker.API
```

**Start Frontend (in another terminal):**
```bash
cd backend/frontend
ng serve
```

## API Endpoints

- `GET /api/products` - Get all active products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Soft delete product
- `GET /api/products/category/{category}` - Get products by category
- `GET /api/products/brand/{brand}` - Get products by brand
- `GET /api/products/low-stock` - Get low stock products

## Development

### Backend Development

The backend follows Clean Architecture principles:
- **API Layer**: Controllers and configuration
- **Core Layer**: Domain entities and interfaces
- **Infrastructure Layer**: Data access and external services
- **Services Layer**: Business logic

### Frontend Development

The Angular application uses:
- **Components**: UI components in `src/app/components/`
- **Services**: HTTP services in `src/app/services/`
- **Models**: TypeScript interfaces in `src/app/models/`

### Adding New Features

1. Define the entity in `StoreTracker.Core/Entities/`
2. Add repository interface in `StoreTracker.Core/Interfaces/`
3. Implement repository in `StoreTracker.Infrastructure/Repositories/`
4. Create service in `StoreTracker.Services/Services/`
5. Add controller in `StoreTracker.API/Controllers/`
6. Create Angular service and components as needed

## Building for Production

### Backend
```bash
cd backend
dotnet publish -c Release
```

### Frontend
```bash
cd backend/frontend
ng build --configuration=production
```

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is open source and available under the [MIT License](LICENSE).