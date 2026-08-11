using IssueTracker.Database.AppDbContextModels;
using IssueTracker.WebApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]

public class StaffController : ControllerBase
{
    private readonly AppDbContext _db;

    public StaffController()
    {
        _db = new AppDbContext();
    }

    [HttpGet]
    public IActionResult GetStaffs()
    {
        var data = _db.Staff.ToList();

        return Ok(data);
    }


    [HttpGet("{id}")]
    public IActionResult GetStaff(int id)
    {
        var item = _db.Staff.FirstOrDefault(x => x.StaffId == id);
        if (item is null)
        {
            return NotFound("Staff Doesn't Exist");
        }
        return Ok(item);
    }

    [HttpPost]
    public IActionResult CreateStaff([FromBody] StaffCreateRequestModel requestModel)

    {
        if (requestModel is null)
        {
            return BadRequest("Request data is required.");
        }

        Staff staff = new Staff
        {
            StaffName = requestModel.StaffName
        };

        _db.Staff.Add(staff);
        int result = _db.SaveChanges();

        StaffCreateResponseModel model = new StaffCreateResponseModel
        {
            IsSuccess = result > 0,
            Message = result > 0 ? "Saving Succeessful." : "Saving Failed.",
            StaffId = staff.StaffId
        };
        return Ok(model);
    }

    [HttpPatch("{id}")]
    public IActionResult PatchIssue(int id, StaffPatchRequestModel requestModel)
    {
        var item = _db.Staff.FirstOrDefault(x => x.StaffId == id);

        if (item is null)
        {
            return NotFound(new StaffPatchResponseModel
            {
                Message = "Staff doesn't exist."
            });
        }

        if (!string.IsNullOrEmpty(requestModel.StaffName))
        {
            item.StaffName = requestModel.StaffName;
        }

        if (!string.IsNullOrEmpty(requestModel.Email))
        {
            item.Email = requestModel.Email;
        }

        if (!string.IsNullOrEmpty(requestModel.Phone))
        {
            item.Phone = requestModel.Phone;
        }

        if (requestModel.DepartmentId.HasValue)
        {
            item.DepartmentId = requestModel.DepartmentId.Value;
        }

        int result = _db.SaveChanges();

        StaffPatchResponseModel model = new StaffPatchResponseModel
        {
            IsSuccess = result > 0,

            Message = result > 0 ? "Updating Successful" : "Updating failed."
        };

        return Ok(model);

    }

    [HttpDelete("{id}")]
    public IActionResult DeleteStaff(int id)
    {
        var item = _db.Staff.FirstOrDefault(x => x.StaffId == id);
        if (item is null)
        {
            return NotFound("Staff does not exist.");
        }

        _db.Staff.Remove(item);
        int result = _db.SaveChanges();

        return Ok(new { IsSuccess = result > 0, Message = result > 0 ? "Deleting Successful" : "Deleting Failed" });
    }
}
