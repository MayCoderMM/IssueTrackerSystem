namespace IssueTracker.WebApi.Models;

public class IssueResponseModel
{
    public int IssueId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;

    public int PriorityId { get; set; }
    public string PriorityName { get; set; } = string.Empty;

    public int IssueTypeId { get; set; }
    public string IssueTypeName { get; set; } = string.Empty;

    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;

    public int? AssigneeId { get; set; }
    public string? AssigneeName { get; set; }

    public int? SupervisorId { get; set; }
    public string? SupervisorName { get; set; }

    public string? IssueOwner { get; set; }

    public string? ContactChannel { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? DueDate { get; set; }

    public DateOnly? ResponseDate { get; set; }

    public string? AttachmentPath { get; set; }

    public string? ResolutionRemark { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }
}

public class IssueDeleteResponseModel
{
    public bool IsSuccess { get; set; }

    public string Message { get; set; } = string.Empty;
}
