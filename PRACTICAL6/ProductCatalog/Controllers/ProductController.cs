using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Models;

namespace ProductCatalog.Controllers
{
    public class ProductController : Controller
    {
        private static readonly List<Product> SampleProducts =
        [
            new Product
            {
                ProductId = 1,
                Sku = "ACC-101",
                ProductName = "Wireless Ergonomic Mouse",
                Price = 1499.00m,
                Category = "Accessories",
                Description = "Dual-mode Bluetooth & 2.4GHz silent wireless mouse with 4000 DPI precision sensor and rechargeable battery.",
                StockCount = 34,
                Rating = 4.7
            },
            new Product
            {
                ProductId = 2,
                Sku = "ACC-102",
                ProductName = "Mechanical Tactile Keyboard",
                Price = 3899.00m,
                Category = "Accessories",
                Description = "Compact 75% hot-swappable mechanical keyboard with white backlighting and anodized aluminum frame.",
                StockCount = 18,
                Rating = 4.8
            },
            new Product
            {
                ProductId = 3,
                Sku = "DSP-201",
                ProductName = "27-Inch QHD IPS Monitor",
                Price = 18499.00m,
                Category = "Displays",
                Description = "2560x1440 QHD anti-glare IPS display with 100Hz refresh rate, USB-C 65W power delivery, and ultra-thin bezels.",
                StockCount = 9,
                Rating = 4.9
            },
            new Product
            {
                ProductId = 4,
                Sku = "CON-301",
                ProductName = "7-in-1 USB-C Pro Hub",
                Price = 2199.00m,
                Category = "Connectivity",
                Description = "Aluminum multi-port adapter featuring 4K HDMI, Gigabit Ethernet, 100W PD passthrough, and SD/TF card slots.",
                StockCount = 42,
                Rating = 4.6
            },
            new Product
            {
                ProductId = 5,
                Sku = "AUD-401",
                ProductName = "Studio Reference In-Ear Monitors",
                Price = 2799.00m,
                Category = "Audio",
                Description = "Balanced-armature + dynamic driver wired IEMs engineered for crisp vocal clarity and studio monitoring.",
                StockCount = 25,
                Rating = 4.5
            },
            new Product
            {
                ProductId = 6,
                Sku = "FUR-501",
                ProductName = "Aluminum Laptop Riser Stand",
                Price = 1699.00m,
                Category = "Workspace",
                Description = "Foldable ventilated aluminum stand with 6 ergonomic height angles for 11-inch to 17-inch laptops.",
                StockCount = 29,
                Rating = 4.7
            }
        ];

        public IActionResult Dashboard()
        {
            ViewBag.TotalProducts = SampleProducts.Count;
            ViewBag.Categories = SampleProducts.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
            ViewBag.AveragePrice = SampleProducts.Average(p => p.Price);
            ViewBag.TotalStock = SampleProducts.Sum(p => p.StockCount);
            return View(SampleProducts.Take(3).ToList());
        }

        public IActionResult Index(string? category, string? search)
        {
            var query = SampleProducts.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(category) && !category.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p =>
                    p.ProductName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    p.Sku.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    p.Category.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            ViewBag.SelectedCategory = string.IsNullOrWhiteSpace(category) ? "All" : category;
            ViewBag.SearchQuery = search ?? string.Empty;
            ViewBag.Categories = SampleProducts.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();

            return View(query.ToList());
        }

        public IActionResult Details(int id)
        {
            var product = SampleProducts.FirstOrDefault(p => p.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}
