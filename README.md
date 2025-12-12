# Pharmacy Management System

A full-stack pharmacy management application built with Angular frontend and .NET Core API backend.

## 🏗️ Architecture

- **Frontend**: Angular 20.3 with Angular Material UI
- **Backend**: .NET 9.0 Web API
- **Database**: MySQL with Entity Framework Core
- **Authentication**: JWT Bearer tokens

## 📁 Project Structure

```
├── pharmacy-frontend/     # Angular frontend application
├── PharmacyAPI/          # .NET Core Web API
└── PharmacyAPI.Tests/    # Unit tests
```

## 🚀 Quick Start

### Prerequisites

- Node.js (v18+)
- .NET 9.0 SDK
- MySQL Server

### Backend Setup

1. Navigate to the API directory:
   ```bash
   cd PharmacyAPI
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Update database connection string in `appsettings.json`

4. Run migrations:
   ```bash
   dotnet ef database update
   ```

5. Start the API:
   ```bash
   dotnet run
   ```

### Frontend Setup

1. Navigate to the frontend directory:
   ```bash
   cd pharmacy-frontend
   ```

2. Install dependencies:
   ```bash
   npm install
   ```

3. Start the development server:
   ```bash
   npm start
   ```

4. Open browser to `http://localhost:4200`

## 🔧 Features

- User authentication and authorization
- Medicine inventory management
- Prescription upload and verification
- Order management
- Admin dashboard
- Role-based access control

## 🛠️ Development

### Frontend Commands

- `npm start` - Start development server
- `npm run build` - Build for production
- `npm test` - Run unit tests

### Backend Commands

- `dotnet run` - Start API server
- `dotnet test` - Run tests
- `dotnet ef migrations add <name>` - Create migration

## 📝 API Documentation

API documentation is available via Swagger UI when running the backend in development mode.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request