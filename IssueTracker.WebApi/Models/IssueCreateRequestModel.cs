namespace IssueTracker.WebApi.Models;

    public class IssueCreateRequestModel
    {
        public string Title { get; set; } = string.Empty;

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

        public string? AttachmentPath { get; set; }

        public string? ResolutionRemark { get; set; }

        public string? CreatedBy { get; set; }
    }

    public class IssueCreateResponseModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;

        public int IssueId { get; set; }


}