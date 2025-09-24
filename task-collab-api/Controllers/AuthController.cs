using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskCollab.Api.Data;
using TaskCollab.Api.Models;
using TaskCollab.Api.Services;

namespace TaskCollab.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IJwtService _jwt;
        public AuthController(AppDbContext db, IJwtService jwt)
        {
            _db = db; _jwt = jwt;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register(RegisterRequest req)
        {
            if (await _db.Users.AnyAsync(u => u.Email == req.Email))
                return BadRequest("Email already registered");
            var user = new User
            {
                Email = req.Email,
                FullName = req.FullName,
                Role = "Member",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            var token = _jwt.Generate(user);
            return new AuthResponse(token, user.Id, user.Email, user.FullName, user.Role);
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(LoginRequest req)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials");

            var token = _jwt.Generate(user);
            return new AuthResponse(token, user.Id, user.Email, user.FullName, user.Role);
        }
    }
}
