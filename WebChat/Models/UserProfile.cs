namespace WebChat.Models;

public class UserProfile
{
    public int Id { get; set; }

    public string FullName { get; set; } = "";

    public string Gender { get; set; } = "";

    public DateTime Birthday { get; set; }

    public string Photo { get; set; } = "";

    public string Address { get; set; } = "";

    public string UserId { get; set; } = "";

    public ApplicationUser? User { get; set; }
}