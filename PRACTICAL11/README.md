# Practical 11: Smart Campus Service Portal (MVC + Database + API) 🏫

## 📌 Overview
The **Smart Campus Service Portal** (`SmartCampusPortal` — *CampusConnect*) integrates **ASP.NET Core MVC**, **ADO.NET SQLite persistence**, and **RESTful API endpoints** into a unified campus service desk portal.

---

## 🎯 Key Concepts & Features
- **MVC Portal (`Controllers/HomeController.cs`, `RequestsController.cs`)**:
  - `Home/Index`: Overview KPIs (`All requests`, `Awaiting action`, `In progress`, `Resolved`) and recent requests.
  - `Requests/Index`: Searchable and status-filterable service request list.
  - `Requests/Create`: Multi-field request submission form with Data Annotation validation.
  - `Requests/Details`: Full request view with activity timeline and status update workflow.
- **ADO.NET Database Layer (`Data/ServiceRequestRepository.cs`)**: Persists `ServiceRequests` in SQLite using parameterized `SqliteCommand` queries.
- **Integrated REST API (`Controllers/RequestsApiController.cs`)**: Exposes `GET /api/requests`, `GET /api/requests/{id}`, `POST /api/requests`, `PATCH /api/requests/{id}/status`, and `DELETE /api/requests/{id}` via `app.MapControllers()`.

---

## 🚀 How to Run
```powershell
cd PRACTICAL11/SmartCampusPortal
dotnet run
```
Open **`http://localhost:5081`** in your browser.
