using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    namespace IssueTracker.Domain.Models;

    public class Issue
    {
        public int IssueId { get; set; }

        public string Title { get; set; } = "";

        public string? Description { get; set; }

        public int StatusId { get; set; }

        public int PriorityId { get; set; }

        public int IssueTypeId { get; set; }

        public int DepartmentId { get; set; }

        public int? AssigneeId { get; set; }

        public int? SupervisorId { get; set; }

        public string? IssueOwner { get; set; }

        public string? ContactChannel { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? DueDate { get; set; }

        public string? ResolutionRemark { get; set; }

        public DateTime CreatedDate { get; set; }
    }


