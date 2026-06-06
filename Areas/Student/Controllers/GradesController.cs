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
public class GradesController : Controller
{
    private readonly IRepository<StudentEntity> _studentRepository;
    private readonly IRepository<Grade> _gradeRepository;

    public GradesController(IRepository<StudentEntity> studentRepository, IRepository<Grade> gradeRepository)
    {
        _studentRepository = studentRepository;
        _gradeRepository = gradeRepository;
    }

    public async Task<IActionResult> Index()
    {
        var student = await GetCurrentStudentAsync();
        if (student == null)
            return NotFound();

        var grades = await _gradeRepository.Query()
            .Include(g => g.Course).ThenInclude(c => c.Department)
            .Where(g => g.StudentId == student.Id)
            .OrderByDescending(g => g.EnteredAt)
            .ToListAsync();

        return View(grades);
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await GetCurrentStudentAsync();
        if (student == null)
            return NotFound();

        var grade = await _gradeRepository.Query()
            .Include(g => g.Course).ThenInclude(c => c.Department)
            .Include(g => g.EnteredByFaculty)
            .FirstOrDefaultAsync(g => g.Id == id && g.StudentId == student.Id);

        if (grade == null)
            return NotFound();

        return View(grade);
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
