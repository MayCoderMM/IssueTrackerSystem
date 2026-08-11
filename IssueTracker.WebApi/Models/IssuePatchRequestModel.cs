namespace IssueTracker.WebApi.Models;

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

public class IssuePatchResponseModel
{
    public bool IsSuccess { get; set; }

    public string Message { get; set; } = string.Empty;

}