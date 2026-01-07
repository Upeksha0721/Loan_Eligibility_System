# Loan Eligibility System - Project Structure

```
LoanEligibilitySystem/
│
├── Backend/                                    # ASP.NET Core Web API
│   ├── LoanEligibilityAPI/
│   │   ├── Controllers/
│   │   │   ├── LoanController.cs              # Main loan operations controller
│   │   │   └── CustomerController.cs          # Customer CRUD operations
│   │   ├── Models/
│   │   │   ├── LoanRequest.cs                 # Loan calculation request model
│   │   │   ├── LoanResponse.cs                # Loan calculation response model
│   │   │   ├── Customer.cs                    # Customer entity model
│   │   │   └── LoanApplication.cs             # Loan application entity
│   │   ├── Services/
│   │   │   ├── ILoanService.cs                # Loan service interface
│   │   │   ├── LoanService.cs                 # Loan business logic
│   │   │   ├── ICustomerService.cs            # Customer service interface
│   │   │   └── CustomerService.cs             # Customer CRUD logic
│   │   ├── Data/
│   │   │   ├── ApplicationDbContext.cs        # EF Core DB Context
│   │   │   └── DatabaseInitializer.cs         # Seed data
│   │   ├── Program.cs                         # App entry point
│   │   ├── appsettings.json                   # Configuration
│   │   └── LoanEligibilityAPI.csproj         # Project file
│   │
│   └── Database/
│       ├── CreateDatabase.sql                  # Database creation script
│       ├── CreateTables.sql                    # Table creation scripts
│       └── StoredProcedures.sql                # SP for CRUD operations
│
├── Frontend/                                   # Angular Application
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/
│   │   │   │   ├── loan-calculator/
│   │   │   │   │   ├── loan-calculator.component.ts
│   │   │   │   │   ├── loan-calculator.component.html
│   │   │   │   │   └── loan-calculator.component.css
│   │   │   │   ├── loan-result/
│   │   │   │   │   ├── loan-result.component.ts
│   │   │   │   │   ├── loan-result.component.html
│   │   │   │   │   └── loan-result.component.css
│   │   │   │   ├── customer-list/
│   │   │   │   │   ├── customer-list.component.ts
│   │   │   │   │   ├── customer-list.component.html
│   │   │   │   │   └── customer-list.component.css
│   │   │   │   └── customer-form/
│   │   │   │       ├── customer-form.component.ts
│   │   │   │       ├── customer-form.component.html
│   │   │   │       └── customer-form.component.css
│   │   │   ├── services/
│   │   │   │   ├── loan.service.ts             # Loan API service
│   │   │   │   └── customer.service.ts         # Customer CRUD service
│   │   │   ├── models/
│   │   │   │   ├── loan-request.model.ts
│   │   │   │   ├── loan-response.model.ts
│   │   │   │   └── customer.model.ts
│   │   │   ├── app.component.ts
│   │   │   ├── app.component.html
│   │   │   ├── app.component.css
│   │   │   └── app.routes.ts
│   │   ├── assets/
│   │   ├── styles.css                          # Global styles (blue & white)
│   │   └── index.html
│   ├── angular.json
│   ├── package.json
│   ├── tsconfig.json
│   └── README.md
│
├── README.md                                   # Main project documentation
└── .gitignore

```

## Key Features Implemented

### Backend (ASP.NET Core)
1. **Loan Controller** - Calculate EMI, check eligibility, risk categorization
2. **Customer Controller** - Complete CRUD operations for customers
3. **Stored Procedures** - Database operations using SQL stored procedures
4. **RESTful API** - JSON responses for all endpoints

### Frontend (Angular)
1. **Loan Calculator** - Input form with validation
2. **Loan Result Display** - EMI, eligibility, risk level
3. **Customer Management** - Create and Read operations
4. **Blue & White Theme** - Professional color scheme throughout

### Database (MS SQL)
1. **Customers Table** - Store customer information
2. **LoanApplications Table** - Store loan history
3. **Stored Procedures** - SP_GetCustomer, SP_CreateCustomer, SP_GetAllCustomers, SP_CalculateLoan

## Color Scheme
- Primary Blue: #2563eb (Royal Blue)
- Light Blue: #3b82f6
- Accent Blue: #1e40af
- Background: #ffffff (White)
- Secondary Background: #f8fafc
- Text: #1e293b
- Success: #10b981
- Warning: #f59e0b
- Error: #ef4444
