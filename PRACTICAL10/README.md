# Practical 10: Student Management REST API (ASP.NET Core, Middleware & Project Structure) 🎓

## 📌 Overview
The **Student Management REST API** (`StudentManagementApi` — *campus.*) demonstrates a clean **ASP.NET Core Web API (.NET 9)** project structure featuring custom middleware (`RequestLoggingMiddleware` & `ExceptionHandlingMiddleware`), RESTful CRUD endpoints (`/api/students`), ADO.NET persistence, and an interactive Single-Page Directory client.

---

## 🎯 Key Concepts & Features
- **Custom Middleware (`Middleware/`)**:
  - `RequestLoggingMiddleware`: Logs HTTP method, route, response status, and adds `X-Response-Time-Ms` response timing header.
  - `ExceptionHandlingMiddleware`: Global JSON error handler returning consistent HTTP 500 JSON responses.
- **REST API Controller (`Controllers/StudentsController.cs`)**:
  - `GET /api/students` (with optional `?search=` filter)
  - `GET /api/students/{id}`
  - `POST /api/students`
  - `PUT /api/students/{id}`
  - `DELETE /api/students/{id}`
- **Layered Project Structure**: `Controllers/`, `Models/`, `Data/`, `Middleware/`, and `wwwroot/`.

---

## 🚀 How to Run
```powershell
cd PRACTICAL10/StudentManagementApi
dotnet run
```
Open **`http://localhost:5080`** in your browser.
