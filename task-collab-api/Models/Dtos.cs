namespace TaskCollab.Api.Models
{
    public record RegisterRequest(string Email, string FullName, string Password);
    public record LoginRequest(string Email, string Password);
    public record AuthResponse(string Token, int UserId, string Email, string FullName, string Role);

    public record WorkspaceCreate(string Name);
    public record ProjectCreate(string Name, string? Description);
    public record TaskCreate(string Title, string? Description, TaskPriority Priority, DateTime? DueDate, int? AssigneeId);
    public record TaskUpdate(string? Title, string? Description, TaskStatus? Status, TaskPriority? Priority, DateTime? DueDate, int? AssigneeId);
    public record MoveTaskRequest(TaskStatus Status);
    public record CommentCreate(string Body);
    public record LabelCreate(string Name, string Color);
}
