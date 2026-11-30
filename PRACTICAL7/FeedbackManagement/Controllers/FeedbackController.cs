using System.Diagnostics;
using FeedbackManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackManagement.Controllers
{
    public class FeedbackController : Controller
    {
        private static readonly List<Feedback> SubmittedEntries =
        [
            new Feedback
            {
                Name = "Aarav Patel",
                Email = "aarav.patel@campus.edu",
                Category = "Lab Infrastructure",
                Rating = 5,
                Comments = "Well-maintained workstations and responsive Visual Studio setup.",
                SubmittedAt = DateTime.Now.AddDays(-2)
            },
            new Feedback
            {
                Name = "Diya Mehta",
                Email = "diya.mehta@campus.edu",
                Category = "Course Content",
                Rating = 4,
                Comments = "MVC routing and validation exercises are structured clearly.",
                SubmittedAt = DateTime.Now.AddDays(-1)
            }
        ];

        private static readonly object EntriesLock = new();

        [HttpGet]
        public IActionResult Index()
        {
            lock (EntriesLock)
            {
                ViewBag.RecentCount = SubmittedEntries.Count;
                ViewBag.AverageRating = SubmittedEntries.Average(f => f.Rating ?? 0);
            }
            return View(new Feedback());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(Feedback feedback)
        {
            if (ModelState.IsValid)
            {
                feedback.SubmittedAt = DateTime.Now;
                lock (EntriesLock)
                {
                    SubmittedEntries.Insert(0, feedback);
                }
                ViewBag.Message = "Thank you! Your feedback was submitted successfully.";
                return View("Success", feedback);
            }

            lock (EntriesLock)
            {
                ViewBag.RecentCount = SubmittedEntries.Count;
                ViewBag.AverageRating = SubmittedEntries.Average(f => f.Rating ?? 0);
            }
            return View(feedback);
        }

        [HttpGet]
        public IActionResult History()
        {
            List<Feedback> list;
            lock (EntriesLock)
            {
                list = SubmittedEntries.ToList();
            }
            return View(list);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            ViewBag.RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            return View();
        }
    }
}
