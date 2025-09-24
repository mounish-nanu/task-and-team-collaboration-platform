using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskCollab.Api.Data;
using TaskCollab.Api.Models;

namespace TaskCollab.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LabelsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public LabelsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> List() => Ok(await _db.Labels.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create(LabelCreate req)
        {
            var l = new TaskLabel { Name = req.Name, Color = req.Color };
            _db.Labels.Add(l);
            await _db.SaveChangesAsync();
            return Ok(l);
        }
    }
}
