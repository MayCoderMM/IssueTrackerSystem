using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IssueTracker.Domain.Models;

    public class Staff
    {
        public int StaffId { get; set; }

        public string StaffName { get; set; }

        public string Email { get; set; }
        public string Phone { get; set; }
        public int DepartmentId { get; set; }

    }
