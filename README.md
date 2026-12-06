
# VetCare

## Veterinary Hospital Management and E-Commerce System

VetCare is a web-based veterinary hospital management and e-commerce system developed as an MCSD graduation project using ASP.NET Core MVC, Web API, Entity Framework Core and SQL Server.

The application combines veterinary hospital management and online shopping within a single platform.

## Technologies

- C#
- .NET 10
- ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server LocalDB
- ASP.NET Core Identity
- LINQ
- Razor Views
- HTML5, CSS3 and JavaScript
- Bootstrap
- Swagger / OpenAPI
- Git and GitHub

## Project Architecture

The project follows a five-layer architecture.

| Layer | Responsibility |
|---|---|
| VetCare.Entities | Domain entities and enums |
| VetCare.DataAccess | Database context, repositories and migrations |
| VetCare.Business | Business logic and services |
| VetCare.WebAPI | RESTful API endpoints |
| VetCare.WebUI | MVC application and user interface |

## Design Patterns and Principles

- Generic Repository Pattern
- Generic Service Pattern
- Dependency Injection
- Layered Architecture
- SOLID Principles
- Separation of Concerns

## Features

### Administration Panel

- Administrative dashboard
- Product and category management
- Product image management
- Stock management
- Patient management
- Pet owner management
- Veterinarian management
- Appointment management
- Order management
- User management

### Veterinary Hospital Management

- Patient registration
- Pet owner records
- Species and breed management
- Veterinarian records
- Appointment scheduling and status management

### E-Commerce

- Product listing and details
- Product search and filtering
- Category and brand filtering
- Price range filtering
- Product sorting
- Shopping cart
- Checkout
- Simulated payment
- Order history
- Stock validation
- Order status tracking

### Authentication and Authorization

- User registration and login
- ASP.NET Core Identity
- Role-based authorization
- Admin, Veterinarian and Customer roles
- Password validation
- Account activation and deactivation
- Secure development configuration with User Secrets

## RESTful Web API

Product CRUD operations are available through the Web API.

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/Products | List products |
| GET | /api/Products/{id} | Get product details |
| POST | /api/Products | Create a product |
| PUT | /api/Products/{id} | Update a product |
| DELETE | /api/Products/{id} | Delete a product |

Swagger UI is available in the development environment.

## Getting Started

### Requirements

- .NET 10 SDK
- Visual Studio
- SQL Server LocalDB
- Entity Framework Core Tools

### Installation

1. Clone the repository:

```bash
git clone https://github.com/adenyabasak/VetCare.git
```

2. Open `VetCare.slnx` in Visual Studio.

3. Restore NuGet packages.

4. Set `VetCare.WebUI` as the startup project.

5. Open Package Manager Console and select `VetCare.DataAccess` as the default project.

6. Apply database migrations:

```powershell
Update-Database
```

7. Configure administrator credentials using User Secrets in the VetCare.WebUI project:

```json
{
  "AdminSettings": {
    "Email": "admin@example.com",
    "Password": "ReplaceWithYourStrongPassword!"
  }
}
```

8. Run VetCare.WebUI using the HTTPS profile.

9. Run VetCare.WebAPI separately to explore the API using Swagger.

Products can be added through the administration panel after database initialization.

## Project Scope

This project was developed for educational purposes.

The payment system is simulated and does not process real financial transactions. The Web API is intended for local development and demonstration.

## Developer

Başak Erdoğan

GitHub: [adenyabasak](https://github.com/adenyabasak)

## Project Type

MCSD Graduation Project — 2026
