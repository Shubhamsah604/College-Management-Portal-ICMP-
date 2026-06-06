using System.Security.Claims;
using ISMTCollegePortal.Models.Constants;
using ISMTCollegePortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ISMTCollegePortal.Areas.Faculty.Controllers;

[Area("Faculty")]
[Authorize(Roles = RoleNames.Faculty)]
public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Challenge();

        var model = await _dashboardService.GetFacultyDashboardAsync(userId);
        return View(model);
    }
}
