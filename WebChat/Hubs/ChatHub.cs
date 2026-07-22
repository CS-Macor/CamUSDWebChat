using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using WebChat.Data;
using WebChat.Models;
using Microsoft.EntityFrameworkCore;

namespace WebChat.Hubs;

[Authorize]

public class ChatHub : Hub
{
    // ===========================
    // User Connected
    // ===========================
    private readonly ApplicationDbContext _context;
    public ChatHub(ApplicationDbContext context)
    {
        _context = context;
    }
    public override async Task OnConnectedAsync()
    {
        var userId = Context.UserIdentifier ?? "Unknown User";

        Console.WriteLine($"User Connected: {userId}");

        // TODO:
        // Update IsOnline = true in database
        // var userId = Context.UserIdentifier;

        if (!string.IsNullOrEmpty(userId))
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == userId);

            if (user != null)
            {
                user.IsOnline = true;
                user.LastSeen = DateTime.UtcNow;

                await _context.SaveChangesAsync();
            }
        }

        await base.OnConnectedAsync();
    }

    // ===========================
    // User Disconnected
    // ===========================
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.UserIdentifier ?? "Unknown User";

        Console.WriteLine($"User Disconnected: {userId}");

        // TODO:
        // Update IsOnline = false in database
        // var userId = Context.UserIdentifier;

        if (!string.IsNullOrEmpty(userId))
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Id == userId);

            if (user != null)
            {
                user.IsOnline = false;
                user.LastSeen = DateTime.UtcNow;

                await _context.SaveChangesAsync();
            }
        }

        await base.OnDisconnectedAsync(exception);
    }

    // ===========================
    // Private Message
    // ===========================
    public async Task SendPrivateMessage(
        string receiverId,
        string message)
    {
        var senderId = Context.UserIdentifier;

        if (string.IsNullOrEmpty(senderId))
        {
            throw new HubException("User is not authenticated.");
        }

        // Save into database
        _context.ChatHistories.Add(new ChatHistory
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Message = message,
            SentTime = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        // Send to receiver
        await Clients.User(receiverId)
                .SendAsync(
                    "ReceivePrivateMessage",
                    senderId,
                    message);


        // Send back to sender
        await Clients.Caller
            .SendAsync(
                    "ReceivePrivateMessage",
                senderId,
                message);
    }

    // ===========================
    // Join Group
    // ===========================
    public async Task JoinGroup(string groupName)
    {
        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            groupName);

        await Clients.Caller.SendAsync(
            "GroupJoined",
            groupName);
    }

    // ===========================
    // Leave Group
    // ===========================
    public async Task LeaveGroup(string groupName)
    {
        await Groups.RemoveFromGroupAsync(
            Context.ConnectionId,
            groupName);

        await Clients.Caller.SendAsync(
            "GroupLeft",
            groupName);
    }

    // ===========================
    // Group Message
    // ===========================
    public async Task SendGroupMessage(
        string groupName,
        string message)
    {
        var senderId = Context.UserIdentifier;

        if (string.IsNullOrEmpty(senderId))
        {
            throw new HubException("User is not authenticated.");
        }

        // TODO:
        // Save group message to database

        await Clients.Group(groupName)
            .SendAsync(
                "ReceiveGroupMessage",
                senderId,
                message);
    }

    // ===========================
    // Typing Indicator
    // ===========================
    public async Task Typing(string receiverId)
    {
        var senderId = Context.UserIdentifier;

        if (string.IsNullOrEmpty(senderId))
            return;

        await Clients.User(receiverId)
            .SendAsync(
                "UserTyping",
                senderId);
    }

    // ===========================
    // Message Seen
    // ===========================
    public Task MessageSeen(int messageId)
    {
        // TODO:
        // Update IsRead = true in database

        Console.WriteLine($"Message Seen: {messageId}");

        return Task.CompletedTask;
    }

    // ===========================
    // Broadcast Message (Admin Only)
    // ===========================
    public async Task BroadcastMessage(string message)
    {

        if (Context.User?.IsInRole("Admin") != true)
        {
            throw new HubException("Access denied.");
        }

        await Clients.All.SendAsync(
            "ReceiveBroadcast",
            message);
    }
}