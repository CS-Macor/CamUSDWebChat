namespace WebChat.Models;

public class AuditLog
{
    public int Id { get; set; }

    public string Action { get; set; } = "";

    public string UserId { get; set; } = "";

    public DateTime ActionDate { get; set; }
}