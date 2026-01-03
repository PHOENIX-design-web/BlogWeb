# BlogWeb 

## Overview

**BlogWeb Core Project** is a professional **ASP.NET Core MVC** web application developed to demonstrate a modern, scalable **blog management system**. The project follows clean architecture principles and showcases practical usage of **ASP.NET Core**, **Entity Framework Core**, and MVC design patterns.


---

## Key Features

* Create, read, update, and delete (CRUD) blog posts
* Blog categories management
* User-friendly blog listing and detail views
* MVC-based architecture with separation of concerns
* Strongly-typed Razor Views
* Server-side validation and model binding
* Responsive UI design

---

## Technology Stack

* **Framework:** ASP.NET Core MVC
* **Language:** C#
* **Frontend:** Razor Pages, HTML5, CSS3, Bootstrap
* **Backend:** ASP.NET Core Controllers & Models
* **ORM:** Entity Framework Core
* **Database:** SQL Server
* **IDE:** Visual Studio

---

## Project Structure

```
BlogWeb Core Project/
│
├── BlogWeb/                     # Main ASP.NET Core Web Application
│   ├── Controllers/             # Handles HTTP requests
│   ├── Models/                  # Domain & View Models
│   ├── Views/                   # Razor UI Views
│   ├── wwwroot/                 # Static files (CSS, JS, Images)
│   ├── appsettings.json         # Application configuration
│   └── Program.cs
│
└── BlogWeb Core Project.sln      # Solution File
```

---

## Screenshots (Application Walkthrough)

The following screenshots are recommended to effectively demonstrate the application during interviews.

### 1. Blog Home Page

Displays the list of published blog posts.

![Blog Home](screenshots/01-home-page.png)

---

### 2. Blog Details Page

Shows full blog content with title and description.

![Blog Details](screenshots/02-blog-details.png)

---

### 3. Create New Blog Post

Demonstrates form handling, model binding, and validation.

![Add Blog](screenshots/03-add-blog.png)

---

### 4. Manage Blogs / Categories

Shows administrative CRUD functionality.

![Manage Blogs](screenshots/04-manage-blogs.png)

---

### 5. Project Architecture

Highlights clean project structure and MVC separation.

![Project Structure](screenshots/05-project-structure.png)

---

## Installation & Setup

### Prerequisites

* Visual Studio 2022 or later
* .NET 6 / .NET 7 SDK
* SQL Server or SQL Server Express

### Steps

1. **Clone the repository**

   ```bash
   git clone https://github.com/your-username/BlogWeb-Core-Project.git
   ```

2. **Open the solution**

   * Open `BlogWeb Core Project.sln` in Visual Studio

3. **Restore dependencies**

   * NuGet packages restore automatically

4. **Configure database connection**

   * Update connection string in `appsettings.json`

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "YOUR_SQL_SERVER_CONNECTION_STRING"
   }
   ```

5. **Apply migrations (if enabled)**

   ```bash
   Add-Migration InitialCreate
   Update-Database
   ```

6. **Run the application**

   ```bash
   dotnet run
   ```

## License

This project is intended for **educational, learning, and interview demonstration purposes**.
