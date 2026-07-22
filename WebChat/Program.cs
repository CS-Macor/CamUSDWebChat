// using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
// using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;

using WebChat.Data;
using WebChat.Hubs;
using WebChat.Models;
using WebChat.Services;

var builder = WebApplication.CreateBuilder(args);

//
// Database
//
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Register Chat Service
builder.Services.AddScoped<IChatService, ChatService>();

//
// Identity
//
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;

    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

//
// SignalR
//
builder.Services.AddSignalR();

//
// MVC
//

builder.Services.AddControllersWithViews();

builder.Services.AddRazorPages();

var app = builder.Build();

//
// Create Roles + Admin User
//
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager =
        services.GetRequiredService<RoleManager<IdentityRole>>();

    var userManager =
        services.GetRequiredService<UserManager<ApplicationUser>>();

    string[] roles =
    {
        "Admin",
        "User"
    };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(
                new IdentityRole(role));
        }
    }

    //------------------------------------------
    // Default Admin
    //------------------------------------------

    string adminEmail = "admin@chat.com";

    string adminPassword = "Admin@123";

    var admin =
        await userManager.FindByEmailAsync(adminEmail);

    if (admin == null)
    {
        admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,

            // Custom Properties
            DisplayName = "System Administrator",
            IsOnline = false,
            LastSeen = DateTime.UtcNow
        };

        var result =
            await userManager.CreateAsync(
                admin,
                adminPassword);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(
                admin,
                "Admin");
        }
    }
}

//
// HTTP Pipeline
//
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

//
// MVC Route
//
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

//
// Razor Pages
//
app.MapRazorPages();

//
// SignalR Hub
//
app.MapHub<ChatHub>("/chatHub");

app.Run();

