using System.Security.Claims;
using ISMTCollegePortal.Models.Constants;
using FacultyEntity = ISMTCollegePortal.Models.Entities.Faculty;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Areas.Faculty.Controllers;

[Area("Faculty")]
[Authorize(Roles = RoleNames.Faculty)]
public class CoursesController : Controller
{
    private readonly IRepository<FacultyEntity> _facultyRepository;
    private readonly IRepository<Course> _courseRepository;

    public CoursesController(IRepository<FacultyEntity> facultyRepository, IRepository<Course> courseRepository)
    {
        _facultyRepository = facultyRepository;
        _courseRepository = courseRepository;
    }

    public async Task<IActionResult> Index()
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var courses = await _courseRepository.Query()
            .Include(c => c.Department)
            .Include(c => c.Semester)
            .Include(c => c.Enrollments)
            .Where(c => c.FacultyId == faculty.Id && c.IsActive)
            .OrderBy(c => c.Code)
            .ToListAsync();

        return View(courses);
    }

    public async Task<IActionResult> Details(int id)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var course = await _courseRepository.Query()
            .Include(c => c.Department)
            .Include(c => c.Semester)
            .Include(c => c.Enrollments).ThenInclude(e => e.Student).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(c => c.Id == id && c.FacultyId == faculty.Id);

        if (course == null)
            return NotFound();

        return View(course);
    }

    private async Task<FacultyEntity?> GetCurrentFacultyAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return null;

        return await _facultyRepository.Query()
            .FirstOrDefaultAsync(f => f.UserId == userId && f.IsActive);
    }
}
