using System.Diagnostics;
using InventoryManagement.Data;
using InventoryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace InventoryManagement.Controllers
{
    public class InventoryController : Controller
    {
        private readonly InventoryRepository _repository;

        public InventoryController(InventoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var items = await _repository.GetAllAsync(search);
            ViewBag.Search = search ?? string.Empty;
            ViewBag.TotalItems = items.Count;
            ViewBag.TotalUnits = items.Sum(i => i.Quantity);
            ViewBag.TotalValue = items.Sum(i => i.StockValue);
            ViewBag.LowStockCount = items.Count(i => i.IsLowStock);
            return View(items);
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new InventoryItem { ReorderLevel = 10 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InventoryItem item)
        {
            if (!ModelState.IsValid) return View(item);

            try
            {
                var newId = await _repository.CreateAsync(item);
                TempData["Banner"] = $"{item.ProductName} was added to inventory.";
                return RedirectToAction(nameof(Details), new { id = newId });
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                ModelState.AddModelError(nameof(item.Sku), "An item with this SKU already exists.");
                return View(item);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, InventoryItem item)
        {
            if (id != item.Id) return BadRequest();
            if (!ModelState.IsValid) return View(item);

            try
            {
                await _repository.UpdateAsync(item);
                TempData["Banner"] = $"{item.ProductName} was updated.";
                return RedirectToAction(nameof(Details), new { id = item.Id });
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                ModelState.AddModelError(nameof(item.Sku), "Another item already uses this SKU.");
                return View(item);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.DeleteAsync(id);
            TempData["Banner"] = "Item removed from inventory.";
            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            ViewBag.RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            return View();
        }
    }
}
