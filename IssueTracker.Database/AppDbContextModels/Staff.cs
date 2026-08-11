using System;
using System.Collections.Generic;

namespace IssueTracker.Database.AppDbContextModels;

public partial class Staff
{
    public int StaffId { get; set; }

    public string StaffName { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public int DepartmentId { get; set; }

    public virtual Department Department { get; set; } = null!;

    //public virtual ICollection<Issue> IssueAssignees { get; set; } = new List<Issue>();

    //public virtual ICollection<Issue> IssueSupervisors { get; set; } = new List<Issue>();
}
