using IssueTracker.Database.AppDbContextModels;
using IssueTracker.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IssueController : ControllerBase
    {
        private readonly AppDbContext _db;

        public IssueController(AppDbContext db)
        {
            _db = db;
        }

        public IssueController()
        {
            _db = new AppDbContext();
        }

        [HttpGet]
        public IActionResult GetIssues(
            [FromQuery] string? search = null,
            [FromQuery] int? statusId = null,
            [FromQuery] int? priorityId = null,
            [FromQuery] int? departmentId = null,
            [FromQuery] int? issueTypeId = null)
        {
            var query = _db.Issues
                .Include(i => i.Status)
                .Include(i => i.Priority)
                .Include(i => i.IssueType)
                .Include(i => i.Department)
                .Include(i => i.Assignee)
                .Include(i => i.Supervisor)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(i => i.IssueId.ToString().Contains(term) ||
                                        i.Title.ToLower().Contains(term) ||
                                        (i.Description != null && i.Description.ToLower().Contains(term)) ||
                                        (i.IssueOwner != null && i.IssueOwner.ToLower().Contains(term)));
            }

            if (statusId.HasValue && statusId.Value > 0)
            {
                query = query.Where(i => i.StatusId == statusId.Value);
            }

            if (priorityId.HasValue && priorityId.Value > 0)
            {
                query = query.Where(i => i.PriorityId == priorityId.Value);
            }

            if (departmentId.HasValue && departmentId.Value > 0)
            {
                query = query.Where(i => i.DepartmentId == departmentId.Value);
            }

            if (issueTypeId.HasValue && issueTypeId.Value > 0)
            {
                query = query.Where(i => i.IssueTypeId == issueTypeId.Value);
            }

            var list = query.OrderByDescending(i => i.IssueId)
                .Select(i => new IssueResponseModel
                {
                    IssueId = i.IssueId,
                    Title = i.Title,
                    Description = i.Description,
                    StatusId = i.StatusId,
                    StatusName = i.Status != null ? i.Status.StatusName : string.Empty,
                    PriorityId = i.PriorityId,
                    PriorityName = i.Priority != null ? i.Priority.PriorityName : string.Empty,
                    IssueTypeId = i.IssueTypeId,
                    IssueTypeName = i.IssueType != null ? i.IssueType.IssueTypeName : string.Empty,
                    DepartmentId = i.DepartmentId,
                    DepartmentName = i.Department != null ? i.Department.DepartmentName : string.Empty,
                    AssigneeId = i.AssigneeId,
                    AssigneeName = i.Assignee != null ? i.Assignee.StaffName : null,
                    SupervisorId = i.SupervisorId,
                    SupervisorName = i.Supervisor != null ? i.Supervisor.StaffName : null,
                    IssueOwner = i.IssueOwner,
                    ContactChannel = i.ContactChannel,
                    StartDate = i.StartDate,
                    DueDate = i.DueDate,
                    ResponseDate = i.ResponseDate,
                    AttachmentPath = i.AttachmentPath,
                    ResolutionRemark = i.ResolutionRemark,
                    CreatedBy = i.CreatedBy,
                    CreatedDate = i.CreatedDate,
                    UpdatedDate = i.UpdatedDate
                })
                .ToList();

            return Ok(list);
        }

        [HttpGet("{id}")]
        public IActionResult GetIssue(int id)
        {
            var item = _db.Issues
                .Include(i => i.Status)
                .Include(i => i.Priority)
                .Include(i => i.IssueType)
                .Include(i => i.Department)
                .Include(i => i.Assignee)
                .Include(i => i.Supervisor)
                .FirstOrDefault(x => x.IssueId == id);

            if (item is null)
            {
                return NotFound("Issue Doesn't Exist");
            }

            var model = new IssueResponseModel
            {
                IssueId = item.IssueId,
                Title = item.Title,
                Description = item.Description,
                StatusId = item.StatusId,
                StatusName = item.Status != null ? item.Status.StatusName : string.Empty,
                PriorityId = item.PriorityId,
                PriorityName = item.Priority != null ? item.Priority.PriorityName : string.Empty,
                IssueTypeId = item.IssueTypeId,
                IssueTypeName = item.IssueType != null ? item.IssueType.IssueTypeName : string.Empty,
                DepartmentId = item.DepartmentId,
                DepartmentName = item.Department != null ? item.Department.DepartmentName : string.Empty,
                AssigneeId = item.AssigneeId,
                AssigneeName = item.Assignee != null ? item.Assignee.StaffName : null,
                SupervisorId = item.SupervisorId,
                SupervisorName = item.Supervisor != null ? item.Supervisor.StaffName : null,
                IssueOwner = item.IssueOwner,
                ContactChannel = item.ContactChannel,
                StartDate = item.StartDate,
                DueDate = item.DueDate,
                ResponseDate = item.ResponseDate,
                AttachmentPath = item.AttachmentPath,
                ResolutionRemark = item.ResolutionRemark,
                CreatedBy = item.CreatedBy,
                CreatedDate = item.CreatedDate,
                UpdatedDate = item.UpdatedDate
            };

            return Ok(model);
        }

        [HttpPost]
        public IActionResult CreateIssue([FromBody] IssueCreateRequestModel requestModel)
        {
            if (requestModel is null)
            {
                return BadRequest("Request data is required.");
            }

            Issue issue = new Issue
            {
                Title = requestModel.Title,
                Description = requestModel.Description,
                StatusId = requestModel.StatusId,
                PriorityId = requestModel.PriorityId,
                IssueTypeId = requestModel.IssueTypeId,
                DepartmentId = requestModel.DepartmentId,
                AssigneeId = requestModel.AssigneeId,
                SupervisorId = requestModel.SupervisorId,
                IssueOwner = requestModel.IssueOwner,
                ContactChannel = requestModel.ContactChannel,
                StartDate = requestModel.StartDate,
                DueDate = requestModel.DueDate,
                AttachmentPath = requestModel.AttachmentPath,
                ResolutionRemark = requestModel.ResolutionRemark,
                CreatedBy = string.IsNullOrWhiteSpace(requestModel.CreatedBy) ? "Admin User" : requestModel.CreatedBy,
                CreatedDate = DateTime.Now
            };

            _db.Issues.Add(issue);
            int result = _db.SaveChanges();

            IssueCreateResponseModel model = new IssueCreateResponseModel
            {
                IsSuccess = result > 0,
                Message = result > 0 ? "Saving Successful." : "Saving Failed.",
                IssueId = issue.IssueId
            };

            return Ok(model);
        }

        [HttpPatch("{id}")]
        public IActionResult PatchIssue(int id, [FromBody] IssuePatchRequestModel requestModel)
        {
            var item = _db.Issues.FirstOrDefault(x => x.IssueId == id);

            if (item is null)
            {
                return NotFound(new IssuePatchResponseModel
                {
                    IsSuccess = false,
                    Message = "Issue doesn't exist."
                });
            }

            if (!string.IsNullOrEmpty(requestModel.Title))
            {
                item.Title = requestModel.Title;
            }

            if (requestModel.Description != null)
            {
                item.Description = requestModel.Description;
            }

            if (requestModel.StatusId.HasValue && requestModel.StatusId.Value > 0)
            {
                item.StatusId = requestModel.StatusId.Value;
            }

            if (requestModel.PriorityId.HasValue && requestModel.PriorityId.Value > 0)
            {
                item.PriorityId = requestModel.PriorityId.Value;
            }

            if (requestModel.IssueTypeId.HasValue && requestModel.IssueTypeId.Value > 0)
            {
                item.IssueTypeId = requestModel.IssueTypeId.Value;
            }

            if (requestModel.DepartmentId.HasValue && requestModel.DepartmentId.Value > 0)
            {
                item.DepartmentId = requestModel.DepartmentId.Value;
            }

            if (requestModel.AssigneeId.HasValue)
            {
                item.AssigneeId = requestModel.AssigneeId.Value > 0 ? requestModel.AssigneeId.Value : null;
            }

            if (requestModel.SupervisorId.HasValue)
            {
                item.SupervisorId = requestModel.SupervisorId.Value > 0 ? requestModel.SupervisorId.Value : null;
            }

            if (requestModel.IssueOwner != null)
            {
                item.IssueOwner = requestModel.IssueOwner;
            }

            if (requestModel.ContactChannel != null)
            {
                item.ContactChannel = requestModel.ContactChannel;
            }

            if (requestModel.StartDate.HasValue)
            {
                item.StartDate = requestModel.StartDate;
            }

            if (requestModel.DueDate.HasValue)
            {
                item.DueDate = requestModel.DueDate;
            }

            if (requestModel.ResolutionRemark != null)
            {
                item.ResolutionRemark = requestModel.ResolutionRemark;
            }

            item.UpdatedDate = DateTime.Now;

            int result = _db.SaveChanges();

            IssuePatchResponseModel model = new IssuePatchResponseModel
            {
                IsSuccess = result > 0,
                Message = result > 0 ? "Updating Successful." : "Updating Failed."
            };

            return Ok(model);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteIssue(int id)
        {
            var item = _db.Issues.FirstOrDefault(x => x.IssueId == id);
            if (item is null)
            {
                return NotFound(new IssueDeleteResponseModel
                {
                    IsSuccess = false,
                    Message = "Issue doesn't exist."
                });
            }

            _db.Issues.Remove(item);
            int result = _db.SaveChanges();

            return Ok(new IssueDeleteResponseModel
            {
                IsSuccess = result > 0,
                Message = result > 0 ? "Deleting Successful." : "Deleting Failed."
            });
        }
    }
}
