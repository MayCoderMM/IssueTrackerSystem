using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IssueTracker.ConsoleApp.Models;

public class IssueCreateRequestModel
{
    public int IssueId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int StatusId { get; set; }

    public int PriorityId { get; set; }

    public int IssueTypeId { get; set; }

    public int DepartmentId { get; set; }

    public int? AssigneeId { get; set; }

    public string? IssueOwner { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? DueDate { get; set; }

    public string? ResolutionRemark { get; set; }

    public string? CreatedBy { get; set; }
}

public class IssuePatchRequestModel
{
    public string? Title { get; set; }

    public string? Description { get; set; }

    public int? StatusId { get; set; }

    public int? PriorityId { get; set; }

    public int? IssueTypeId { get; set; }

    public int? DepartmentId { get; set; }

    public int? AssigneeId { get; set; }

    public int? SupervisorId { get; set; }

    public string? IssueOwner { get; set; }

    public string? ContactChannel { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? DueDate { get; set; }

    public string? ResolutionRemark { get; set; }

    public string? UpdatedBy { get; set; }
}
