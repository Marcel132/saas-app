# Pentester Marketplace

A full-stack SaaS marketplace platform connecting companies with penetration testers for security audits and vulnerability assessments.  
*Status: Active development*

## Architecture & Design Principles

- **Clean Architecture & Layered Architecture** – strict separation of concerns (`Api`, `Application`, `Domain`, `Infrastructure`)
- **CQRS (Command Query Responsibility Segregation)** – custom `IDispatcher` separating write commands from read-optimized queries
- **Tactical Domain-Driven Design (DDD)** – rich domain models encapsulating invariants, state machines, and domain exceptions
- **Unit of Work & Repository Pattern** – transactional data consistency (`IUnitOfWork`) and dedicated query/command repositories
- **Signal-Based Frontend Architecture** – unidirectional data flow with isolated API services, Signal stores, and dumb UI components

## Tech Stack

### Backend
- **C# / ASP.NET Core** (Web API, API Versioning, Global Exception Handling)
- **Entity Framework Core** (Fluent API configurations, migrations, read projections)
- **Authentication & Security:** JWT with Refresh Token rotation in `HttpOnly` cookies, custom `[HasPermission]` policy-based authorization

### Frontend
- **Angular 21** (Standalone Components, Signals, RxJS, Reactive Forms)
- **Routing & HTTP:** Functional Route Guards, HTTP Interceptors (automatic token refresh & error handling)
- **Styling:** SCSS (Responsive Web Design, CSS Variables)

### Database & Testing
- **PostgreSQL** (relational schema, foreign keys, indexes)
- **NUnit** (unit tests for domain logic and command/query handlers)

## Key Features

- Role-based registration and authentication (Company & Pentester accounts) with granular permission control
- Session management using short-lived JWTs and `HttpOnly` refresh cookies
- Contract lifecycle management (publishing security audit offers, reviewing and accepting pentester applications)
- Pentester assignment workflow, scope/request definition, and report tracking

## UI Preview

<details>
  <summary><strong>Authorization Flow (Register & Login with Validation & Error Handling)</strong></summary>
  <br />

  <table>
    <thead>
      <tr>
        <th align="center">Company Registration (Success State)</th>
        <th align="center">Pentester Registration (Password Policy Validation)</th>
      </tr>
    </thead>
    <tbody>
      <tr>
        <td align="center" valign="top">
          <img width="696" height="1590" alt="Company registration form with validation and API success alert" src="https://github.com/user-attachments/assets/54702ce9-6e26-4921-a8d5-724c445e8cb8" />
        </td>
        <td align="center" valign="top">
          <img width="656" height="1590" alt="Pentester registration form with validation and API success alert" src="https://github.com/user-attachments/assets/015682ba-2227-4da4-a120-5d38377e8d4b" />
        </td>
      </tr>
    </tbody>
  </table>

  <p align="center"><strong>Login Page</strong></p>
  <p align="center">
    <img width="780" alt="Login page with reactive form validation" src="https://github.com/user-attachments/assets/2c164d8d-9e9e-4ef6-a557-fb263cad10ee" />
  </p>
</details>