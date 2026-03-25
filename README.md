# Projekt-Forum
A full-stack forum application built with .NET 8, following **Clean Architecture** and **CQRS** (Command Query Responsibility Segregation) patterns.

---

## Tech Stack

- .NET 8
- ASP.NET Core Minimal APIs
- Blazor Server
- Entity Framework Core
- SQLite
- ASP.NET Core Identity
- JWT Authentication
- MediatR (CQRS)
- FluentValidation
- Bootstrap 

---

## Scenario-Based Testing

### 1-Admin creates a category
-An administrator logs in via POST /forum.web/auth/login and receives a JWT token.

-The admin sends POST /forum.web/categories with a valid name and description.

-The server responds with 201 Created and returns the ID of the new category along with a Location header pointing to the created resource.

### 2-Admin attempts to create a category with an empty name
 -An administrator is logged in and has a valid JWT token.
 
 -The admin sends POST /forum.web/categories where the name field is empty.
 
 -FluentValidation intercepts the request and prevents it from being processed.

 -The server responds with 400 Bad Request and returns a validation error message.

### 3-Regular user attempts to create a category
 -A regular user logs in and receives a JWT token.
 
 -The user sends POST /forum.web/categories.
 
 -The endpoint is protected with Admin role authorization.
 
 -The server responds with 403 Forbidden because the user does not have the required permissions.
   
---

## Features

-User registration and login with JWT authentication

-User profiles where users can view their own threads, posts and comments

-Create discussion threads inside categories

-Create posts inside threads to participate in discussions

-Nested comments allowing replies to other comments

-Soft delete for comments and posts, where deleted content is hidden but kept in the database

-Voting system on posts/comments allowing users to upvote or downvote content

-Filtering and sorting of threads (for example by most active or status)

-Role-based access control (Admin / User) using ASP.NET Identity

-Admin dashboard for managing users and forum categories

-Category management (create, update, delete) by administrators

-Validation of requests using FluentValidation

-CQRS pattern implemented with MediatR

-REST API endpoints built with ASP.NET Core Minimal API

-Blazor frontend communicating with the API via HttpClient

-SQLite database managed with Entity Framework Core

-Seeded test data generated using Bogus

-Smoke tests for Admin and Category endpoints using HTTP request files

Clean Architecture structure separating Domain, Application, Infrastructure, and UI
---

## Project Structure

```
Projekt-Forum/
├── Domain/                         
├── Application/                  
├── Infrastructure/                
├── API                       
├── UI
```
---

## How to Run
### Start the API (backend)
cd Forum.Web
dotnet run
```
The API starts at **https://localhost:7058** .
Swagger UI available at: https://localhost:7058/swagger
```
### Start the UI (frontend)
cd Forum.Ui
dotnet run
```
The Blazor UI starts at **https://localhost:7098**.
```
---
## Demo Accounts

The database is seeded automatically on startup with the following users:

| Username   | Email            | Password    | Role  |
|------------|------------------|-------------|-------|
| admin      | admin@forum.com  | Admin123!   | Admin + User |
| testuser   | test@forum.com   | Test123!    | User  |
| johndoe    | john@forum.com   | John123!    | User  |




