namespace IssueTracker.WebApi.Models
{
    public class DepartmentCreateRequestModel
    {
        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;
    }

    public class DepartmentCreateResponseModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
    }

    public class DepartmentPatchRequestModel
    {
        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;
    }

    public class DepartmentPatchResponseModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
