# Football Club Management System

**Faculty Number:** 2301321062 Ivan Iliev

**Football Club Management System** is a web-based application designed to manage football teams, players, and matches. The system consists of two main components:

- **Back-end:** ASP.NET Core Web API following the REST architecture, secured with JWT tokens.
- **Front-end:** ASP.NET Core MVC client that consumes the API via `HttpClientFactory` and provides a user-friendly interface.

The system supports full CRUD functionality, multi-criteria search, pagination, sorting, and user access protection through registration and login. Data is stored in a SQL Server relational database with three connected tables: `Teams`, `Players`, and `Matches`.

## Key Features

- CRUD operations for players, teams, and matches.
- Multi-criteria search (e.g., player name and position, match stadium and goals).
- Pagination and sorting of lists.
- Input validation on both front-end and back-end.
- JWT-based authentication and protection of API and UI.
- Clean, intuitive, and well-structured user interface.

## Technologies Used

- .NET 8
- ASP.NET Core Web API (REST)
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- JWT Authentication
- Bootstrap (for styling)

---

## Getting Started

### 1. Clone the repository

bash
git clone https://github.com/your-username/course-work/implementations/football-club-management-system.git
cd football-club-management-system

### 2. Set up the database

- Ensure you have SQL Server installed.
- Configure your connection string in the appsettings.json of the Web API project:

"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=FootballClubDb;Trusted_Connection=True;"
}

### 3. Run the migrations
- Open a terminal in the Web API project directory and run:
- dotnet ef database update

### 4. Run the Api
### 5.Run the MVC Client
