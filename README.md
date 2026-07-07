# Construction Material Management System API

A complete production-ready .NET 10 Web API for managing construction materials, sites, vendors, and stock with JWT authentication and role-based authorization.

## Technology Stack

- **.NET 10 Web API**
- **Entity Framework Core**
- **MySQL Database**
- **JWT Authentication**
- **Swagger/OpenAPI**
- **Repository Pattern**
- **Clean Architecture**
- **AutoMapper**
- **Serilog Logging**
- **BCrypt Password Hashing**

## Project Structure

```
ConstructionManagement.API/          # Main API project
ConstructionManagement.Application/   # Application layer (DTOs, Services, Interfaces)
ConstructionManagement.Domain/         # Domain layer (Entities)
ConstructionManagement.Infrastructure/ # Infrastructure layer (DbContext, Repositories)
Database/                             # SQL scripts
```

## Features

### Authentication & Authorization
- JWT-based authentication
- Role-based authorization (Admin, SiteSupervisor, Accountant)
- Password hashing with BCrypt
- Change password and reset password functionality

### Master Data Management
- **Users**: Manage system users with roles
- **Construction Sites**: Manage construction sites
- **Units**: Manage units of measurement
- **Materials**: Manage materials with categories
- **Vendors**: Manage vendors with GST validation
- **Work Types**: Manage work types for consumption tracking

### Operations
- **Material Receipt**: Record material receipts from vendors
- **Material Transfer**: Transfer materials between sites
- **Material Consumption**: Record material consumption by work type
- **Vendor Payments**: Track vendor payments
- **Attachments**: File upload support for documents

### Stock Management
- Automatic stock ledger (ICJ) entries on approval
- Real-time stock balance calculation
- Prevent negative stock
- Transfer in/out tracking

### Reports
- Current Stock Report
- Material Ledger with filters
- Vendor Payment Report
- Material Consumption Report
- Site-wise Stock Report

## Database Setup

1. **Execute the database schema script:**
   ```bash
   mysql -u your_user -p your_database < Database/01_CreateTables.sql
   ```

2. **Run the seed data script:**
   ```bash
   mysql -u your_user -p your_database < Database/02_SeedData.sql
   ```

## Configuration

Update `appsettings.json` with your database connection string and JWT settings:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your_host;Database=your_database;User=your_user;Password=your_password;"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "ConstructionManagementAPI",
    "Audience": "ConstructionManagementClient",
    "ExpiryInHours": "24"
  },
  "UploadPath": "uploads"
}
```

## Installation

1. **Restore NuGet packages:**
   ```bash
   dotnet restore
   ```

2. **Build the solution:**
   ```bash
   dotnet build
   ```

3. **Run the application:**
   ```bash
   dotnet run --project construction_app_api
   ```

The API will be available at:
- **Swagger UI**: `https://localhost:5001/` (or `http://localhost:5000/`)
- **API Base URL**: `https://localhost:5001/api`

## API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration
- `POST /api/auth/change-password` - Change password
- `POST /api/auth/reset-password` - Reset password

### Master Tables
- `GET /api/constructionsite` - Get all sites
- `GET /api/constructionsite/{id}` - Get site by ID
- `POST /api/constructionsite` - Create site
- `PUT /api/constructionsite/{id}` - Update site
- `DELETE /api/constructionsite/{id}` - Delete site

- `GET /api/unit` - Get all units
- `GET /api/unit/{id}` - Get unit by ID
- `POST /api/unit` - Create unit
- `PUT /api/unit/{id}` - Update unit
- `DELETE /api/unit/{id}` - Delete unit

- `GET /api/material` - Get all materials
- `GET /api/material/{id}` - Get material by ID
- `POST /api/material` - Create material
- `PUT /api/material/{id}` - Update material
- `DELETE /api/material/{id}` - Delete material

- `GET /api/vendor` - Get all vendors
- `GET /api/vendor/{id}` - Get vendor by ID
- `POST /api/vendor` - Create vendor
- `PUT /api/vendor/{id}` - Update vendor
- `DELETE /api/vendor/{id}` - Delete vendor

