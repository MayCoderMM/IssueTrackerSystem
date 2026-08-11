using System;
using System.Collections.Generic;

namespace IssueTracker.Database.AppDbContextModels;

public partial class Status
{
    public int StatusId { get; set; }

    public string StatusName { get; set; } = null!;

    //public virtual ICollection<Issue> Issues { get; set; } = new List<Issue>();
}
