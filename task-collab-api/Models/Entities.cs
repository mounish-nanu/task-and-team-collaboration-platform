using System.ComponentModel.DataAnnotations;

namespace TaskCollab.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        [EmailAddress] public string Email { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "Member";
        public string PasswordHash { get; set; } = "";
    }

    public class Workspace
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int OwnerId { get; set; }
    }

    public class WorkspaceMember
    {
        public int Id { get; set; }
        public int WorkspaceId { get; set; }
        public int UserId { get; set; }
        public string Role { get; set; } = "Member"; // Member/Admin per workspace
    }

    public class Project
    {
        public int Id { get; set; }
        public int WorkspaceId { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
    }

    public enum TaskStatus { Backlog, InProgress, Review, Done }
    public enum TaskPriority { Low, Medium, High, Critical }

    public class TaskItem
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public TaskStatus Status { get; set; } = TaskStatus.Backlog;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        public DateTime? DueDate { get; set; }
        public int? AssigneeId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class Comment
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public int AuthorId { get; set; }
        public string Body { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class TaskLabel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Color { get; set; } = "#888888";
    }

    public class TaskTaskLabel
    {
        public int TaskId { get; set; }
        public int TaskLabelId { get; set; }
    }
}
