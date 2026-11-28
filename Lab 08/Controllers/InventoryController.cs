using Microsoft.AspNetCore.Mvc;
using practical_08.Data;
using practical_08.Models;

namespace practical_08.Controllers;

public class InventoryController(InventoryRepository repository) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await repository.GetAllAsync());
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new InventoryItem());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InventoryItem item)
    {
        if (!ModelState.IsValid)
        {
            return View(item);
        }

        await repository.AddAsync(item);
        TempData["StatusMessage"] = "Product added successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await repository.GetByIdAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InventoryItem item)
    {
        if (id != item.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(item);
        }

        if (!await repository.UpdateAsync(item))
        {
            return NotFound();
        }

        TempData["StatusMessage"] = "Product updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await repository.DeleteAsync(id))
        {
            return NotFound();
        }

        TempData["StatusMessage"] = "Product deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
