# Practical 9: Placement Dashboard (Data Controls & Printable Outcomes Report) 📊

## 📌 Overview
The **Placement Dashboard** (`PlacementDashboard` — *launchpad.*) presents graduating cohort placement analytics using structured data grids, department progress breakdowns, hiring pipeline charts, CSV exports, and a print-ready **Placement Outcomes Report** (Crystal Reports style summary & register).

---

## 🎯 Key Concepts & Features
- **ADO.NET Data Repository (`Data/PlacementRepository.cs`)**: Queries `PlacementRecords` from SQLite with dynamic multi-criteria SQL filtering (`Search`, `Department`, `Status`).
- **Interactive Data Controls & Analytics (`Views/Placement/Index.cshtml`)**:
  - Real-time KPI summary cards (`Students Tracked`, `Successfully Placed`, `Offers in Hand`, `Average Package`).
  - Department placement rate bars and Hiring Pipeline visualization.
  - Filterable student placement activity grid.
- **Crystal-Reports-Style Outcomes Report (`Views/Placement/Report.cshtml`)**:
  - Dedicated report sheet with `@media print` styling, `window.print()` PDF export, and CSV download (`/Placement/ExportCsv`).

---

## 🚀 How to Run
```powershell
cd PRACTICAL9/PlacementDashboard
dotnet run
```
Open **`http://localhost:5059`** in your browser.
