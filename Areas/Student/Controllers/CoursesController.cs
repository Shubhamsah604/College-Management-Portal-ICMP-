using System.Security.Claims;
using ISMTCollegePortal.Models.Constants;
using StudentEntity = ISMTCollegePortal.Models.Entities.Student;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Areas.Student.Controllers;

[Area("Student")]
[Authorize(Roles = RoleNames.Student)]
public class CoursesController : Controller
{
    private readonly IRepository<StudentEntity> _studentRepository;
    private readonly IRepository<Course> _courseRepository;

    public CoursesController(IRepository<StudentEntity> studentRepository, IRepository<Course> courseRepository)
    {
        _studentRepository = studentRepository;
        _courseRepository = courseRepository;
    }

    public async Task<IActionResult> Index()
    {
        var student = await GetCurrentStudentAsync();
        if (student == null)
            return NotFound();

        var enrollments = await _studentRepository.Query()
            .Where(s => s.Id == student.Id)
            .SelectMany(s => s.Enrollments)
            .Include(e => e.Course).ThenInclude(c => c.Department)
            .Include(e => e.Course).ThenInclude(c => c.AssignedFaculty!).ThenInclude(f => f.User)
            .Include(e => e.Semester)
            .Where(e => e.IsActive)
            .OrderBy(e => e.Course.Code)
            .ToListAsync();

        return View(enrollments);
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await GetCurrentStudentAsync();
        if (student == null)
            return NotFound();

        var course = await _courseRepository.Query()
            .Include(c => c.Department)
            .Include(c => c.Semester)
            .Include(c => c.AssignedFaculty!).ThenInclude(f => f.User)
            .Include(c => c.Assignments)
            .Include(c => c.LearningMaterials)
            .FirstOrDefaultAsync(c => c.Id == id && c.Enrollments.Any(e => e.StudentId == student.Id && e.IsActive));

        if (course == null)
            return NotFound();

        return View(course);
    }

    private async Task<StudentEntity?> GetCurrentStudentAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return null;

        return await _studentRepository.Query()
            .FirstOrDefaultAsync(s => s.UserId == userId && s.IsActive);
    }
}
