using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using WebChat.Data;
using WebChat.Models;
using WebChat.Services;

namespace WebChat.Controllers;

[Authorize]
public class ChatController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IChatService _chatService;

    public ChatController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IChatService chatService)
    {
        _context = context;
        _userManager = userManager;
        _chatService = chatService;
    }

    // Contact List
    public async Task<IActionResult> Index()
    {
        var currentUser = await _userManager.GetUserAsync(User);

        if (currentUser == null)
            return Challenge();

        var users = await _context.Users
            .Where(x => x.Id != currentUser.Id)
            .OrderBy(x => x.Email)
            .ToListAsync();

        return View(users);
    }

    // Private Chat
    public async Task<IActionResult> Private(string id)
    {
        var currentUser = await _userManager.GetUserAsync(User);

        if (currentUser == null)
            return Challenge();

        var receiver = await _userManager.FindByIdAsync(id);

        if (receiver == null)
            return NotFound();

        var conversation =
            await _chatService.GetOrCreateConversationAsync(
                currentUser.Id,
                receiver.Id);

        var messages =
            await _chatService.GetMessagesAsync(
                conversation.Id);

        ViewBag.Receiver = receiver;
        ViewBag.ConversationId = conversation.Id;

        return View(messages);
    }
}