- `GET /api/worktype` - Get all work types
- `GET /api/worktype/{id}` - Get work type by ID
- `POST /api/worktype` - Create work type
- `PUT /api/worktype/{id}` - Update work type
- `DELETE /api/worktype/{id}` - Delete work type

### Operations
- `GET /api/materialreceipt` - Get all receipts
- `GET /api/materialreceipt/{id}` - Get receipt by ID
- `POST /api/materialreceipt` - Create receipt
- `PUT /api/materialreceipt/{id}` - Update receipt
- `DELETE /api/materialreceipt/{id}` - Delete receipt
- `POST /api/materialreceipt/{id}/approve` - Approve receipt

- `GET /api/materialtransfer` - Get all transfers
- `GET /api/materialtransfer/{id}` - Get transfer by ID
- `POST /api/materialtransfer` - Create transfer
- `PUT /api/materialtransfer/{id}` - Update transfer
- `DELETE /api/materialtransfer/{id}` - Delete transfer
- `POST /api/materialtransfer/{id}/approve` - Approve transfer

- `GET /api/materialconsumption` - Get all consumptions
- `GET /api/materialconsumption/{id}` - Get consumption by ID
- `POST /api/materialconsumption` - Create consumption
- `PUT /api/materialconsumption/{id}` - Update consumption
- `DELETE /api/materialconsumption/{id}` - Delete consumption
- `POST /api/materialconsumption/{id}/approve` - Approve consumption

- `GET /api/vendorpayment` - Get all payments
- `GET /api/vendorpayment/{id}` - Get payment by ID
- `POST /api/vendorpayment` - Create payment
- `PUT /api/vendorpayment/{id}` - Update payment
- `DELETE /api/vendorpayment/{id}` - Delete payment
- `POST /api/vendorpayment/{id}/approve` - Approve payment

### Reports
- `GET /api/report/current-stock` - Current stock report
- `GET /api/report/material-ledger` - Material ledger with filters
- `GET /api/report/vendor-payment` - Vendor payment report
- `GET /api/report/material-consumption` - Material consumption report
- `GET /api/report/site-stock` - Site-wise stock report

### Attachments
- `GET /api/attachment` - Get all attachments
- `GET /api/attachment/{id}` - Get attachment by ID
- `GET /api/attachment/by-entity` - Get attachments by entity
- `POST /api/attachment/upload` - Upload file
- `DELETE /api/attachment/{id}` - Delete attachment

## Role-Based Access Control

### Admin
- Full access to all features
- Can manage users and their roles
- Can approve all transactions

### SiteSupervisor
- Material Receipt management
- Material Transfer management
- Material Consumption management
- View only assigned sites

### Accountant
- Vendor Payment management
- Reports access
- Vendor management

## Stock Management Logic

The system automatically maintains stock ledger entries (ICJ) when transactions are approved:

1. **Material Receipt Approved**: Adds inward entry, increases stock
2. **Material Consumption Approved**: Adds outward entry, decreases stock
3. **Material Transfer Approved**: 
   - Transfer Out entry at source site (decreases stock)
   - Transfer In entry at destination site (increases stock)

The system prevents negative stock by validating available balance before approving consumption or transfers.

## Default Users

After running the seed script, the following users are created (password: Admin@123):

- **Username**: admin, **Role**: Admin
- **Username**: supervisor1, **Role**: SiteSupervisor
- **Username**: supervisor2, **Role**: SiteSupervisor
- **Username**: accountant1, **Role**: Accountant
- **Username**: accountant2, **Role**: Accountant

**Important**: Change the default passwords in production!

## File Upload

Supported file types: jpg, jpeg, png, pdf
Maximum file size: 10 MB
Upload location: `uploads/` directory (configurable)

## Logging

Logs are written to:
- Console output
- File: `logs/log-{date}.txt` (daily rolling)

## Development

To run in development mode:
```bash
dotnet run --project construction_app_api
```

Swagger UI will be available at the root URL.

## Production Deployment

1. Update connection strings in `appsettings.json`
2. Set strong JWT secret key
3. Enable HTTPS
4. Configure CORS for your frontend domain
5. Set up proper logging and monitoring
6. Run database migrations if using EF Core migrations

## License

This project is proprietary software.
