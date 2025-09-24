using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskCollab.Api.Data;
using TaskCollab.Api.Models;

namespace TaskCollab.Api.Controllers
{
    [ApiController]
    [Route("api/workspaces/{workspaceId}/[controller]")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProjectsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> List(int workspaceId)
        {
            var items = await _db.Projects.Where(p => p.WorkspaceId == workspaceId).ToListAsync();
            return Ok(items);
        }

        [HttpPost]
        public async Task<IActionResult> Create(int workspaceId, ProjectCreate req)
        {
            var p = new Project { WorkspaceId = workspaceId, Name = req.Name, Description = req.Description };
            _db.Projects.Add(p);
            await _db.SaveChangesAsync();
            return Ok(p);
        }
    }
}
