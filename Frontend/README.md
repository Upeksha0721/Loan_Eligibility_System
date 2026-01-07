# Loan Eligibility System - Frontend (Angular)

## Overview
This is the frontend application for the Loan Eligibility System built with Angular 18 and featuring a professional blue and white color theme.

## Features
- **Loan Calculator**: Calculate EMI and check loan eligibility
- **Customer Management**: Create and view customers (CRUD operations)
- **Responsive Design**: Works on desktop, tablet, and mobile devices
- **Professional UI**: Blue and white theme with smooth animations

## Technology Stack
- Angular 18
- TypeScript
- RxJS
- Standalone Components
- CSS3 with Custom Properties

## Prerequisites
- Node.js (v18 or higher)
- npm (v9 or higher)
- Angular CLI (`npm install -g @angular/cli`)

## Installation

1. Navigate to the Frontend directory:
```bash
cd Frontend
```

2. Install dependencies:
```bash
npm install
```

3. Update API URL in services:
   - Open `src/app/services/loan.service.ts`
   - Open `src/app/services/customer.service.ts`
   - Update the `apiUrl` to match your backend URL (default: `https://localhost:7000`)

## Running the Application

### Development Server
```bash
npm start
```
or
```bash
ng serve
```

The application will be available at `http://localhost:4200`

### Production Build
```bash
npm run build
```

The build artifacts will be stored in the `dist/` directory.

## Project Structure
```
src/
├── app/
│   ├── components/
│   │   ├── loan-calculator/      # Loan calculation component
│   │   ├── customer-list/        # Customer listing (READ)
│   │   └── customer-form/        # Customer creation (CREATE)
│   ├── services/
│   │   ├── loan.service.ts       # Loan API service
│   │   └── customer.service.ts   # Customer CRUD service
│   ├── models/
│   │   └── models.ts             # TypeScript interfaces
│   ├── app.component.*           # Main app component
│   ├── app.routes.ts             # Routing configuration
│   └── app.config.ts             # App configuration
├── assets/                        # Static assets
├── styles.css                     # Global styles (blue & white theme)
└── index.html                     # Main HTML file
```

## Features Implementation

### 1. Loan Calculator
- Input loan amount, interest rate, tenure, and monthly income
- Real-time validation
- Calculate EMI and eligibility
- Display risk categorization

### 2. Customer Management
- **Create**: Add new customers with validation
- **Read**: View all customers in a table
- Professional table design with hover effects

### 3. UI/UX Features
- Gradient backgrounds
- Smooth animations and transitions
- Responsive grid layout
- Loading indicators
- Success/Error alerts
- Form validation with error messages

## Color Scheme
- Primary Blue: `#2563eb`
- Light Blue: `#3b82f6`
- Dark Blue: `#1e40af`
- White: `#ffffff`
- Light Gray: `#f8fafc`
- Success: `#10b981`
- Warning: `#f59e0b`
- Error: `#ef4444`

## Available Routes
- `/calculator` - Loan eligibility calculator
- `/customers` - View all customers
- `/add-customer` - Create new customer

## API Integration
The frontend communicates with the ASP.NET Core backend via HTTP requests:
- `POST /api/loan/calculate` - Calculate loan eligibility
- `GET /api/customer` - Get all customers
- `POST /api/customer` - Create new customer
- `DELETE /api/customer/{id}` - Delete customer

## Browser Support
- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)

## Development Tips
1. Use `ng generate component component-name` to generate new components
2. Run `ng serve` with `--open` flag to automatically open browser
3. Use `ng build --watch` for continuous builds during development

## Troubleshooting

### CORS Errors
Ensure the backend is configured to allow requests from `http://localhost:4200`

### API Connection Issues
1. Verify backend is running
2. Check API URLs in service files
3. Ensure correct port numbers

### Build Errors
1. Delete `node_modules` folder
2. Delete `package-lock.json`
3. Run `npm install` again

## Contributing
This project follows Angular best practices and coding standards.

## License
This project is for educational purposes.
