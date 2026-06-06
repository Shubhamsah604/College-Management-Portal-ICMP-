using ISMTCollegePortal.Data;
using ISMTCollegePortal.Models.Constants;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Areas.SuperAdmin.Controllers;

[Area("SuperAdmin")]
[Authorize(Roles = RoleNames.SuperAdmin)]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public UsersController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _context.Users.OrderBy(u => u.LastName).ThenBy(u => u.FirstName).ToListAsync();
        var model = new List<UserWithRolesViewModel>();

        foreach (var user in users)
        {
            model.Add(new UserWithRolesViewModel
            {
                User = user,
                Roles = await _userManager.GetRolesAsync(user)
            });
        }

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        user.IsActive = !user.IsActive;
        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            TempData["Error"] = "Failed to update user status.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Success"] = $"User {(user.IsActive ? "activated" : "deactivated")} successfully.";
        return RedirectToAction(nameof(Index));
    }
}
