using System;
using System.Collections.Generic;

namespace IssueTracker.Database.AppDbContextModels;

public partial class Issue
{
    public int IssueId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int StatusId { get; set; }

    public int PriorityId { get; set; }

    public int IssueTypeId { get; set; }

    public int DepartmentId { get; set; }

    public int? AssigneeId { get; set; }

    public int? SupervisorId { get; set; }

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

    public virtual Staff? Assignee { get; set; }

    public virtual Department Department { get; set; } = null!;

    public virtual IssueType IssueType { get; set; } = null!;

    public virtual Priority Priority { get; set; } = null!;

    public virtual Status Status { get; set; } = null!;

    public virtual Staff? Supervisor { get; set; }
}
