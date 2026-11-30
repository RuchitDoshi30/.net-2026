namespace PlacementDashboard.Models
{
    public class PlacementRecord
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public decimal PackageLpa { get; set; }
        public string Status { get; set; } = "Applied";
        public string UpdatedOn { get; set; } = string.Empty;
    }

    public class DepartmentProgress
    {
        public string Department { get; set; } = string.Empty;
        public int PlacedCount { get; set; }
        public int TotalCount { get; set; }
        public int RatePercent => TotalCount == 0 ? 0 : (int)Math.Round((double)PlacedCount * 100 / TotalCount);
    }

    public class PlacementDashboardViewModel
    {
        public List<PlacementRecord> Records { get; set; } = [];
        public List<DepartmentProgress> DepartmentStats { get; set; } = [];
        public List<string> Departments { get; set; } = [];
        public List<string> Statuses { get; set; } = ["Placed", "Offer Received", "Interviewing", "Applied"];

        public int TotalTracked { get; set; }
        public int SuccessfullyPlaced { get; set; }
        public int OffersInHand { get; set; }
        public decimal AveragePackageLpa { get; set; }
        public int PlacementRatePercent => TotalTracked == 0 ? 0 : (int)Math.Round((double)SuccessfullyPlaced * 100 / TotalTracked);

        public int PlacedCount { get; set; }
        public int OfferCount { get; set; }
        public int InterviewCount { get; set; }
        public int AppliedCount { get; set; }

        public string Search { get; set; } = string.Empty;
        public string SelectedDepartment { get; set; } = "All";
        public string SelectedStatus { get; set; } = "All";
    }
}
