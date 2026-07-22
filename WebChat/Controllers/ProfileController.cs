using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using WebChat.Data;
using WebChat.Models;

namespace WebChat.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Show profile
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
            return Challenge();

        var profile = await _context.UserProfiles
            .FirstOrDefaultAsync(p => p.UserId == user.Id);

        if (profile == null)
        {
            profile = new UserProfile
            {
                UserId = user.Id,
                FullName = user.DisplayName
            };

            _context.UserProfiles.Add(profile);
            await _context.SaveChangesAsync();
        }

        return View(profile);
    }

    // Save profile
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(UserProfile profile)
    {
        if (!ModelState.IsValid)
            return View(profile);

        var dbProfile = await _context.UserProfiles
            .FirstOrDefaultAsync(p => p.Id == profile.Id);

        if (dbProfile == null)
            return NotFound();

        dbProfile.FullName = profile.FullName;
        dbProfile.Gender = profile.Gender;
        dbProfile.Birthday = profile.Birthday;
        dbProfile.Address = profile.Address;
        dbProfile.Photo = profile.Photo;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Profile updated successfully.";

        return RedirectToAction(nameof(Index));
    }
}