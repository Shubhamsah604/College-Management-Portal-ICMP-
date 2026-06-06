using ISMTCollegePortal.Repositories;
using ISMTCollegePortal.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Controllers;

public class DepartmentsController : Controller
{
    private readonly IRepository<Department> _departments;

    public DepartmentsController(IRepository<Department> departments)
    {
        _departments = departments;
    }

    public async Task<IActionResult> Index()
    {
        var departments = await _departments.Query()
            .Include(d => d.Courses.Where(c => c.IsActive))
            .Include(d => d.FacultyMembers.Where(f => f.IsActive))
            .Where(d => d.IsActive)
            .ToListAsync();
        return View(departments);
    }

    public async Task<IActionResult> Details(int id)
    {
        var department = await _departments.Query()
            .Include(d => d.Courses.Where(c => c.IsActive))
            .Include(d => d.FacultyMembers.Where(f => f.IsActive)).ThenInclude(f => f.User)
            .FirstOrDefaultAsync(d => d.Id == id);
        if (department == null) return NotFound();
        return View(department);
    }
}
