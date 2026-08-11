using IssueTracker.Database.AppDbContextModels;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.WebApi.Controllers;

  [Route("api/[controller]")]
    [ApiController]

    public class StatusController : ControllerBase
    {
        private readonly AppDbContext _db;

        public StatusController()
        {
            _db = new AppDbContext();
        }

        [HttpGet]
        public IActionResult GetStatuses()
        {
            var data = _db.Statuses.ToList();

            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult GetStatus(int id) 
        { 
            var status = _db.Statuses.FirstOrDefault(x => x.StatusId == id);

            if (status is null)
            {
                return NotFound("Status not found!");
            }
            return Ok(status);
        }

}

