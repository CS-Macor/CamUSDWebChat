using Microsoft.EntityFrameworkCore;
using WebChat.Data;
using WebChat.Models;

namespace WebChat.Services;

public class ChatService : IChatService

{
    private readonly ApplicationDbContext _context;

    public ChatService(ApplicationDbContext context)
    {
        _context = context;
    }

    //--------------------------------------------------
    // Get existing conversation or create new one
    //--------------------------------------------------

    public async Task<Conversation> GetOrCreateConversationAsync(
        string user1Id,
        string user2Id)
    {
        var conversation = await _context.Conversations

            .Include(c => c.Members)

            .FirstOrDefaultAsync(c =>

                c.Members.Any(m => m.UserId == user1Id)

                &&

                c.Members.Any(m => m.UserId == user2Id)

                &&

                c.Members.Count == 2);

        if (conversation != null)
            return conversation;

        conversation = new Conversation
        {
            CreatedDate = DateTime.UtcNow
        };

        _context.Conversations.Add(conversation);

        await _context.SaveChangesAsync();

        _context.ConversationMembers.AddRange(

            new ConversationMember
            {
                ConversationId = conversation.Id,
                UserId = user1Id,
                JoinedAt = DateTime.UtcNow
            },

            new ConversationMember
            {
                ConversationId = conversation.Id,
                UserId = user2Id,
                JoinedAt = DateTime.UtcNow
            });

        await _context.SaveChangesAsync();

        return conversation;
    }

    //--------------------------------------------------
    // Load chat history
    //--------------------------------------------------

    public async Task<List<Message>> GetMessagesAsync(
        int conversationId)
    {
        return await _context.Messages

            .Include(x => x.Sender)

            .Where(x => x.ConversationId == conversationId)

            .OrderBy(x => x.SentDate)

            .ToListAsync();
    }

    //--------------------------------------------------
    // Save one message
    //--------------------------------------------------

    public async Task<Message> SaveMessageAsync(
        int conversationId,
        string senderId,
        string text)
    {
        var message = new Message
        {
            ConversationId = conversationId,
            SenderId = senderId,
            Text = text,
            SentDate = DateTime.UtcNow,
            IsSeen = false
        };

        _context.Messages.Add(message);

        await _context.SaveChangesAsync();

        return message;
    }

}