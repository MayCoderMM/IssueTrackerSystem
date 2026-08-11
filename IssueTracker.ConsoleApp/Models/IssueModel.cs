using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IssueTracker.ConsoleApp.Models;

public class IssueModel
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

public class StatusModel{
    public int StatusId { get; set; }

    public string StatusName { get; set; }

    }


public class PriorityModel
{
    public int PriorityId { get; set; }

    public string PriorityName { get; set; }
}

public class IssueTypeModel
{
    public int IssueTypeId { get; set; }

    public string IssueTypeName { get; set; }
}

public class DepartmentModel
{
    public int DepartmentId { get; set; }

    public string DepartmentName { get; set; }
}

public class StaffModel
{
    public int StaffId { get; set; }

    public string StaffName { get; set; }

    public string Email { get; set; }

    public string Phone { get; set; }

    public int DepartmentId { get; set; }

}