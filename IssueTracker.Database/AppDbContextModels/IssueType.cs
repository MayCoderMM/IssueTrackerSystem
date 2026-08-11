using System;
using System.Collections.Generic;

namespace IssueTracker.Database.AppDbContextModels;

public partial class IssueType
{
    public int IssueTypeId { get; set; }

    public string IssueTypeName { get; set; } = null!;

    //public virtual ICollection<Issue> Issues { get; set; } = new List<Issue>();
}
