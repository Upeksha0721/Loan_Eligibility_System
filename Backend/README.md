# Loan Eligibility System - Backend (ASP.NET Core)

## Overview
This is the backend API for the Loan Eligibility System built with ASP.NET Core 8.0, featuring RESTful endpoints and SQL Server with stored procedures.

## Features
- **Loan Calculation**: Calculate EMI and determine eligibility
- **Customer Management**: Full CRUD operations using stored procedures
- **Risk Assessment**: Automatic risk categorization based on EMI-to-Income ratio
- **JSON Responses**: All endpoints return JSON format
- **Swagger Documentation**: Interactive API documentation

## Technology Stack
- ASP.NET Core 8.0
- Entity Framework Core 8.0
- SQL Server
- Swagger/OpenAPI

## Prerequisites
- .NET 8.0 SDK
- SQL Server (2019 or later)
- Visual Studio 2022 or VS Code

## Database Setup

### 1. Create Database
Execute the SQL scripts in order:

```sql
-- Run these scripts in SQL Server Management Studio
1. Backend/Database/CreateDatabase.sql
2. Backend/Database/CreateTables.sql
3. Backend/Database/StoredProcedures.sql
```

### 2. Update Connection String
Open `appsettings.json` and update the connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=LoanEligibilityDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER` with your SQL Server instance name (e.g., `localhost`, `.\SQLEXPRESS`).

## Installation

1. Navigate to the Backend directory:
```bash
cd Backend/LoanEligibilityAPI
```

2. Restore NuGet packages:
```bash
dotnet restore
```

3. Build the project:
```bash
dotnet build
```

## Running the Application

### Development Mode
```bash
dotnet run
```

The API will be available at:
- HTTPS: `https://localhost:7000`
- HTTP: `http://localhost:5000`

### Using Visual Studio
1. Open `LoanEligibilityAPI.csproj`
2. Press F5 or click "Run"

## API Endpoints

### Loan Controller

#### Calculate Loan Eligibility
```
POST /api/loan/calculate
Content-Type: application/json

{
  "loanAmount": 500000,
  "interestRate": 8.5,
  "tenureMonths": 60,
  "monthlyIncome": 50000
}
```

**Response:**
```json
{
  "emi": 10253.43,
  "emiToIncomeRatio": 20.51,
  "eligibilityStatus": "Eligible",
  "riskLevel": "Low Risk",
  "message": "Congratulations! Your loan application is approved with low risk."
}
```

#### Calculate EMI Only
```
GET /api/loan/calculate-emi?loanAmount=500000&interestRate=8.5&tenureMonths=60
```

### Customer Controller

#### Get All Customers
```
GET /api/customer
```

#### Get Customer by ID
```
GET /api/customer/{id}
```

#### Create Customer
```
POST /api/customer
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "phone": "+1234567890",
  "monthlyIncome": 50000
}
```

#### Update Customer
```
PUT /api/customer/{id}
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.updated@example.com",
  "phone": "+1234567890",
  "monthlyIncome": 55000
}
```

#### Delete Customer
```
DELETE /api/customer/{id}
```

## Project Structure
```
LoanEligibilityAPI/
├── Controllers/
│   ├── LoanController.cs          # Loan calculation endpoints
│   └── CustomerController.cs      # Customer CRUD endpoints
├── Models/
│   ├── Customer.cs                # Customer entity
│   ├── LoanApplication.cs         # Loan application entity
│   ├── LoanRequest.cs             # Loan request DTO
│   └── LoanResponse.cs            # Loan response DTO
├── Services/
│   ├── ILoanService.cs            # Loan service interface
│   ├── LoanService.cs             # Loan business logic
│   ├── ICustomerService.cs        # Customer service interface
│   └── CustomerService.cs         # Customer CRUD with stored procedures
├── Data/
│   └── ApplicationDbContext.cs    # EF Core DB Context
├── Program.cs                      # Application entry point
└── appsettings.json               # Configuration
```

## Business Logic

### EMI Calculation Formula
```
EMI = P × r × (1 + r)^n / ((1 + r)^n - 1)

Where:
P = Loan Amount
r = Monthly Interest Rate (Annual Rate / 12 / 100)
n = Tenure in Months
```

### Eligibility Rules
1. **Eligible**: EMI ≤ 40% of monthly income
2. **Not Eligible**: EMI > 40% of monthly income

### Risk Categorization
- **Low Risk**: EMI ≤ 30% of income
- **Medium Risk**: 30% < EMI ≤ 40% of income
- **High Risk**: EMI > 40% of income

## Stored Procedures

The application uses the following stored procedures:
- `SP_GetCustomer` - Get customer by ID
- `SP_GetAllCustomers` - Get all customers
- `SP_CreateCustomer` - Create new customer
- `SP_UpdateCustomer` - Update existing customer
- `SP_DeleteCustomer` - Delete customer
- `SP_SaveLoanApplication` - Save loan application
- `SP_GetLoanApplicationsByCustomer` - Get customer's loan history

## CORS Configuration

The API is configured to allow requests from:
- `http://localhost:4200` (Angular development server)

To add more origins, modify `Program.cs`:
```csharp
policy.WithOrigins("http://localhost:4200", "https://your-domain.com")
```

## Swagger Documentation

When running in development mode, access Swagger UI at:
```
https://localhost:7000/swagger
```

## Testing

### Using Swagger
1. Run the application
2. Navigate to `/swagger`
3. Test endpoints directly from the UI

### Using Postman
Import the endpoints and test with sample data.

### Using curl
```bash
curl -X POST https://localhost:7000/api/loan/calculate \
  -H "Content-Type: application/json" \
  -d '{
    "loanAmount": 500000,
    "interestRate": 8.5,
    "tenureMonths": 60,
    "monthlyIncome": 50000
  }'
```

## Error Handling
The API returns appropriate HTTP status codes:
- `200 OK` - Successful request
- `201 Created` - Resource created
- `204 No Content` - Successful deletion
- `400 Bad Request` - Invalid input
- `404 Not Found` - Resource not found
- `500 Internal Server Error` - Server error

## Security Considerations
- Input validation on all endpoints
- SQL injection prevention through parameterized queries
- CORS configured for specific origins
- HTTPS enabled by default

## Troubleshooting

### Database Connection Issues
1. Verify SQL Server is running
2. Check connection string in `appsettings.json`
3. Ensure database and tables are created
4. Verify Windows Authentication or use SQL Authentication

### Port Already in Use
Change the port in `Properties/launchSettings.json`:
```json
"applicationUrl": "https://localhost:7001;http://localhost:5001"
```

### EF Core Migrations (Optional)
If you want to use migrations instead of SQL scripts:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Performance Optimization
- Stored procedures for database operations
- Async/await for all I/O operations
- Indexed database columns
- Connection pooling enabled

## Contributing
Follow ASP.NET Core best practices and maintain clean code architecture.

## License
This project is for educational purposes.
