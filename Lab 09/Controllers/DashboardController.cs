using Microsoft.AspNetCore.Mvc;
using PlacementDashboard.Data;
using PlacementDashboard.Models;

namespace PlacementDashboard.Controllers;

public sealed class DashboardController(StudentDataAccess dataAccess) : Controller
{
    [HttpGet]
    public IActionResult Index(string? company)
    {
        var allStudents = dataAccess.GetAllStudents();
        var selectedCompany = company?.Trim() ?? string.Empty;
        var companies = allStudents
            .Where(item => !string.IsNullOrWhiteSpace(item.CompanyName))
            .Select(item => item.CompanyName!)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(item => item)
            .ToList();

        var filteredStudents = allStudents.AsEnumerable();
        if (selectedCompany == "__NOT_PLACED__")
        {
            filteredStudents = filteredStudents.Where(item => item.PlacementStatus == "Not Placed");
        }
        else if (!string.IsNullOrEmpty(selectedCompany))
        {
            filteredStudents = filteredStudents.Where(item =>
                string.Equals(item.CompanyName, selectedCompany, StringComparison.OrdinalIgnoreCase));
        }

        var filteredList = filteredStudents.ToList();
        var total = allStudents.Count;
        var placed = allStudents.Count(item => item.PlacementStatus == "Placed");
        var percentage = total == 0 ? 0 : placed * 100d / total;

        var model = new PlacementDashboardViewModel
        {
            Students = filteredList,
            Companies = companies,
            SelectedCompany = selectedCompany,
            TotalStudents = total,
            PlacedStudents = placed,
            UnplacedStudents = total - placed,
            PlacementPercentage = percentage
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Report(string? company)
    {
        var model = BuildReportModel(company);
        return View(model);
    }

    private PlacementDashboardViewModel BuildReportModel(string? company)
    {
        var allStudents = dataAccess.GetAllStudents();
        var selected = company?.Trim() ?? string.Empty;
        var filtered = allStudents.AsEnumerable();

        if (selected == "__NOT_PLACED__")
            filtered = filtered.Where(item => item.PlacementStatus == "Not Placed");
        else if (!string.IsNullOrEmpty(selected))
            filtered = filtered.Where(item => item.CompanyName == selected);

        var students = filtered.ToList();
        var placed = allStudents.Count(item => item.PlacementStatus == "Placed");
        var total = allStudents.Count;

        return new PlacementDashboardViewModel
        {
            Students = students,
            SelectedCompany = selected,
            TotalStudents = total,
            PlacedStudents = placed,
            UnplacedStudents = total - placed,
            PlacementPercentage = total == 0 ? 0 : placed * 100d / total
        };
    }
}
