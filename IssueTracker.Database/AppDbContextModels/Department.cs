using System;
using System.Collections.Generic;

namespace IssueTracker.Database.AppDbContextModels;

public partial class Department
{
    public int DepartmentId { get; set; }

    public string DepartmentName { get; set; } = null!;

    //public virtual ICollection<Issue> Issues { get; set; } = new List<Issue>();

    //public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();
}
