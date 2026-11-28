using Lab_11.DAL;
using Lab_11.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab_11.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceApiController : ControllerBase
{
    private readonly ServiceRequestRepository _repository;

    public ServiceApiController(ServiceRequestRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult GetRequests() => Ok(_repository.GetAll());

    [HttpPost]
    public IActionResult CreateRequest(ServiceRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        _repository.Insert(request);
        return Ok(new { message = "Service request created successfully" });
    }

    [HttpPut("UpdateStatus/{id:int}")]
    public IActionResult UpdateStatus(int id, [FromBody] string status)
    {
        _repository.UpdateStatus(id, status);
        return Ok(new { message = "Status updated successfully" });
    }
}
