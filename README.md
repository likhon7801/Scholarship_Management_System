# Scholarship Hub

A web application where organisations and universities publish scholarship offers
and review student applications. Built with ASP.NET MVC 5 (.NET Framework),
Entity Framework 6 (database first) and SQL Server.

## Features

- Account registration and login for organisations and universities
- Role-based access: each role only sees its own pages and data
- Organisations: create, edit, view and delete scholarship offers
- Organisations: review student applications, approve (uses a seat) or reject
- Organisations: send, receive, reply to and delete messages
- Organisations: edit profile, address, attachments and change password
- Universities: dashboard and scholarship offer posting
- Server-side and client-side form validation (Data Annotations + jQuery Validation)
- File upload checks (PDF/Word only, max 5 MB)
- Responsive Bootstrap 5 interface

The student side (registration and applying) is not built yet.

## Tech Stack

- C#, ASP.NET MVC 5 (.NET Framework 4.5)
- Entity Framework 6 (database first, EDMX)
- Microsoft SQL Server
- Razor views, Bootstrap 5, jQuery Validation

## Architecture

Controllers call repositories (generic `Repository<T>` plus specific repositories)
through interfaces. Validation rules live in `Models/ModelValidation.cs`.

- `Controllers` - request handling
- `Models` - EF entities and validation metadata
- `Repository` / `Interfaces` - data access
- `Filters` - role-based authorization
- `Views` - Razor pages and shared layouts

## How to Run

1. Clone the repository and open `ScholarshipHubSln.sln` in Visual Studio.
2. In SQL Server, run `Database/ScholarshipHub.sql` to create the database and tables.
3. In `ScholarshipHub/Web.config`, set the `data source` in the `ScholarshipHubDataContext`
   connection string to your SQL Server instance.
4. Restore NuGet packages (Visual Studio does this on build) and press F5.
5. Register an organisation from the login page, then log in.

An internet connection is needed because Bootstrap and jQuery load from a CDN.

## Notes

- Passwords are stored as plain text in this academic project. A production
  version should hash them (for example with PBKDF2 or bcrypt).

## Author

Md. Likhon Sarker
- GitHub: [likhon7801](https://github.com/likhon7801)
- LinkedIn: [Likhon Sarker](https://www.linkedin.com/in/likhon-sarker-8ab073199)
