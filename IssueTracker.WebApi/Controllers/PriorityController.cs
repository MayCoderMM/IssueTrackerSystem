using IssueTracker.Database.AppDbContextModels;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PriorityController : ControllerBase
{
    private readonly AppDbContext _db;

    public PriorityController()
    {
        _db = new AppDbContext();
    }

    [HttpGet]
    public IActionResult GetPriorities()
    {
        var data = _db.Priorities.ToList();

        return Ok(data);
    }

    [HttpGet("{id}")]
    public IActionResult GetPriority(int id)
    {
        var priority = _db.Priorities.FirstOrDefault(x => x.PriorityId == id);

        if (priority is null)
        {
            return NotFound("Priority not found!");
        }
        return Ok(priority);
    }

}
