namespace WebChat.Models;

public class ConversationMember
{
    public int Id { get; set; }

    // Foreign Key
    public int ConversationId { get; set; }

    public Conversation? Conversation { get; set; }

    // Foreign Key to AspNetUsers
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    // Audit Information
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

}