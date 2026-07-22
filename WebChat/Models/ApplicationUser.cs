using Microsoft.AspNetCore.Identity;

namespace WebChat.Models;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = "";

    public bool IsOnline { get; set; }

    public DateTime LastSeen { get; set; }

    public UserProfile? Profile { get; set; }
}