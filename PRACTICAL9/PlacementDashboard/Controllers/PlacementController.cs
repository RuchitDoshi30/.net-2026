using System.Diagnostics;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using PlacementDashboard.Data;
using PlacementDashboard.Models;

namespace PlacementDashboard.Controllers
{
    public class PlacementController : Controller
    {
        private readonly PlacementRepository _repository;

        public PlacementController(PlacementRepository repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index(string? search, string? department, string? status)
        {
            var vm = await BuildViewModelAsync(search, department, status);
            return View(vm);
        }

        public async Task<IActionResult> Report(string? department, string? status)
        {
            var vm = await BuildViewModelAsync(null, department, status);
            return View(vm);
        }

        public async Task<IActionResult> ExportCsv(string? department, string? status)
        {
            var records = await _repository.GetAllAsync(null, department, status);
            var sb = new StringBuilder();
            sb.AppendLine("StudentId,StudentName,Department,Company,Role,PackageLPA,Status,UpdatedOn");
            foreach (var r in records)
            {
                sb.AppendLine($"\"{r.StudentId}\",\"{r.StudentName}\",\"{r.Department}\",\"{r.Company}\",\"{r.Role}\",{r.PackageLpa:0.00},\"{r.Status}\",\"{r.UpdatedOn}\"");
            }
            return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", "placement_outcomes_report.csv");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            ViewBag.RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            return View();
        }

        private async Task<PlacementDashboardViewModel> BuildViewModelAsync(string? search, string? department, string? status)
        {
            var all = await _repository.GetAllAsync();
            var filtered = await _repository.GetAllAsync(search, department, status);

            var deptStats = all
                .GroupBy(r => r.Department)
                .OrderBy(g => g.Key)
                .Select(g => new DepartmentProgress
                {
                    Department = g.Key,
                    TotalCount = g.Count(),
                    PlacedCount = g.Count(x => x.Status == "Placed")
                })
                .ToList();

            var placedRecords = all.Where(r => r.Status == "Placed").ToList();

            return new PlacementDashboardViewModel
            {
                Records = filtered,
                DepartmentStats = deptStats,
                Departments = all.Select(r => r.Department).Distinct().OrderBy(d => d).ToList(),
                TotalTracked = all.Count,
                SuccessfullyPlaced = placedRecords.Count,
                OffersInHand = all.Count(r => r.Status == "Placed" || r.Status == "Offer Received"),
                AveragePackageLpa = placedRecords.Count > 0 ? Math.Round(placedRecords.Average(r => r.PackageLpa), 1) : 0m,
                PlacedCount = all.Count(r => r.Status == "Placed"),
                OfferCount = all.Count(r => r.Status == "Offer Received"),
                InterviewCount = all.Count(r => r.Status == "Interviewing"),
                AppliedCount = all.Count(r => r.Status == "Applied"),
                Search = search ?? string.Empty,
                SelectedDepartment = string.IsNullOrWhiteSpace(department) ? "All" : department,
                SelectedStatus = string.IsNullOrWhiteSpace(status) ? "All" : status
            };
        }
    }
}
