using System.ComponentModel.DataAnnotations;

namespace WebChat.Models;

public class ChatHistory
{
    public int Id { get; set; }

    [Required]
    public string SenderId { get; set; } = string.Empty;

    [Required]
    public string ReceiverId { get; set; } = string.Empty;

    [Required]
    public string Message { get; set; } = string.Empty;

    public DateTime SentTime { get; set; } = DateTime.UtcNow;

    public bool IsSeen { get; set; } = false;

    // Navigation Properties
    public ApplicationUser? Sender { get; set; }

    public ApplicationUser? Receiver { get; set; }
}