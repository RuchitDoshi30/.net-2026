# Practical 8: Inventory Management Module (ADO.NET & CRUD Operations) 📦

## 📌 Overview
The **Inventory Management Module** (`InventoryManagement` — *stockroom.*) implements full **Create, Read, Update, and Delete (CRUD)** operations using **ADO.NET** (`SqliteConnection`, `SqliteCommand`, `SqliteDataReader`, and parameterized SQL queries) inside an ASP.NET Core MVC web application.

---

## 🎯 Key Concepts & Features
- **ADO.NET Data Access Layer (`Data/InventoryRepository.cs`)**:
  - Executes DDL (`CREATE TABLE IF NOT EXISTS`) and initial seed logic in `InitializeAsync()`.
  - Uses parameterized queries (`cmd.Parameters.AddWithValue(...)`) across `GetAllAsync`, `GetByIdAsync`, `CreateAsync`, `UpdateAsync`, and `DeleteAsync` to prevent SQL injection.
  - Maps database rows to strongly typed `InventoryItem` models via `SqliteDataReader`.
- **Dashboard & Low-Stock Alerts**: Calculates total products, total units, stock valuation, and automatic low-stock alerts (`Quantity <= ReorderLevel`).
- **Full CRUD Workflows**: Dedicated `Index`, `Create`, `Details`, `Edit`, and `Delete` actions with validation and unique SKU duplicate handling.

---

## 🚀 How to Run
```powershell
cd PRACTICAL8/InventoryManagement
dotnet run
```
Open **`http://localhost:5058`** in your browser.
