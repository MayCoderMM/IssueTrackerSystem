using IssueTracker.ConsoleApp.Models;
using IssueTracker.Database.AppDbContextModels;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Text;

string[] candidateUrls = new[]
{
    "https://localhost:7206/api",
    "http://localhost:5226/api",
    "http://localhost:5000/api"
};

HttpClient GetHttpClient()
{
    var handler = new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true
    };
    return new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(3) };
}

async Task<HttpResponseMessage?> ApiGetAsync(string path)
{
    using var client = GetHttpClient();
    foreach (var baseUrl in candidateUrls)
    {
        try
        {
            var res = await client.GetAsync($"{baseUrl}/{path}");
            if (res.IsSuccessStatusCode) return res;
        }
        catch { }
    }
    return null;
}

async Task<HttpResponseMessage?> ApiPostAsync(string path, HttpContent content)
{
    using var client = GetHttpClient();
    foreach (var baseUrl in candidateUrls)
    {
        try
        {
            var res = await client.PostAsync($"{baseUrl}/{path}", content);
            if (res.IsSuccessStatusCode) return res;
        }
        catch { }
    }
    return null;
}

async Task<HttpResponseMessage?> ApiPatchAsync(string path, HttpContent content)
{
    using var client = GetHttpClient();
    foreach (var baseUrl in candidateUrls)
    {
        try
        {
            var req = new HttpRequestMessage(new HttpMethod("PATCH"), $"{baseUrl}/{path}") { Content = content };
            var res = await client.SendAsync(req);
            if (res.IsSuccessStatusCode) return res;
        }
        catch { }
    }
    return null;
}

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Issue Tracker System (Console App)");
    Console.WriteLine("--------------------");
    Console.WriteLine("1. View Issues");
    Console.WriteLine("2. View Issue By Id");
    Console.WriteLine("3. Create Issue");
    Console.WriteLine("4. Update Issue");
    Console.WriteLine("5. View Status");
    Console.WriteLine("6. View Priority");
    Console.WriteLine("7. View Issue Type");
    Console.WriteLine("8. View Department");
    Console.WriteLine("9. View Staff");
    Console.WriteLine("10. Exit");
    Console.Write("Choose option: ");

    if (!int.TryParse(Console.ReadLine(), out int option))
    {
        Console.WriteLine("Invalid option");
        continue;
    }

    switch (option)
    {
        case 1:
            await GetIssues();
            break;

        case 2:
            Console.Write("Enter Issue Id: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                await GetIssueById(id);
            }
            break;

        case 3:
            await CreateIssue();
            break;

        case 4:
            Console.Write("Enter Issue Id: ");
            if (int.TryParse(Console.ReadLine(), out int issueid))
            {
                await UpdateIssue(issueid);
            }
            break;

        case 5:
            await GetStatuses();
            break;

        case 6:
            await GetPriorities();
            break;

        case 7:
            await GetIssueTypes();
            break;

        case 8:
            await GetDepartments();
            break;

        case 9:
            await GetStaff();
            break;

        case 10:
            return;

        default:
            Console.WriteLine("Invalid option");
            break;
    }

    async Task GetIssues()
    {
        var response = await ApiGetAsync("issue");
        if (response != null && response.IsSuccessStatusCode)
        {
            string content = await response.Content.ReadAsStringAsync();
            var issues = JsonConvert.DeserializeObject<List<IssueModel>>(content);
            int count = 0;
            if (issues != null)
            {
                foreach (var item in issues)
                {
                    Console.WriteLine($"{++count}: Id:{item.IssueId} : Title:{item.Title} : Status:{item.StatusId}");
                }
                return;
            }
        }

        // DB Fallback
        try
        {
            using var db = new AppDbContext();
            var issues = db.Issues.ToList();
            int count = 0;
            foreach (var item in issues)
            {
                Console.WriteLine($"{++count}: Id:{item.IssueId} : Title:{item.Title} : Status:{item.StatusId}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error fetching issues: " + ex.Message);
        }
    }

    async Task GetIssueById(int id)
    {
        var response = await ApiGetAsync($"issue/{id}");
        if (response != null && response.IsSuccessStatusCode)
        {
            string content = await response.Content.ReadAsStringAsync();
            var issue = JsonConvert.DeserializeObject<IssueModel>(content);
            if (issue != null)
            {
                Console.WriteLine($"Id:{issue.IssueId} : Title:{issue.Title} : Status:{issue.StatusId}");
                return;
            }
        }

        // DB Fallback
        try
        {
            using var db = new AppDbContext();
            var issue = db.Issues.FirstOrDefault(x => x.IssueId == id);
            if (issue != null)
            {
                Console.WriteLine($"Id:{issue.IssueId} : Title:{issue.Title} : Status:{issue.StatusId}");
            }
            else
            {
                Console.WriteLine("Issue not found.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error fetching issue: " + ex.Message);
        }
    }

    async Task CreateIssue()
    {
        Console.Write("Title: ");
        string title = Console.ReadLine()!;

        Console.Write("Description: ");
        string description = Console.ReadLine()!;

        Console.WriteLine("Status List");
        await GetStatuses();

        Console.Write("Choose Status Id: ");
        int.TryParse(Console.ReadLine(), out int statusId);

        Console.WriteLine("Priority");
        await GetPriorities();

        Console.Write("Choose Priority Id: ");
        int.TryParse(Console.ReadLine(), out int priorityId);

        Console.WriteLine("IssueType");
        await GetIssueTypes();

        Console.Write("Choose IssueType Id: ");
        int.TryParse(Console.ReadLine(), out int issueTypeId);

        Console.WriteLine("Department List");
        await GetDepartments();

        Console.Write("Choose Department Id: ");
        int.TryParse(Console.ReadLine(), out int departmentid);

        Console.Write("IssueOwner: ");
        string issueowner = Console.ReadLine()!;

        Console.Write("CreatedBy: ");
        string createdby = Console.ReadLine()!;

        var requestModel = new IssueCreateRequestModel
        {
            Title = title,
            Description = description,
            StatusId = statusId,
            PriorityId = priorityId,
            IssueTypeId = issueTypeId,
            DepartmentId = departmentid,
            IssueOwner = issueowner,
            CreatedBy = createdby
        };

        string json = JsonConvert.SerializeObject(requestModel);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await ApiPostAsync("issue", content);
        if (response != null && response.IsSuccessStatusCode)
        {
            string result = await response.Content.ReadAsStringAsync();
            Console.WriteLine(result);
            return;
        }

        // DB Fallback
        try
        {
            using var db = new AppDbContext();
            var entity = new Issue
            {
                Title = title,
                Description = description,
                StatusId = statusId,
                PriorityId = priorityId,
                IssueTypeId = issueTypeId,
                DepartmentId = departmentid,
                IssueOwner = issueowner,
                CreatedBy = createdby,
                CreatedDate = DateTime.Now
            };
            db.Issues.Add(entity);
            db.SaveChanges();
            Console.WriteLine("Saved successfully to database. IssueId: " + entity.IssueId);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error saving issue: " + ex.Message);
        }
    }

    async Task UpdateIssue(int issueid)
    {
        Console.WriteLine("Status List");
        await GetStatuses();

        Console.Write("Choose Status Id: ");
        int.TryParse(Console.ReadLine(), out int statusId);

        var model = new IssuePatchRequestModel
        {
            StatusId = statusId
        };

        string json = JsonConvert.SerializeObject(model);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await ApiPatchAsync($"issue/{issueid}", content);
        if (response != null && response.IsSuccessStatusCode)
        {
            string result = await response.Content.ReadAsStringAsync();
            Console.WriteLine(result);
            return;
        }

        // DB Fallback
        try
        {
            using var db = new AppDbContext();
            var item = db.Issues.FirstOrDefault(x => x.IssueId == issueid);
            if (item != null)
            {
                item.StatusId = statusId;
                item.UpdatedDate = DateTime.Now;
                db.SaveChanges();
                Console.WriteLine("Updating Successful in database.");
            }
            else
            {
                Console.WriteLine("Issue not found.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error updating issue: " + ex.Message);
        }
    }

    async Task GetStatuses()
    {
        var response = await ApiGetAsync("status");
        if (response != null && response.IsSuccessStatusCode)
        {
            string content = await response.Content.ReadAsStringAsync();
            var statuses = JsonConvert.DeserializeObject<List<StatusModel>>(content);
            int count = 0;
            if (statuses != null)
            {
                foreach (var item in statuses)
                {
                    Console.WriteLine($"{++count}: Id:{item.StatusId} : Status:{item.StatusName}");
                }
                return;
            }
        }

        // DB Fallback
        try
        {
            using var db = new AppDbContext();
            var list = db.Statuses.ToList();
            int count = 0;
            foreach (var item in list)
            {
                Console.WriteLine($"{++count}: Id:{item.StatusId} : Status:{item.StatusName}");
            }
        }
        catch { }
    }

    async Task GetPriorities()
    {
        var response = await ApiGetAsync("priority");
        if (response != null && response.IsSuccessStatusCode)
        {
            string content = await response.Content.ReadAsStringAsync();
            var priorities = JsonConvert.DeserializeObject<List<PriorityModel>>(content);
            int count = 0;
            if (priorities != null)
            {
                foreach (var item in priorities)
                {
                    Console.WriteLine($"{++count}: Id:{item.PriorityId} : Priority:{item.PriorityName}");
                }
                return;
            }
        }

        // DB Fallback
        try
        {
            using var db = new AppDbContext();
            var list = db.Priorities.ToList();
            int count = 0;
            foreach (var item in list)
            {
                Console.WriteLine($"{++count}: Id:{item.PriorityId} : Priority:{item.PriorityName}");
            }
        }
        catch { }
    }

    async Task GetIssueTypes()
    {
        var response = await ApiGetAsync("issuetype");
        if (response != null && response.IsSuccessStatusCode)
        {
            string content = await response.Content.ReadAsStringAsync();
            var issuetypes = JsonConvert.DeserializeObject<List<IssueTypeModel>>(content);
            int count = 0;
            if (issuetypes != null)
            {
                foreach (var item in issuetypes)
                {
                    Console.WriteLine($"{++count}: Id:{item.IssueTypeId} : IssueType:{item.IssueTypeName}");
                }
                return;
            }
        }

        // DB Fallback
        try
        {
            using var db = new AppDbContext();
            var list = db.IssueTypes.ToList();
            int count = 0;
            foreach (var item in list)
            {
                Console.WriteLine($"{++count}: Id:{item.IssueTypeId} : IssueType:{item.IssueTypeName}");
            }
        }
        catch { }
    }

    async Task GetDepartments()
    {
        var response = await ApiGetAsync("department");
        if (response != null && response.IsSuccessStatusCode)
        {
            string content = await response.Content.ReadAsStringAsync();
            var departments = JsonConvert.DeserializeObject<List<DepartmentModel>>(content);
            int count = 0;
            if (departments != null)
            {
                foreach (var item in departments)
                {
                    Console.WriteLine($"{++count}: Id:{item.DepartmentId} : Department:{item.DepartmentName}");
                }
                return;
            }
        }

        // DB Fallback
        try
        {
            using var db = new AppDbContext();
            var list = db.Departments.ToList();
            int count = 0;
            foreach (var item in list)
            {
                Console.WriteLine($"{++count}: Id:{item.DepartmentId} : Department:{item.DepartmentName}");
            }
        }
        catch { }
    }

    async Task GetStaff()
    {
        var response = await ApiGetAsync("staff");
        if (response != null && response.IsSuccessStatusCode)
        {
            string content = await response.Content.ReadAsStringAsync();
            var staffs = JsonConvert.DeserializeObject<List<StaffModel>>(content);
            int count = 0;
            if (staffs != null)
            {
                foreach (var item in staffs)
                {
                    Console.WriteLine($"{++count}: Id:{item.StaffId} : Name:{item.StaffName} : Email:{item.Email} : Phone:{item.Phone}");
                }
                return;
            }
        }

        // DB Fallback
        try
        {
            using var db = new AppDbContext();
            var list = db.Staff.ToList();
            int count = 0;
            foreach (var item in list)
            {
                Console.WriteLine($"{++count}: Id:{item.StaffId} : Name:{item.StaffName} : Email:{item.Email} : Phone:{item.Phone}");
            }
        }
        catch { }
    }
}
