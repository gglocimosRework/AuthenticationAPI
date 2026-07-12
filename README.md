# Authentication & Products API 🚀

A RESTful API built with **C#** and **ASP.NET Core** that implements a complete product catalog management system (Product CRUD) secured by professional JWT token-based authentication using **Auth0**.

The project stores information locally in a **SQLite** database, efficiently managed through **Entity Framework Core**.

---

## Technologies & Tools Used

* **Language:** C#
* **Framework:** ASP.NET Core (Minimal APIs)
* **Database:** SQLite
* **ORM:** Entity Framework Core (EF Core)
* **Security & Authentication:** Auth0 (Using JWT Bearer Tokens)
* **Testing Tool:** VS Code REST Client Extension (`.http` files)

---

## Security Structure & Endpoints

The API is designed to separate public scopes (allowing customers to browse the catalog) from protected scopes 
(exclusive to administrators managing the products). 


### Catalog Endpoints

| Method | Endpoint | Description | Requires Authentication? |
| :--- | :--- | :--- | :--- |
| **GET** | `/api/products` | Lists all active products in the catalog | **No** (Public) |
| **POST** | `/api/products` | Registers a new product in the system | **Yes** (Auth0 Token) |
| **PUT** | `/api/products/{id}` | Updates data for an existing product | **Yes** (Auth0 Token) |
| **DELETE** | `/api/products/{id}` | Permanently removes a product from the database | **Yes** (Auth0 Token) |

---

## How to Run the Project Locally

### 1. Prerequisites
* The [.NET SDK](https://dotnet.microsoft.com/download) installed on your machine.
* An active [Auth0](https://auth0.com/) account to retrieve your *Domain* and *Audience*.

### 2. Initial Setup
Clone the repository to your local machine and navigate to the root folder:
```bash
git clone [https://github.com/gglocimosRework/AuthenticationAPI.git](https://github.com/gglocimosRework/AuthenticationAPI.git)
cd AuthenticationAPI

Create and configure an appsettings.Development.json file in the root directory with your Auth0 credentials:
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "Auth0": {
    "Domain": "your-auth0-domain.auth0.com",
    "Audience": "https://your-api-audience"
  }
}
---

3. Running Migrations & Executing the App
To initialize the local SQLite database (app.db) and start the application, run the following commands in your terminal:

```bash
dotnet ef database update
dotnet run

---

### Testing the API
 Endpoints can be easily tested and validated directly within VS Code using the integrated test file included in this project: AuthenticationAPI.http.

 When testing protected routes (POST, PUT, DELETE), make sure to generate a JWT Token from your Auth0 dashboard and include it in the request Authorization header:

### HTTP
Authorization: Bearer YOUR_JWT_TOKEN_HERE
