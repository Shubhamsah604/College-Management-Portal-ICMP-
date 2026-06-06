using ISMTCollegePortal.Models.Constants;
using ISMTCollegePortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ISMTCollegePortal.Areas.SuperAdmin.Controllers;

[Area("SuperAdmin")]
[Authorize(Roles = RoleNames.SuperAdmin)]
public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        var model = await _dashboardService.GetSuperAdminDashboardAsync();
        return View(model);
    }
}
