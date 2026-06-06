using System.Security.Claims;
using ISMTCollegePortal.Models.Constants;
using ISMTCollegePortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ISMTCollegePortal.Areas.Student.Controllers;

[Area("Student")]
[Authorize(Roles = RoleNames.Student)]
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

        var model = await _dashboardService.GetStudentDashboardAsync(userId);
        return View(model);
    }
}
