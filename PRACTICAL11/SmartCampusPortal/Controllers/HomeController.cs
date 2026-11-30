using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.Data;

namespace SmartCampusPortal.Controllers
{
    public class HomeController : Controller
    {
        private readonly ServiceRequestRepository _repository;

        public HomeController(ServiceRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index()
        {
            var all = await _repository.GetAllAsync();
            ViewBag.TotalCount = all.Count;
            ViewBag.AwaitingCount = all.Count(r => r.Status == "Submitted");
            ViewBag.InProgressCount = all.Count(r => r.Status == "In Progress");
            ViewBag.ResolvedCount = all.Count(r => r.Status == "Resolved");
            return View(all.Take(4).ToList());
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            ViewBag.RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            return View();
        }
    }
}
