# Practical 6: Product Catalog Application (ASP.NET Core MVC) 📦

## 📌 Overview
The **Product Catalog Application** (`ProductCatalog`) demonstrates the **ASP.NET Core MVC Architecture (.NET 9)** using clean separation of concerns across **Models**, **Views**, **Controllers**, and **Convention & Custom Routing**.

---

## 🎯 Key Concepts & Features
- **Model (`Models/Product.cs`)**: Strongly typed product entity with ID, SKU, Name, Category, Price, Stock Count, Rating, and Description.
- **Controllers (`Controllers/ProductController.cs`, `HomeController.cs`)**:
  - `Dashboard()`: Computes summary KPIs (`TotalProducts`, `Categories`, `TotalStock`, `AveragePrice`) and passes featured products to the Dashboard view.
  - `Index(string? category, string? search)`: Filters catalog items by category and search query.
  - `Details(int id)`: Displays full specifications for the routed product ID or returns `NotFound()` when invalid.
- **Views (`Views/Product/`)**: Strongly typed Razor views (`Dashboard.cshtml`, `Index.cshtml`, `Details.cshtml`) sharing a unified `_Layout.cshtml`.
- **Routing (`Program.cs`)**: Configured with both a custom named route (`catalog/{action=Index}/{id?}`) and the default MVC route (`{controller=Product}/{action=Dashboard}/{id?}`).

---

## 📁 Project Structure
```text
PRACTICAL6/
├── ProductCatalog/
│   ├── Controllers/
│   │   ├── HomeController.cs
│   │   └── ProductController.cs
│   ├── Models/
│   │   ├── ErrorViewModel.cs
│   │   └── Product.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── Views/
│   │   ├── Product/
│   │   │   ├── Dashboard.cshtml
│   │   │   ├── Details.cshtml
│   │   │   └── Index.cshtml
│   │   ├── Shared/
│   │   │   ├── Error.cshtml
│   │   │   └── _Layout.cshtml
│   │   ├── _ViewImports.cshtml
│   │   └── _ViewStart.cshtml
│   ├── wwwroot/css/site.css
│   ├── Program.cs
│   └── ProductCatalog.csproj
└── README.md
```

---

## 🚀 How to Run
```powershell
cd PRACTICAL6/ProductCatalog
dotnet run
```
Open **`http://localhost:5056`** in your browser.

---

## 📚 Practical Viva & Technical Q&A Notes
1. **What is MVC Architecture in ASP.NET Core?**
   - **Model** represents domain data and business state, **View** renders the UI using Razor syntax, and **Controller** handles incoming HTTP requests, interacts with models, and returns views or results.
2. **How does Routing work in ASP.NET Core MVC?**
   - `app.MapControllerRoute(...)` maps URL segments `{controller}/{action}/{id?}` to controller classes and action methods. Custom routes can define custom prefixes such as `catalog/{action=Index}/{id?}`.
3. **What is the difference between `ViewBag` and strongly typed `@model`?**
   - `@model` provides compile-time type checking and IntelliSense in Razor views, whereas `ViewBag` is a `dynamic` wrapper over `ViewData` suited for lightweight auxiliary metadata like page filters or totals.
