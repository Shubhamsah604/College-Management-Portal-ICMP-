using ISMTCollegePortal.Data;
using ISMTCollegePortal.Models.Constants;
using ISMTCollegePortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Areas.SuperAdmin.Controllers;

[Area("SuperAdmin")]
[Authorize(Roles = RoleNames.SuperAdmin)]
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReportsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var admissions = await _context.Admissions
            .Include(a => a.Department)
            .ToListAsync();

        var enrollments = await _context.Enrollments
            .Include(e => e.Course)
            .ThenInclude(c => c.Department)
            .ToListAsync();

        var model = new ReportsViewModel
        {
            TotalAdmissions = admissions.Count,
            TotalEnrollments = enrollments.Count,
            ActiveEnrollments = enrollments.Count(e => e.IsActive),
            AdmissionsByStatus = admissions
                .GroupBy(a => a.Status.ToString())
                .ToDictionary(g => g.Key, g => g.Count()),
            EnrollmentsByDepartment = enrollments
                .Where(e => e.IsActive)
                .GroupBy(e => e.Course.Department.Name)
                .ToDictionary(g => g.Key, g => g.Count()),
            AdmissionsByMonth = admissions
                .GroupBy(a => a.SubmittedAt.ToString("yyyy-MM"))
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Count()),
            EnrollmentsByMonth = enrollments
                .GroupBy(e => e.EnrolledAt.ToString("yyyy-MM"))
                .OrderBy(g => g.Key)
                .ToDictionary(g => g.Key, g => g.Count())
        };

        return View(model);
    }
}
