using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Controllers;

public class CoursesController : Controller
{
    private readonly IRepository<Course> _courses;

    public CoursesController(IRepository<Course> courses)
    {
        _courses = courses;
    }

    public async Task<IActionResult> Index(string? search, int? departmentId)
    {
        var query = _courses.Query()
            .Include(c => c.Department)
            .Include(c => c.AssignedFaculty!).ThenInclude(f => f.User)
            .Where(c => c.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(c => c.Title.Contains(search) || c.Code.Contains(search));

        if (departmentId.HasValue)
            query = query.Where(c => c.DepartmentId == departmentId.Value);

        ViewBag.Search = search;
        ViewBag.DepartmentId = departmentId;
        return View(await query.OrderBy(c => c.Code).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var course = await _courses.Query()
            .Include(c => c.Department)
            .Include(c => c.AssignedFaculty!).ThenInclude(f => f.User)
            .Include(c => c.Semester)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (course == null) return NotFound();
        return View(course);
    }
}
