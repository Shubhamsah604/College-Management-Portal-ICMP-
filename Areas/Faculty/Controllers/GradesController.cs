using System.Security.Claims;
using ISMTCollegePortal.Data;
using ISMTCollegePortal.Models.Constants;
using FacultyEntity = ISMTCollegePortal.Models.Entities.Faculty;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Repositories;
using ISMTCollegePortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Areas.Faculty.Controllers;

[Area("Faculty")]
[Authorize(Roles = RoleNames.Faculty)]
public class GradesController : Controller
{
    private readonly IRepository<FacultyEntity> _facultyRepository;
    private readonly IRepository<Course> _courseRepository;
    private readonly IRepository<Grade> _gradeRepository;
    private readonly ApplicationDbContext _context;

    public GradesController(
        IRepository<FacultyEntity> facultyRepository,
        IRepository<Course> courseRepository,
        IRepository<Grade> gradeRepository,
        ApplicationDbContext context)
    {
        _facultyRepository = facultyRepository;
        _courseRepository = courseRepository;
        _gradeRepository = gradeRepository;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var courses = await _courseRepository.Query()
            .Where(c => c.FacultyId == faculty.Id && c.IsActive)
            .OrderBy(c => c.Code)
            .ToListAsync();

        return View(courses);
    }

    public async Task<IActionResult> Course(int courseId)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var course = await _courseRepository.Query()
            .Include(c => c.Enrollments).ThenInclude(e => e.Student).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(c => c.Id == courseId && c.FacultyId == faculty.Id);

        if (course == null)
            return NotFound();

        var grades = await _gradeRepository.Query()
            .Include(g => g.Student).ThenInclude(s => s.User)
            .Where(g => g.CourseId == courseId)
            .OrderBy(g => g.Student.User.LastName)
            .ToListAsync();

        ViewBag.Grades = grades;
        return View(course);
    }

    [HttpGet]
    public async Task<IActionResult> Enter(int courseId, int studentId)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var course = await _courseRepository.Query()
            .Include(c => c.Enrollments).ThenInclude(e => e.Student).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(c => c.Id == courseId && c.FacultyId == faculty.Id);

        if (course == null)
            return NotFound();

        var enrollment = course.Enrollments.FirstOrDefault(e => e.StudentId == studentId && e.IsActive);
        if (enrollment == null)
            return NotFound();

        var existingGrade = await _gradeRepository.Query()
            .FirstOrDefaultAsync(g => g.CourseId == courseId && g.StudentId == studentId && g.GradeType == "Final");

        var model = new GradeFormViewModel
        {
            Id = existingGrade?.Id,
            StudentId = studentId,
            CourseId = courseId,
            StudentName = enrollment.Student.User.FullName,
            CourseName = $"{course.Code} - {course.Title}",
            GradeType = existingGrade?.GradeType ?? "Final",
            Score = existingGrade?.Score ?? 0,
            LetterGrade = existingGrade?.LetterGrade,
            Comments = existingGrade?.Comments
        };

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Enter(GradeFormViewModel model)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var course = await _courseRepository.Query()
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.Id == model.CourseId && c.FacultyId == faculty.Id);

        if (course == null)
            return NotFound();

        if (!course.Enrollments.Any(e => e.StudentId == model.StudentId && e.IsActive))
            return NotFound();

        if (!ModelState.IsValid)
            return View(model);

        if (model.Id.HasValue)
        {
            var grade = await _gradeRepository.Query()
                .FirstOrDefaultAsync(g => g.Id == model.Id.Value && g.CourseId == model.CourseId);

            if (grade == null)
                return NotFound();

            grade.GradeType = model.GradeType;
            grade.Score = model.Score;
            grade.LetterGrade = model.LetterGrade;
            grade.Comments = model.Comments;
            grade.EnteredByFacultyId = faculty.Id;
            grade.EnteredAt = DateTime.UtcNow;
            _gradeRepository.Update(grade);
        }
        else
        {
            var grade = new Grade
            {
                StudentId = model.StudentId,
                CourseId = model.CourseId,
                GradeType = model.GradeType,
                Score = model.Score,
                LetterGrade = model.LetterGrade,
                Comments = model.Comments,
                EnteredByFacultyId = faculty.Id
            };
            await _gradeRepository.AddAsync(grade);
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = "Grade saved successfully.";
        return RedirectToAction(nameof(Course), new { courseId = model.CourseId });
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
