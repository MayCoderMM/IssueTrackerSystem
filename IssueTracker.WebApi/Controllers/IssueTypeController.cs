using IssueTracker.Database.AppDbContextModels;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]

public class IssueTypeController : ControllerBase
{
    private readonly AppDbContext _db;

    public IssueTypeController()
    {
        _db = new AppDbContext();
    }

    [HttpGet]
    public IActionResult GetIssueTypes()
    {
        var data = _db.IssueTypes.ToList();

        return Ok(data);
    }

    [HttpGet("{id}")]
    public IActionResult GetIssueType(int id)
    {
        var issueType = _db.IssueTypes.FirstOrDefault(x => x.IssueTypeId == id);

        if (issueType is null)
        {
            return NotFound("Issue Type not found!");
        }
        return Ok(issueType);
    }
}
