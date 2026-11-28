using Lab_11.DAL;
using Lab_11.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab_11.Controllers;

public class ServiceRequestController : Controller
{
    private readonly ServiceRequestRepository _repository;

    public ServiceRequestController(ServiceRequestRepository repository)
    {
        _repository = repository;
    }

    public IActionResult Index() => View(_repository.GetAll());

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(ServiceRequest request)
    {
        if (!ModelState.IsValid)
            return View(request);

        _repository.Insert(request);
        TempData["Success"] = "Service request created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult UpdateStatus(int id)
    {
        ViewBag.RequestId = id;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateStatus(int id, string status)
    {
        _repository.UpdateStatus(id, status);
        TempData["Success"] = "Request status updated successfully.";
        return RedirectToAction(nameof(Index));
    }
}
