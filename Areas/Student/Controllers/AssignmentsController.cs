using System.Security.Claims;
using ISMTCollegePortal.Data;
using ISMTCollegePortal.Models.Constants;
using StudentEntity = ISMTCollegePortal.Models.Entities.Student;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Repositories;
using ISMTCollegePortal.Services;
using ISMTCollegePortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Areas.Student.Controllers;

[Area("Student")]
[Authorize(Roles = RoleNames.Student)]
public class AssignmentsController : Controller
{
    private readonly IRepository<StudentEntity> _studentRepository;
    private readonly IRepository<Assignment> _assignmentRepository;
    private readonly IRepository<AssignmentSubmission> _submissionRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly ApplicationDbContext _context;

    public AssignmentsController(
        IRepository<StudentEntity> studentRepository,
        IRepository<Assignment> assignmentRepository,
        IRepository<AssignmentSubmission> submissionRepository,
        IFileStorageService fileStorageService,
        ApplicationDbContext context)
    {
        _studentRepository = studentRepository;
        _assignmentRepository = assignmentRepository;
        _submissionRepository = submissionRepository;
        _fileStorageService = fileStorageService;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var student = await GetCurrentStudentAsync();
        if (student == null)
            return NotFound();

        var courseIds = await _context.Enrollments
            .Where(e => e.StudentId == student.Id && e.IsActive)
            .Select(e => e.CourseId)
            .ToListAsync();

        var assignments = await _assignmentRepository.Query()
            .Include(a => a.Course)
            .Where(a => courseIds.Contains(a.CourseId) && a.IsPublished)
            .OrderByDescending(a => a.DueDate)
            .ToListAsync();

        var submissionIds = await _submissionRepository.Query()
            .Where(s => s.StudentId == student.Id)
            .Select(s => s.AssignmentId)
            .ToListAsync();

        ViewBag.SubmittedAssignmentIds = submissionIds;
        return View(assignments);
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await GetCurrentStudentAsync();
        if (student == null)
            return NotFound();

        var assignment = await GetStudentAssignmentAsync(student, id);
        if (assignment == null)
            return NotFound();

        var existingSubmission = await _submissionRepository.Query()
            .FirstOrDefaultAsync(s => s.AssignmentId == id && s.StudentId == student.Id);

        var model = new StudentAssignmentSubmissionViewModel
        {
            AssignmentId = assignment.Id,
            Assignment = assignment,
            ExistingSubmission = existingSubmission,
            SubmissionText = existingSubmission?.SubmissionText
        };

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(StudentAssignmentSubmissionViewModel model)
    {
        var student = await GetCurrentStudentAsync();
        if (student == null)
            return NotFound();

        var assignment = await GetStudentAssignmentAsync(student, model.AssignmentId);
        if (assignment == null)
            return NotFound();

        if (string.IsNullOrWhiteSpace(model.SubmissionText) && model.File == null)
            ModelState.AddModelError(string.Empty, "Please provide submission text or upload a file.");

        if (!ModelState.IsValid)
        {
            model.Assignment = assignment;
            model.ExistingSubmission = await _submissionRepository.Query()
                .FirstOrDefaultAsync(s => s.AssignmentId == model.AssignmentId && s.StudentId == student.Id);
            return View(nameof(Details), model);
        }

        var submission = await _submissionRepository.Query()
            .FirstOrDefaultAsync(s => s.AssignmentId == model.AssignmentId && s.StudentId == student.Id);

        if (submission == null)
        {
            submission = new AssignmentSubmission
            {
                AssignmentId = model.AssignmentId,
                StudentId = student.Id,
                SubmissionText = model.SubmissionText,
                SubmittedAt = DateTime.UtcNow
            };
            await _submissionRepository.AddAsync(submission);
        }
        else
        {
            submission.SubmissionText = model.SubmissionText;
            submission.SubmittedAt = DateTime.UtcNow;
            submission.IsGraded = false;
            submission.Score = null;
            submission.Feedback = null;
            submission.GradedAt = null;
            _submissionRepository.Update(submission);
        }

        if (model.File != null)
        {
            if (!string.IsNullOrEmpty(submission.FilePath))
                await _fileStorageService.DeleteFileAsync(submission.FilePath);

            var (filePath, fileName) = await _fileStorageService.SaveFileAsync(model.File, "submissions");
            submission.FilePath = filePath;
            submission.FileName = fileName;
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = "Assignment submitted successfully.";
        return RedirectToAction(nameof(Details), new { id = model.AssignmentId });
    }

    private async Task<StudentEntity?> GetCurrentStudentAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return null;

        return await _studentRepository.Query()
            .FirstOrDefaultAsync(s => s.UserId == userId && s.IsActive);
    }

    private async Task<Assignment?> GetStudentAssignmentAsync(StudentEntity student, int assignmentId)
    {
        var courseIds = await _context.Enrollments
            .Where(e => e.StudentId == student.Id && e.IsActive)
            .Select(e => e.CourseId)
            .ToListAsync();

        return await _assignmentRepository.Query()
            .Include(a => a.Course)
            .FirstOrDefaultAsync(a => a.Id == assignmentId && courseIds.Contains(a.CourseId) && a.IsPublished);
    }
}
