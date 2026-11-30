# .NET Technology 2026 Lab Practicals

Welcome to the **.NET Technology (DNT) Lab Practicals Repository**. This repository contains C# programs, practical implementations, and theoretical explanations for Semester 5 DotNet lab exercises.

---

## 📂 Repository Index & Practical Progress

| Practical No. | Topic / Title | Key Concepts | Documentation |
| :---: | :--- | :--- | :---: |
| **Practical 1** | Student Admission Management Module | Class, Object, Parameterized Constructor, Access Modifiers (`private`, `public`), Encapsulation | [View Practical 1](./PRACTICAL1/README.md) |
| **Practical 2** | Employee Payroll System | Inheritance, Interface, Polymorphism | [View Practical 2](./PRACTICAL2/README.md) |
| **Practical 3** | Expense Tracking Module | Exception Handling (`try-catch-finally`, Custom Exceptions, `throw`) | [View Practical 3](./PRACTICAL3/README.md) |
| **Practical 4** | Online Event Registration Portal | ASP.NET Controls, Tag Helpers, Data Annotation Validations (`[Required]`, `[EmailAddress]`, `[Compare]`, `[Range]`, `[RegularExpression]`) | [View Practical 4](./PRACTICAL4/README.md) |
| **Practical 5** | Academic Calendar & Leave Management Portal | ASP.NET Web Forms (.NET 4.8), Rich Controls (`Calendar`, `GridView`, `DetailsView`, `ListBox`), Session State, Cookies ("Remember Me"), Validation Controls, Master Pages | [View Practical 5](./PRACTICAL5/README.md) |
| **Practical 6** | Product Catalog Application | ASP.NET Core MVC (.NET 9), Controllers, Strongly Typed Models, Razor Views, Custom & Convention Routing | [View Practical 6](./PRACTICAL6/README.md) |
| **Practical 7** | Feedback Management Module | ASP.NET Core MVC (.NET 9), Layouts, Partial Views (`_FeedbackFields`), HTML Helpers (`BeginForm`, `TextBoxFor`), Client & Server Validation | [View Practical 7](./PRACTICAL7/README.md) |
| **Practical 8** | Inventory Management Module | ASP.NET Core MVC (.NET 9), ADO.NET (`SqliteConnection`, `SqliteCommand`, `SqliteDataReader`), Parameterized CRUD Operations | [View Practical 8](./PRACTICAL8/README.md) |
| **Practical 9** | Placement Dashboard | ASP.NET Core MVC (.NET 9), Data Controls, Filtering, Department Analytics, Printable Outcomes Report & CSV Export | [View Practical 9](./PRACTICAL9/README.md) |
| **Practical 10** | Student Management REST API | ASP.NET Core Web API (.NET 9), Custom Middleware, Layered Project Structure, Full REST CRUD (`/api/students`) | [View Practical 10](./PRACTICAL10/README.md) |
| **Practical 11** | Smart Campus Service Portal | Integrated ASP.NET Core MVC + ADO.NET SQLite Database + REST API (`/api/requests`) | [View Practical 11](./PRACTICAL11/README.md) |

---

## 🛠️ Structure & Guidelines

Each practical folder (`PRACTICAL1` through `PRACTICAL11`) contains:
- **Source Code**: C# and ASP.NET source code implementation.
- **`README.md`**: Complete practical objective, theoretical concept breakdown, execution guide, sample output, and Viva Preparation Notes.
- **`*.csproj` / `*.sln`**: Visual Studio and .NET project configuration files.

---

## 💻 Running Practicals Locally

1. Clone the repository:
   ```bash
   git clone https://github.com/RuchitDoshi30/.net-2026.git
   cd .net-2026
   ```
2. Navigate to any practical project folder and run:
   ```bash
   cd PRACTICAL1/Practical_1
   dotnet run
   ```
   or
   ```bash
   cd PRACTICAL2/Practical_2
   dotnet run
   ```
   or
   ```bash
   cd PRACTICAL3/Practical_3
   dotnet run
   ```
   or
   ```bash
   cd PRACTICAL4/Practical_4
   dotnet run
   ```
   or for **Practical 5** (ASP.NET Web Forms):
   - Open `Lab.sln` or `PRACTICAL5/AcademicLeaveManagement/AcademicLeaveManagement.sln` in **Visual Studio 2022** and press **F5** (IIS Express).
