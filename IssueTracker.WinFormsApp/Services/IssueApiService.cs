using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using IssueTracker.Database.AppDbContextModels;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace IssueTracker.WinFormsApp.Services
{
    public class IssueViewModel
    {
        public int IssueId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public int PriorityId { get; set; }
        public string PriorityName { get; set; } = string.Empty;
        public int IssueTypeId { get; set; }
        public string IssueTypeName { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public int? AssigneeId { get; set; }
        public string? AssigneeName { get; set; }
        public int? SupervisorId { get; set; }
        public string? SupervisorName { get; set; }
        public string? IssueOwner { get; set; }
        public string? ContactChannel { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string? AttachmentPath { get; set; }
        public string? ResolutionRemark { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public DateTime? ResponseDate { get; set; }
    }

    public class LookupItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class ApiResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public int IssueId { get; set; }
    }

    public class IssueApiService
    {
        private static readonly HttpClient _client;
        private static readonly string[] BaseUrls = new[]
        {
            "https://localhost:7206/api",
            "http://localhost:5226/api",
            "http://localhost:5246/api",
            "http://localhost:5000/api"
        };

        static IssueApiService()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true
            };
            _client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(3) };
        }

        private async Task<HttpResponseMessage?> TryGetAsync(string endpointPath)
        {
            foreach (var baseUrl in BaseUrls)
            {
                try
                {
                    var response = await _client.GetAsync($"{baseUrl}/{endpointPath}");
                    if (response.IsSuccessStatusCode) return response;
                }
                catch { }
            }
            return null;
        }

        private async Task<HttpResponseMessage?> TryPostAsync(string endpointPath, HttpContent content)
        {
            foreach (var baseUrl in BaseUrls)
            {
                try
                {
                    var response = await _client.PostAsync($"{baseUrl}/{endpointPath}", content);
                    if (response.IsSuccessStatusCode) return response;
                }
                catch { }
            }
            return null;
        }

        public async Task<List<IssueViewModel>> GetIssuesAsync(string? search = null, int? statusId = null, int? priorityId = null, int? departmentId = null, int? issueTypeId = null)
        {
            var queryParams = new List<string>();
            if (!string.IsNullOrWhiteSpace(search)) queryParams.Add($"search={Uri.EscapeDataString(search.Trim())}");
            if (statusId.HasValue && statusId.Value > 0) queryParams.Add($"statusId={statusId.Value}");
            if (priorityId.HasValue && priorityId.Value > 0) queryParams.Add($"priorityId={priorityId.Value}");
            if (departmentId.HasValue && departmentId.Value > 0) queryParams.Add($"departmentId={departmentId.Value}");
            if (issueTypeId.HasValue && issueTypeId.Value > 0) queryParams.Add($"issueTypeId={issueTypeId.Value}");

            string endpoint = "Issue";
            if (queryParams.Count > 0)
            {
                endpoint += "?" + string.Join("&", queryParams);
            }

            var response = await TryGetAsync(endpoint);
            if (response != null && response.IsSuccessStatusCode)
            {
                try
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var list = JsonConvert.DeserializeObject<List<IssueViewModel>>(json);
                    if (list != null) return list;
                }
                catch { }
            }

            return GetIssuesFromDb(search, statusId, priorityId, departmentId, issueTypeId);
        }

        private List<IssueViewModel> GetIssuesFromDb(string? search, int? statusId, int? priorityId, int? departmentId, int? issueTypeId)
        {
            try
            {
                using var db = new AppDbContext();
                var query = db.Issues
                    .Include(i => i.Status)
                    .Include(i => i.Priority)
                    .Include(i => i.IssueType)
                    .Include(i => i.Department)
                    .Include(i => i.Assignee)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    var s = search.Trim().ToLower();
                    query = query.Where(i => i.IssueId.ToString().Contains(s) ||
                                            i.Title.ToLower().Contains(s) ||
                                            (i.Description != null && i.Description.ToLower().Contains(s)) ||
                                            (i.IssueOwner != null && i.IssueOwner.ToLower().Contains(s)));
                }

                if (statusId.HasValue && statusId.Value > 0) query = query.Where(i => i.StatusId == statusId.Value);
                if (priorityId.HasValue && priorityId.Value > 0) query = query.Where(i => i.PriorityId == priorityId.Value);
                if (departmentId.HasValue && departmentId.Value > 0) query = query.Where(i => i.DepartmentId == departmentId.Value);
                if (issueTypeId.HasValue && issueTypeId.Value > 0) query = query.Where(i => i.IssueTypeId == issueTypeId.Value);

                return query.OrderByDescending(i => i.IssueId)
                    .Select(i => new IssueViewModel
                    {
                        IssueId = i.IssueId,
                        Title = i.Title,
                        Description = i.Description,
                        StatusId = i.StatusId,
                        StatusName = i.Status != null ? i.Status.StatusName : string.Empty,
                        PriorityId = i.PriorityId,
                        PriorityName = i.Priority != null ? i.Priority.PriorityName : string.Empty,
                        IssueTypeId = i.IssueTypeId,
                        IssueTypeName = i.IssueType != null ? i.IssueType.IssueTypeName : string.Empty,
                        DepartmentId = i.DepartmentId,
                        DepartmentName = i.Department != null ? i.Department.DepartmentName : string.Empty,
                        AssigneeId = i.AssigneeId,
                        AssigneeName = i.Assignee != null ? i.Assignee.StaffName : null,
                        SupervisorId = i.SupervisorId,
                        SupervisorName = i.Supervisor != null ? i.Supervisor.StaffName : null,
                        IssueOwner = i.IssueOwner,
                        ContactChannel = i.ContactChannel,
                        StartDate = i.StartDate.HasValue ? i.StartDate.Value.ToDateTime(TimeOnly.MinValue) : null,
                        DueDate = i.DueDate.HasValue ? i.DueDate.Value.ToDateTime(TimeOnly.MinValue) : null,
                        ResponseDate = i.ResponseDate.HasValue ? i.ResponseDate.Value.ToDateTime(TimeOnly.MinValue) : null,
                        AttachmentPath = i.AttachmentPath,
                        ResolutionRemark = i.ResolutionRemark,
                        CreatedBy = i.CreatedBy,
                        CreatedDate = i.CreatedDate,
                        UpdatedDate = i.UpdatedDate
                    }).ToList();
            }
            catch
            {
                return new List<IssueViewModel>();
            }
        }

        public async Task<ApiResult> CreateIssueAsync(IssueViewModel model)
        {
                var payload = new
                {
                    title = model.Title,
                    description = model.Description,
                    statusId = model.StatusId,
                    priorityId = model.PriorityId,
                    issueTypeId = model.IssueTypeId,
                    departmentId = model.DepartmentId,
                    assigneeId = model.AssigneeId,
                    supervisorId = model.SupervisorId,
                    issueOwner = model.IssueOwner,
                    contactChannel = model.ContactChannel,
                    startDate = model.StartDate?.ToString("yyyy-MM-dd"),
                    dueDate = model.DueDate?.ToString("yyyy-MM-dd"),
                    responseDate = model.ResponseDate?.ToString("yyyy-MM-dd"),
                    attachmentPath = model.AttachmentPath,
                    resolutionRemark = model.ResolutionRemark,
                    createdBy = string.IsNullOrWhiteSpace(model.CreatedBy) ? "Admin User" : model.CreatedBy
                };

            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                var response = await TryPostAsync("Issue", content);
                if (response != null && response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<ApiResult>(json);
                    if (result != null) return result;
                }
            }
            catch { }

            try
            {
                using var db = new AppDbContext();
                var entity = new Issue
                {
                    Title = model.Title,
                    Description = model.Description,
                    StatusId = model.StatusId,
                    PriorityId = model.PriorityId,
                    IssueTypeId = model.IssueTypeId,
                    DepartmentId = model.DepartmentId,
                    AssigneeId = model.AssigneeId,
                    SupervisorId = model.SupervisorId,
                    IssueOwner = model.IssueOwner,
                    ContactChannel = model.ContactChannel,
                    AttachmentPath = model.AttachmentPath,
                    ResolutionRemark = model.ResolutionRemark,
                    CreatedBy = string.IsNullOrWhiteSpace(model.CreatedBy) ? "Admin User" : model.CreatedBy,
                    CreatedDate = DateTime.Now
                };
                if (model.StartDate.HasValue) entity.StartDate = DateOnly.FromDateTime(model.StartDate.Value);
                if (model.DueDate.HasValue) entity.DueDate = DateOnly.FromDateTime(model.DueDate.Value);
                if (model.ResponseDate.HasValue) entity.ResponseDate = DateOnly.FromDateTime(model.ResponseDate.Value);

                db.Issues.Add(entity);
                int count = db.SaveChanges();
                return new ApiResult { IsSuccess = count > 0, Message = count > 0 ? "Saving Successful." : "Saving Failed.", IssueId = entity.IssueId };
            }
            catch (Exception ex)
            {
                return new ApiResult { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<ApiResult> UpdateIssueAsync(int id, IssueViewModel model)
        {
            var payload = new
            {
                title = model.Title,
                description = model.Description,
                statusId = model.StatusId,
                priorityId = model.PriorityId,
                issueTypeId = model.IssueTypeId,
                departmentId = model.DepartmentId,
                assigneeId = model.AssigneeId,
                supervisorId = model.SupervisorId,
                issueOwner = model.IssueOwner,
                contactChannel = model.ContactChannel,
                startDate = model.StartDate?.ToString("yyyy-MM-dd"),
                dueDate = model.DueDate?.ToString("yyyy-MM-dd"),
                responseDate = model.ResponseDate?.ToString("yyyy-MM-dd"),
                attachmentPath = model.AttachmentPath,
                resolutionRemark = model.ResolutionRemark,
                updatedBy = "Admin User"
            };

            foreach (var baseUrl in BaseUrls)
            {
                try
                {
                    var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                    var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"{baseUrl}/Issue/{id}") { Content = content };
                    var response = await _client.SendAsync(request);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<ApiResult>(json);
                        if (result != null) return result;
                    }
                }
                catch { }
            }

            try
            {
                using var db = new AppDbContext();
                var item = db.Issues.FirstOrDefault(x => x.IssueId == id);
                if (item != null)
                {
                    item.Title = model.Title;
                    item.Description = model.Description;
                    item.StatusId = model.StatusId;
                    item.PriorityId = model.PriorityId;
                    item.IssueTypeId = model.IssueTypeId;
                    item.DepartmentId = model.DepartmentId;
                    item.AssigneeId = model.AssigneeId;
                    item.SupervisorId = model.SupervisorId;
                    item.IssueOwner = model.IssueOwner;
                    item.ContactChannel = model.ContactChannel;
                    item.AttachmentPath = model.AttachmentPath;
                    item.ResolutionRemark = model.ResolutionRemark;
                    item.StartDate = model.StartDate.HasValue ? DateOnly.FromDateTime(model.StartDate.Value) : null;
                    item.DueDate = model.DueDate.HasValue ? DateOnly.FromDateTime(model.DueDate.Value) : null;
                    item.ResponseDate = model.ResponseDate.HasValue ? DateOnly.FromDateTime(model.ResponseDate.Value) : null;
                    item.UpdatedDate = DateTime.Now;
                    int count = db.SaveChanges();
                    return new ApiResult { IsSuccess = count > 0, Message = count > 0 ? "Updating Successful." : "Updating Failed." };
                }
            }
            catch (Exception ex)
            {
                return new ApiResult { IsSuccess = false, Message = ex.Message };
            }

            return new ApiResult { IsSuccess = false, Message = "Issue not found." };
        }

        public async Task<ApiResult> DeleteIssueAsync(int id)
        {
            foreach (var baseUrl in BaseUrls)
            {
                try
                {
                    var response = await _client.DeleteAsync($"{baseUrl}/Issue/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<ApiResult>(json);
                        if (result != null) return result;
                    }
                }
                catch { }
            }

            try
            {
                using var db = new AppDbContext();
                var item = db.Issues.FirstOrDefault(x => x.IssueId == id);
                if (item != null)
                {
                    db.Issues.Remove(item);
                    int count = db.SaveChanges();
                    return new ApiResult { IsSuccess = count > 0, Message = count > 0 ? "Deleting Successful." : "Deleting Failed." };
                }
            }
            catch (Exception ex)
            {
                return new ApiResult { IsSuccess = false, Message = ex.Message };
            }

            return new ApiResult { IsSuccess = false, Message = "Issue not found." };
        }

        public async Task<List<LookupItem>> GetStatusesAsync()
        {
            var res = await TryGetAsync("Status");
            if (res != null && res.IsSuccessStatusCode)
            {
                try
                {
                    var json = await res.Content.ReadAsStringAsync();
                    var items = JsonConvert.DeserializeObject<List<Status>>(json);
                    if (items != null) return items.Select(x => new LookupItem { Id = x.StatusId, Name = x.StatusName }).ToList();
                }
                catch { }
            }

            try
            {
                using var db = new AppDbContext();
                return db.Statuses.Select(x => new LookupItem { Id = x.StatusId, Name = x.StatusName }).ToList();
            }
            catch
            {
                return new List<LookupItem>();
            }
        }

        public async Task<List<LookupItem>> GetPrioritiesAsync()
        {
            var res = await TryGetAsync("Priority");
            if (res != null && res.IsSuccessStatusCode)
            {
                try
                {
                    var json = await res.Content.ReadAsStringAsync();
                    var items = JsonConvert.DeserializeObject<List<Priority>>(json);
                    if (items != null) return items.Select(x => new LookupItem { Id = x.PriorityId, Name = x.PriorityName }).ToList();
                }
                catch { }
            }

            try
            {
                using var db = new AppDbContext();
                return db.Priorities.Select(x => new LookupItem { Id = x.PriorityId, Name = x.PriorityName }).ToList();
            }
            catch
            {
                return new List<LookupItem>();
            }
        }

        public async Task<List<LookupItem>> GetIssueTypesAsync()
        {
            var res = await TryGetAsync("IssueType");
            if (res != null && res.IsSuccessStatusCode)
            {
                try
                {
                    var json = await res.Content.ReadAsStringAsync();
                    var items = JsonConvert.DeserializeObject<List<IssueType>>(json);
                    if (items != null) return items.Select(x => new LookupItem { Id = x.IssueTypeId, Name = x.IssueTypeName }).ToList();
                }
                catch { }
            }

            try
            {
                using var db = new AppDbContext();
                return db.IssueTypes.Select(x => new LookupItem { Id = x.IssueTypeId, Name = x.IssueTypeName }).ToList();
            }
            catch
            {
                return new List<LookupItem>();
            }
        }

        public async Task<List<LookupItem>> GetDepartmentsAsync()
        {
            var res = await TryGetAsync("Department");
            if (res != null && res.IsSuccessStatusCode)
            {
                try
                {
                    var json = await res.Content.ReadAsStringAsync();
                    var items = JsonConvert.DeserializeObject<List<Department>>(json);
                    if (items != null) return items.Select(x => new LookupItem { Id = x.DepartmentId, Name = x.DepartmentName }).ToList();
                }
                catch { }
            }

            try
            {
                using var db = new AppDbContext();
                return db.Departments.Select(x => new LookupItem { Id = x.DepartmentId, Name = x.DepartmentName }).ToList();
            }
            catch
            {
                return new List<LookupItem>();
            }
        }

        public async Task<List<LookupItem>> GetStaffsAsync()
        {
            var res = await TryGetAsync("Staff");
            if (res != null && res.IsSuccessStatusCode)
            {
                try
                {
                    var json = await res.Content.ReadAsStringAsync();
                    var items = JsonConvert.DeserializeObject<List<Staff>>(json);
                    if (items != null) return items.Select(x => new LookupItem { Id = x.StaffId, Name = x.StaffName }).ToList();
                }
                catch { }
            }

            try
            {
                using var db = new AppDbContext();
                return db.Staff.Select(x => new LookupItem { Id = x.StaffId, Name = x.StaffName }).ToList();
            }
            catch
            {
                return new List<LookupItem>();
            }
        }

        public async Task<List<Department>> GetDepartmentListAsync()
        {
            var res = await TryGetAsync("Department");
            if (res != null && res.IsSuccessStatusCode)
            {
                try
                {
                    var json = await res.Content.ReadAsStringAsync();
                    var items = JsonConvert.DeserializeObject<List<Department>>(json);
                    if (items != null) return items;
                }
                catch { }
            }

            try
            {
                using var db = new AppDbContext();
                return db.Departments.ToList();
            }
            catch
            {
                return new List<Department>();
            }
        }

        public async Task<ApiResult> CreateDepartmentAsync(string departmentName)
        {
            var payload = new { departmentName };
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                var response = await TryPostAsync("Department", content);
                if (response != null && response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<ApiResult>(json);
                    if (result != null) return result;
                }
            }
            catch { }

            try
            {
                using var db = new AppDbContext();
                var entity = new Department
                {
                    DepartmentName = departmentName
                };
                db.Departments.Add(entity);
                int count = db.SaveChanges();
                return new ApiResult
                {
                    IsSuccess = count > 0,
                    Message = count > 0 ? "Saving Successful." : "Saving Failed.",
                    IssueId = entity.DepartmentId
                };
            }
            catch (Exception ex)
            {
                return new ApiResult { IsSuccess = false, Message = ex.Message };
            }
        }

        public async Task<ApiResult> UpdateDepartmentAsync(int departmentId, string departmentName)
        {
            var payload = new { departmentId, departmentName };
            foreach (var baseUrl in BaseUrls)
            {
                try
                {
                    var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                    var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"{baseUrl}/Department/{departmentId}") { Content = content };
                    var response = await _client.SendAsync(request);
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<ApiResult>(json);
                        if (result != null) return result;
                    }
                }
                catch { }
            }

            try
            {
                using var db = new AppDbContext();
                var item = db.Departments.FirstOrDefault(x => x.DepartmentId == departmentId);
                if (item != null)
                {
                    item.DepartmentName = departmentName;
                    int count = db.SaveChanges();
                    return new ApiResult { IsSuccess = count > 0, Message = count > 0 ? "Updating Successful." : "Updating Failed." };
                }
            }
            catch (Exception ex)
            {
                return new ApiResult { IsSuccess = false, Message = ex.Message };
            }

            return new ApiResult { IsSuccess = false, Message = "Department not found." };
        }

        public async Task<ApiResult> DeleteDepartmentAsync(int departmentId)
        {
            foreach (var baseUrl in BaseUrls)
            {
                try
                {
                    var response = await _client.DeleteAsync($"{baseUrl}/Department/{departmentId}");
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<ApiResult>(json);
                        if (result != null) return result;
                    }
                }
                catch { }
            }

            try
            {
                using var db = new AppDbContext();
                var item = db.Departments.FirstOrDefault(x => x.DepartmentId == departmentId);
                if (item != null)
                {
                    db.Departments.Remove(item);
                    int count = db.SaveChanges();
                    return new ApiResult { IsSuccess = count > 0, Message = count > 0 ? "Deleting Successful." : "Deleting Failed." };
                }
            }
            catch (Exception ex)
            {
                return new ApiResult { IsSuccess = false, Message = ex.Message };
            }

            return new ApiResult { IsSuccess = false, Message = "Department not found." };
        }
    }
}
