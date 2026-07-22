// using WebChat.Models;

// namespace WebChat.Services;

// public interface IChatService
// {
//     Task<Conversation> GetOrCreateConversationAsync(
//         string user1Id,
//         string user2Id);

//     Task<List<Message>> GetMessagesAsync(
//         int conversationId);

//     Task<Message> SaveMessageAsync(
//         int conversationId,
//         string senderId,
//         string text);
// }


using WebChat.Models;

namespace WebChat.Services;

public interface IChatService
{
    Task<Conversation> GetOrCreateConversationAsync(
        string user1Id,
        string user2Id);

    Task<List<Message>> GetMessagesAsync(
        int conversationId);

    Task<Message> SaveMessageAsync(
        int conversationId,
        string senderId,
        string text);
}