namespace WebChat.Models;

public class Conversation
{
    public int Id { get; set; }


    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public ICollection<ConversationMember> Members
        = new List<ConversationMember>();

    public ICollection<Message> Messages
        = new List<Message>();
}