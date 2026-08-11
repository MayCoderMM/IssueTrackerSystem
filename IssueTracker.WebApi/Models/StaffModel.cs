namespace IssueTracker.WebApi.Models;

    public class StaffCreateRequestModel
    {
        public int StaffId { get; set; }

        public string StaffName { get; set; }

        public string Email {  get; set; }

        public string Phone { get; set; }

        public int DepartmentId { get; set; }
    }

    public class StaffCreateResponseModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;

        public int StaffId { get; set; }
    }

    public class StaffPatchRequestModel
    {
        public int StaffId { get; set; }

        public string StaffName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public int? DepartmentId { get; set; }
    }

    public class StaffPatchResponseModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;
    }