using ISMTCollegePortal.Models.Constants;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ISMTCollegePortal.Areas.SuperAdmin.Controllers;

[Area("SuperAdmin")]
[Authorize(Roles = RoleNames.SuperAdmin)]
public class RolesController : Controller
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public RolesController(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var roles = _roleManager.Roles.OrderBy(r => r.Name).ToList();
        var model = new List<RoleWithCountViewModel>();

        foreach (var role in roles)
        {
            var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);
            model.Add(new RoleWithCountViewModel
            {
                RoleName = role.Name!,
                UserCount = usersInRole.Count
            });
        }

        return View(model);
    }

    public async Task<IActionResult> Details(string roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
            return NotFound();

        var role = await _roleManager.FindByNameAsync(roleName);
        if (role == null)
            return NotFound();

        var users = await _userManager.GetUsersInRoleAsync(roleName);

        var model = new RoleUsersViewModel
        {
            RoleName = roleName,
            Users = users.OrderBy(u => u.LastName).ThenBy(u => u.FirstName).ToList()
        };

        return View(model);
    }
}
