namespace WebChat.Models;

public class UserStatus
{
    public int Id { get; set; }

    public string UserId { get; set; } = "";

    public ApplicationUser? User { get; set; }

    public string Status { get; set; } = "";
}