using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskCollab.Api.Data;
using TaskCollab.Api.Models;

namespace TaskCollab.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WorkspacesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public WorkspacesController(AppDbContext db) => _db = db;

        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        [HttpGet]
        public async Task<IActionResult> Mine()
        {
            var wsIds = await _db.WorkspaceMembers
                .Where(m => m.UserId == UserId)
                .Select(m => m.WorkspaceId).ToListAsync();

            var owned = await _db.Workspaces.Where(w => w.OwnerId == UserId).Select(w => w.Id).ToListAsync();
            wsIds.AddRange(owned);

            var workspaces = await _db.Workspaces.Where(w => wsIds.Contains(w.Id)).ToListAsync();
            return Ok(workspaces);
        }

        [HttpPost]
        public async Task<IActionResult> Create(WorkspaceCreate req)
        {
            var ws = new Workspace { Name = req.Name, OwnerId = UserId };
            _db.Workspaces.Add(ws);
            await _db.SaveChangesAsync();
            _db.WorkspaceMembers.Add(new WorkspaceMember { WorkspaceId = ws.Id, UserId = UserId, Role = "Admin" });
            await _db.SaveChangesAsync();
            return Ok(ws);
        }

        [HttpPost("{id}/members")]
        public async Task<IActionResult> AddMember(int id, [FromBody] int userId)
        {
            if (!await _db.Workspaces.AnyAsync(w => w.Id == id)) return NotFound();
            if (await _db.WorkspaceMembers.AnyAsync(m => m.WorkspaceId == id && m.UserId == userId))
                return BadRequest("Already a member");
            _db.WorkspaceMembers.Add(new WorkspaceMember { WorkspaceId = id, UserId = userId, Role = "Member" });
            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
