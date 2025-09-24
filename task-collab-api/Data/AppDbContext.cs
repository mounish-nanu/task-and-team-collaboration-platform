using Microsoft.EntityFrameworkCore;
using TaskCollab.Api.Models;

namespace TaskCollab.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Workspace> Workspaces => Set<Workspace>();
        public DbSet<WorkspaceMember> WorkspaceMembers => Set<WorkspaceMember>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<TaskItem> Tasks => Set<TaskItem>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<TaskLabel> Labels => Set<TaskLabel>();
        public DbSet<TaskTaskLabel> TaskTaskLabels => Set<TaskTaskLabel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WorkspaceMember>()
                .HasIndex(x => new { x.WorkspaceId, x.UserId })
                .IsUnique();

            modelBuilder.Entity<TaskTaskLabel>()
                .HasKey(t => new { t.TaskId, t.TaskLabelId });

            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Email = "admin@example.com",
                FullName = "Admin User",
                Role = "Admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123")
            });
        }
    }
}
