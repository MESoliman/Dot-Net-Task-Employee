# Employee Management System

A full-stack web application built with ASP.NET Core and Angular for managing employee data with complete CRUD operations.

## 🚀 Features

- **View Employees**: List all employees with their details
- **Add Employee**: Create new employee records with validation
- **Edit Employee**: Update existing employee information
- **Delete Employee**: Remove employees with confirmation dialog
- **Data Persistence**: SQLite database for data storage
- **Responsive Design**: Clean, modern UI that works on all devices
- **Form Validation**: Client and server-side validation
- **Error Handling**: Proper error messages and loading states

## 🛠 Tech Stack

### Backend
- **ASP.NET Core 8** - Web API
- **Entity Framework Core** - ORM
- **SQLite** - Database
- **Repository Pattern** - Data access layer
- **Clean Architecture** - Separation of concerns

### Frontend
- **Angular 20** - SPA Framework
- **TypeScript** - Type-safe development
- **RxJS** - Reactive programming
- **CSS3** - Modern styling

## 📁 Project Structure

EmployeeManager/
├── backend/
│   ├── EmployeeManager.Api/        # Web API Controllers
│   ├── EmployeeManager.Core/       # Domain Entities & Interfaces
│   └── EmployeeManager.Data/       # Data Access & Repositories
└── frontend/
└── employee-app/               # Angular Application

## 🏃‍♂️ Running the Application

### Prerequisites
- .NET 8 SDK
- Node.js 18+ 
- Angular CLI

### Backend Setup
```bash
cd backend/EmployeeManager.Api
dotnet restore
dotnet run

### Frontend Setup
cd frontend/employee-app
npm install
ng serve

*********  PLEASE DONT FORGET TO CHANGE BACKEND URL IN THE CONSTANTS file src/app/config/constants.ts  **********

GET -> /api/employees -> Get all employees
GET -> /api/employees/{id} -> Get employee by ID
POST -> /api/employees -> Create new employee
PUT -> /api/employees/{id} -> Update employee
DELETE -> /api/employees/{id} -> Delete employee


Database Schema
    Employees Table:
        Id (int, Primary Key)
        FirstName (string, Required)
        LastName (string, Required)
        Email (string, Required)
        Department (string)
        Position (string)
        HireDate (DateTime)
        CreatedAt (DateTime)
        UpdatedAt (DateTime, Nullable)

✨ Design Patterns Used

Repository Pattern - Data access abstraction
Dependency Injection - Loose coupling
DTO Pattern - Data transfer objects for API
Observer Pattern - Angular reactive forms

🚀 Future Enhancements

Authentication & Authorization - JWT/SSO integration
Service Layer - Move business logic from controllers
Unit Testing - Comprehensive test coverage
Docker Support - Containerized deployment
Search & Filtering - Employee search functionality
Pagination - Handle large datasets
Audit Trail - Track changes to employee data
File Upload - Employee profile pictures

👨‍💻 Developer Notes
This application demonstrates:

Clean separation of concerns
RESTful API design
Modern Angular development practices
Entity Framework Code-First approach
Responsive web design
Error handling and validation

Built in approximately 4 hours as a technical assessment demonstrating full-stack development skills.