using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebChat.Models;

namespace WebChat.Controllers;

[Authorize]
public class ContactController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ContactController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var currentUser = await _userManager.GetUserAsync(User);

        if (currentUser == null)
        {
            return Challenge();
        }

        var contacts = await _userManager.Users
            .Where(u => u.Id != currentUser.Id)
            .OrderByDescending(u => u.IsOnline)
            .ThenBy(u => u.DisplayName)
            .ToListAsync();

        return View(contacts);
    }
}