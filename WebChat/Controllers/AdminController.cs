using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using WebChat.Models;

namespace WebChat.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(
        UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    // Dashboard
    public IActionResult Index()
    {
        return View();
    }

    // List all users
    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users
            .OrderBy(x => x.Email)
            .ToListAsync();

        return View(users);
    }

    // User details
    public async Task<IActionResult> Details(string id)
    {
        if (string.IsNullOrEmpty(id))
            return NotFound();

        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        return View(user);
    }

    // Delete user
    [HttpPost]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        // Don't allow deleting yourself
        if (User.Identity?.Name == user.Email)
            return BadRequest("You cannot delete your own account.");

        await _userManager.DeleteAsync(user);

        return RedirectToAction(nameof(Users));
    }
}