# Customer Support Ticket System

A comprehensive customer support management system featuring a desktop application (WinForms) for users and admins, communicating with an ASP.NET Core Web API backend.

## Tech Stack

### Backend
- **Framework**: [.NET 10.0 (ASP.NET Core Minimal APIs)](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis)
- **Database**: SQL Server
- **ORM**: Entity Framework Core
- **Authentication**: JWT Bearer Tokens
- **Documentation**: Swagger/OpenAPI

### Frontend
- **Framework**: .NET 10.0 Windows Forms (WinForms)
- **Communication**: [RestSharp](https://restsharp.dev/) & [Newtonsoft.Json](https://www.newtonsoft.com/json)

---

## Getting Started

### Prerequisites
- [Visual Studio 2022](https://visualstudio.microsoft.com/vs/) with .NET 10 SDK and "Desktop development with .NET" workload.
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or Developer edition).

### 1. Database Setup
1. Open SQL Server Management Studio (SSMS).
2. Execute the script located at `Database/schema.sql`. This will create the `Customer_Support` database and the necessary tables (`Users`, `Tickets`, `Comments`).
3. The script also populates initial test users:
   - **Admin**: `admin` / `admin123`
   - **User**: `user1` / `user123`

### 2. Backend Configuration
1. Navigate to `Backend/SupportSystem.API`.
2. Open `appsettings.json` and update the `DefaultConnection` string to point to your SQL Server instance if it differs from the default (`DESKTOP-K5E10JJ`).
3. Run the API project. By default, it runs on `http://localhost:5097`.

### 3. Frontend Setup
1. Navigate to `Desktop/SupportSystem.Desktop`.
2. Open the solution or project in Visual Studio.
3. Ensure the `ApiService` base URL in `Forms/LoginForm.cs` matches your running API URL (default is `http://localhost:5097`).
4. Build and run the desktop application.

---

## Design Decisions & Assumptions

- **Minimal APIs**: The backend uses ASP.NET Core Minimal APIs for a lightweight and performant architecture.
- **JWT Authentication**: Secure stateless authentication is implemented using JWT. The token is stored in memory within the desktop application's service layer.
- **Role-Based Access**: The system differentiates between `User` and `Admin` roles. Admins can assign tickets and view internal comments, while users can only see their own tickets and public comments.
- **SQL Server**: Chosen for robust data management and native integration with EF Core.
- **WinForms**: Used for the desktop application to provide a familiar Windows-native experience.

---

## Project Structure
- `Backend/`: ASP.NET Core Web API project.
- `Database/`: SQL schema and initial data scripts.
- `Desktop/`: WinForms desktop application project.
- `CustomerSupport.slnx`: New Visual Studio solution file format.
