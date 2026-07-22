using System.ComponentModel.DataAnnotations;

namespace WebChat.Models;

public class Message
{
    public int Id { get; set; }

    public int ConversationId { get; set; }

    public Conversation? Conversation { get; set; }

    public string SenderId { get; set; } = string.Empty;

    public ApplicationUser? Sender { get; set; }

    [Required]
    public string Text { get; set; } = string.Empty;

    public DateTime SentDate { get; set; } = DateTime.UtcNow;

    // NEW
    public bool IsSeen { get; set; } = false;
}