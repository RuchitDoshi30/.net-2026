# Practical 7: Feedback Management Module (MVC Layout, Partial View & Validation) 💬

## 📌 Overview
The **Feedback Management Module** (`FeedbackManagement`) demonstrates **ASP.NET Core MVC Layouts**, **Strongly Typed Partial Views**, **HTML Helpers**, and **Client/Server Data Annotation Validation**.

---

## 🎯 Key Concepts & Features
- **MVC Layout (`Views/Shared/_Layout.cshtml`)**: Centralized navigation header, `@RenderBody()`, and `@RenderSectionAsync("Scripts", required: false)` for per-page validation scripts.
- **Partial View (`Views/Feedback/_FeedbackFields.cshtml`)**: Reusable strongly typed form fields rendered via `@await Html.PartialAsync("_FeedbackFields", Model)`.
- **HTML Helpers**: `@Html.BeginForm`, `@Html.AntiForgeryToken()`, `@Html.ValidationSummary`, `@Html.LabelFor`, `@Html.TextBoxFor`, `@Html.DropDownListFor`, `@Html.TextAreaFor`, `@Html.ValidationMessageFor`, and `@Html.ActionLink`.
- **Multi-Layer Validation (`Models/Feedback.cs`)**: Data Annotations (`[Required]`, `[StringLength]`, `[EmailAddress]`, `[Range(1, 5)]`) enforced both client-side (jQuery Unobtrusive Validation) and server-side (`ModelState.IsValid`).

---

## 📁 Project Structure
```text
PRACTICAL7/
├── FeedbackManagement/
│   ├── Controllers/FeedbackController.cs
│   ├── Models/Feedback.cs
│   ├── Properties/launchSettings.json
│   ├── Views/
│   │   ├── Feedback/
│   │   │   ├── Error.cshtml
│   │   │   ├── History.cshtml
│   │   │   ├── Index.cshtml
│   │   │   ├── Success.cshtml
│   │   │   └── _FeedbackFields.cshtml
│   │   ├── Shared/_Layout.cshtml
│   │   ├── _ViewImports.cshtml
│   │   └── _ViewStart.cshtml
│   ├── wwwroot/
│   │   ├── css/site.css
│   │   └── lib/
│   ├── FeedbackManagement.csproj
│   └── Program.cs
└── README.md
```

---

## 🚀 How to Run
```powershell
cd PRACTICAL7/FeedbackManagement
dotnet run
```
Open **`http://localhost:5057`** in your browser.
