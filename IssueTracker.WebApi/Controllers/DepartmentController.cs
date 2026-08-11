using IssueTracker.Database.AppDbContextModels;
using IssueTracker.Domain.Models;
using IssueTracker.WebApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]

public class DepartmentController : ControllerBase
{
    private readonly AppDbContext _db;

    public DepartmentController()
    {
        _db = new AppDbContext();
    }


    [HttpGet]
    public IActionResult GetDepartments()
    {
        var data = _db.Departments.ToList();

        return Ok(data);
    }

    [HttpGet("{id}")]
    public IActionResult GetDepartment(int id)
    {
        var department = _db.Departments.FirstOrDefault(x => x.DepartmentId == id);

        if (department is null)
        {
            return NotFound("Department not exist!");
        }
        return Ok(department);
    }

    [HttpPost]
    public IActionResult CreateDepartment([FromBody] DepartmentCreateRequestModel requestModel)
        
    {
        if(requestModel is null)
        {
            return BadRequest("Request data is required.");
        }

        Database.AppDbContextModels.Department department = new Database.AppDbContextModels.Department
        {
            DepartmentName = requestModel.DepartmentName
        };

        _db.Departments.Add(department);
        int result = _db.SaveChanges();

        DepartmentCreateResponseModel model = new DepartmentCreateResponseModel
        {
            IsSuccess = result > 0,
            Message = result > 0 ? "Saving Succeessful." : "Saving Failed.",
            DepartmentId = department.DepartmentId
        };
        return Ok(model);
    }

    [HttpPatch("{id}")]
    public IActionResult PatchIssue(int id, DepartmentPatchRequestModel requestModel)
    {
        var item = _db.Departments.FirstOrDefault(x => x.DepartmentId == id);

        if (item is null)
        {
            return NotFound(new DepartmentPatchResponseModel
            {
                Message = "This department doesn't exist."
            });
        }

        if (!string.IsNullOrEmpty(requestModel.DepartmentName))
        {
            item.DepartmentName = requestModel.DepartmentName;
        }

       
        int result = _db.SaveChanges();

        DepartmentPatchResponseModel model = new DepartmentPatchResponseModel
        {
            IsSuccess = result > 0,

            Message = result > 0 ? "Updating Successful" : "Updating failed."
        };

        return Ok(model);

    }

    [HttpDelete("{id}")]
    public IActionResult DeleteDepartment(int id)
    {
        var item = _db.Departments.FirstOrDefault(x => x.DepartmentId == id);
        if (item is null)
        {
            return NotFound("Department does not exist.");
        }

        _db.Departments.Remove(item);
        int result = _db.SaveChanges();

        return Ok(new { IsSuccess = result > 0, Message = result > 0 ? "Deleting Successful" : "Deleting Failed" });
    }
}
