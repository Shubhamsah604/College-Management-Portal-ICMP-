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
public class AssignmentsController : Controller
{
    private readonly IRepository<FacultyEntity> _facultyRepository;
    private readonly IRepository<Course> _courseRepository;
    private readonly IRepository<Assignment> _assignmentRepository;
    private readonly IRepository<AssignmentSubmission> _submissionRepository;
    private readonly ApplicationDbContext _context;

    public AssignmentsController(
        IRepository<FacultyEntity> facultyRepository,
        IRepository<Course> courseRepository,
        IRepository<Assignment> assignmentRepository,
        IRepository<AssignmentSubmission> submissionRepository,
        ApplicationDbContext context)
    {
        _facultyRepository = facultyRepository;
        _courseRepository = courseRepository;
        _assignmentRepository = assignmentRepository;
        _submissionRepository = submissionRepository;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var assignments = await _assignmentRepository.Query()
            .Include(a => a.Course)
            .Where(a => a.FacultyId == faculty.Id)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return View(assignments);
    }

    public async Task<IActionResult> Details(int id)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var assignment = await _assignmentRepository.Query()
            .Include(a => a.Course)
            .Include(a => a.Submissions).ThenInclude(s => s.Student).ThenInclude(st => st.User)
            .FirstOrDefaultAsync(a => a.Id == id && a.FacultyId == faculty.Id);

        if (assignment == null)
            return NotFound();

        return View(assignment);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var model = new AssignmentFormViewModel
        {
            Courses = await GetFacultyCoursesAsync(faculty.Id)
        };

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AssignmentFormViewModel model)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        model.Courses = await GetFacultyCoursesAsync(faculty.Id);
        if (!model.Courses.Any(c => c.Id == model.CourseId))
            ModelState.AddModelError(nameof(model.CourseId), "Invalid course selection.");

        if (!ModelState.IsValid)
            return View(model);

        var assignment = new Assignment
        {
            CourseId = model.CourseId,
            FacultyId = faculty.Id,
            Title = model.Title,
            Description = model.Description,
            DueDate = model.DueDate,
            MaxPoints = model.MaxPoints,
            IsPublished = model.IsPublished
        };

        await _assignmentRepository.AddAsync(assignment);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Assignment created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var assignment = await _assignmentRepository.Query()
            .FirstOrDefaultAsync(a => a.Id == id && a.FacultyId == faculty.Id);

        if (assignment == null)
            return NotFound();

        var model = new AssignmentFormViewModel
        {
            Id = assignment.Id,
            CourseId = assignment.CourseId,
            Title = assignment.Title,
            Description = assignment.Description,
            DueDate = assignment.DueDate,
            MaxPoints = assignment.MaxPoints,
            IsPublished = assignment.IsPublished,
            Courses = await GetFacultyCoursesAsync(faculty.Id)
        };

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AssignmentFormViewModel model)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        if (id != model.Id)
            return BadRequest();

        model.Courses = await GetFacultyCoursesAsync(faculty.Id);
        if (!model.Courses.Any(c => c.Id == model.CourseId))
            ModelState.AddModelError(nameof(model.CourseId), "Invalid course selection.");

        if (!ModelState.IsValid)
            return View(model);

        var assignment = await _assignmentRepository.Query()
            .FirstOrDefaultAsync(a => a.Id == id && a.FacultyId == faculty.Id);

        if (assignment == null)
            return NotFound();

        assignment.CourseId = model.CourseId;
        assignment.Title = model.Title;
        assignment.Description = model.Description;
        assignment.DueDate = model.DueDate;
        assignment.MaxPoints = model.MaxPoints;
        assignment.IsPublished = model.IsPublished;

        _assignmentRepository.Update(assignment);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Assignment updated successfully.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var assignment = await _assignmentRepository.Query()
            .FirstOrDefaultAsync(a => a.Id == id && a.FacultyId == faculty.Id);

        if (assignment == null)
            return NotFound();

        _assignmentRepository.Remove(assignment);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Assignment deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Submissions(int id)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var assignment = await _assignmentRepository.Query()
            .Include(a => a.Course)
            .Include(a => a.Submissions).ThenInclude(s => s.Student).ThenInclude(st => st.User)
            .FirstOrDefaultAsync(a => a.Id == id && a.FacultyId == faculty.Id);

        if (assignment == null)
            return NotFound();

        return View(assignment);
    }

    [HttpGet]
    public async Task<IActionResult> Grade(int submissionId)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var submission = await _submissionRepository.Query()
            .Include(s => s.Assignment)
            .Include(s => s.Student).ThenInclude(st => st.User)
            .FirstOrDefaultAsync(s => s.Id == submissionId && s.Assignment.FacultyId == faculty.Id);

        if (submission == null)
            return NotFound();

        var model = new GradeSubmissionViewModel
        {
            SubmissionId = submission.Id,
            Score = submission.Score ?? 0,
            Feedback = submission.Feedback
        };

        ViewBag.Submission = submission;
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Grade(GradeSubmissionViewModel model)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var submission = await _submissionRepository.Query()
            .Include(s => s.Assignment)
            .FirstOrDefaultAsync(s => s.Id == model.SubmissionId && s.Assignment.FacultyId == faculty.Id);

        if (submission == null)
            return NotFound();

        if (model.Score < 0 || model.Score > submission.Assignment.MaxPoints)
            ModelState.AddModelError(nameof(model.Score), $"Score must be between 0 and {submission.Assignment.MaxPoints}.");

        if (!ModelState.IsValid)
        {
            ViewBag.Submission = submission;
            return View(model);
        }

        submission.Score = model.Score;
        submission.Feedback = model.Feedback;
        submission.IsGraded = true;
        submission.GradedAt = DateTime.UtcNow;

        _submissionRepository.Update(submission);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Submission graded successfully.";
        return RedirectToAction(nameof(Submissions), new { id = submission.AssignmentId });
    }

    private async Task<FacultyEntity?> GetCurrentFacultyAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return null;

        return await _facultyRepository.Query()
            .FirstOrDefaultAsync(f => f.UserId == userId && f.IsActive);
    }

    private async Task<List<Course>> GetFacultyCoursesAsync(int facultyId) =>
        await _courseRepository.Query()
            .Where(c => c.FacultyId == facultyId && c.IsActive)
            .OrderBy(c => c.Code)
            .ToListAsync();
}
