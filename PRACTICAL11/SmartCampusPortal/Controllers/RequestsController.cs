using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.Data;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Controllers
{
    public class RequestsController : Controller
    {
        private readonly ServiceRequestRepository _repository;

        public RequestsController(ServiceRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index(string? search, string? status)
        {
            var list = await _repository.GetAllAsync(search, status);
            ViewBag.Search = search ?? string.Empty;
            ViewBag.Status = string.IsNullOrWhiteSpace(status) ? "All" : status;
            return View(list);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new ServiceRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequest model)
        {
            if (!ModelState.IsValid) return View(model);

            var id = await _repository.CreateAsync(model);
            TempData["Banner"] = "Your service request was submitted.";
            return RedirectToAction(nameof(Details), new { id });
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            await _repository.UpdateStatusAsync(id, status);
            TempData["Banner"] = $"Request status updated to {status}.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
