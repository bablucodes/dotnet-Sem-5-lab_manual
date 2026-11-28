using Microsoft.AspNetCore.Mvc;
using practical_07.Models;

namespace practical_07.Controllers;

public class FeedbackController : Controller
{
    private static readonly List<Feedback> FeedbackList = new();

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Feedback feedback)
    {
        if (ModelState.IsValid)
        {
            feedback.Id = FeedbackList.Count + 1;
            feedback.SubmittedAt = DateTime.Now;
            FeedbackList.Add(feedback);

            TempData["SuccessMessage"] = "Feedback submitted successfully!";
            return RedirectToAction(nameof(Create));
        }

        return View(feedback);
    }
}
