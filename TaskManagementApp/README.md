# Task Management Application

A Task Management web application built using **ASP.NET Core MVC**, **Entity Framework Core**, and **ASP.NET Core Web API**.  
The project demonstrates a clean layered architecture with both **Razor-based UI** and **RESTful APIs**, sharing the same service layer.

---

## 🚀 Features

### 🔹 MVC (Razor UI)
- Create new tasks
- View all tasks in a tabular format
- Edit existing tasks
- Task status management:
  - Pending
  - In Progress
  - Completed
- Clean and responsive UI using Bootstrap

### 🔹 Web API
- Get all tasks
- Get task by ID
- Create new task
- Update existing task
- API endpoints documented using Swagger

### 🔹 Backend & Architecture
- Service layer used for all business logic
- Controllers remain thin and delegate work to services
- Audit fields handled at backend:
  - CreatedOn
  - CreatedBy
  - UpdatedOn
  - UpdatedBy
- Database schema managed using **Entity Framework Core Migrations**

---

## 🛠️ Tech Stack

- **Backend (MVC & API):** ASP.NET Core
- **ORM:** Entity Framework Core
- **Database:** SQL Server
- **Frontend:** Razor Views, Bootstrap
- **API Documentation:** Swagger (OpenAPI)
- **Language:** C#

---

## 🧩 Project Architecture

