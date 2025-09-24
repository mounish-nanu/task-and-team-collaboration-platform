using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskCollab.Api.Data;
using TaskCollab.Api.Models;

namespace TaskCollab.Api.Controllers
{
    [ApiController]
    [Route("api")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TasksController(AppDbContext db) => _db = db;

        [HttpGet("projects/{projectId}/tasks")]
        public async Task<IActionResult> List(int projectId, [FromQuery] TaskStatus? status, [FromQuery] int? assignee, [FromQuery] int? label)
        {
            var q = _db.Tasks.AsQueryable().Where(t => t.ProjectId == projectId);
            if (status.HasValue) q = q.Where(t => t.Status == status);
            if (assignee.HasValue) q = q.Where(t => t.AssigneeId == assignee);
            if (label.HasValue)
            {
                q = from t in q
                    join tl in _db.TaskTaskLabels on t.Id equals tl.TaskId
                    where tl.TaskLabelId == label
                    select t;
            }
            var res = await q.OrderBy(t => t.Id).ToListAsync();
            return Ok(res);
        }

        [HttpPost("projects/{projectId}/tasks")]
        public async Task<IActionResult> Create(int projectId, TaskCreate req)
        {
            var t = new TaskItem
            {
                ProjectId = projectId,
                Title = req.Title,
                Description = req.Description,
                Priority = req.Priority,
                DueDate = req.DueDate,
                AssigneeId = req.AssigneeId
            };
            _db.Tasks.Add(t);
            await _db.SaveChangesAsync();
            return Ok(t);
        }

        [HttpGet("tasks/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var t = await _db.Tasks.FindAsync(id);
            return t == null ? NotFound() : Ok(t);
        }

        [HttpPut("tasks/{id}")]
        public async Task<IActionResult> Update(int id, TaskUpdate req)
        {
            var t = await _db.Tasks.FindAsync(id);
            if (t == null) return NotFound();
            if (req.Title != null) t.Title = req.Title;
            if (req.Description != null) t.Description = req.Description;
            if (req.Status.HasValue) t.Status = req.Status.Value;
            if (req.Priority.HasValue) t.Priority = req.Priority.Value;
            if (req.DueDate.HasValue) t.DueDate = req.DueDate;
            if (req.AssigneeId.HasValue) t.AssigneeId = req.AssigneeId;
            t.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(t);
        }

        [HttpPatch("tasks/{id}/move")]
        public async Task<IActionResult> Move(int id, MoveTaskRequest req)
        {
            var t = await _db.Tasks.FindAsync(id);
            if (t == null) return NotFound();
            t.Status = req.Status;
            t.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(t);
        }

        [HttpPost("tasks/{id}/comments")]
        public async Task<IActionResult> Comment(int id, CommentCreate req)
        {
            if (!await _db.Tasks.AnyAsync(t => t.Id == id)) return NotFound();
            var c = new Comment { TaskId = id, AuthorId = 1, Body = req.Body };
            _db.Comments.Add(c);
            await _db.SaveChangesAsync();
            return Ok(c);
        }
    }
}
