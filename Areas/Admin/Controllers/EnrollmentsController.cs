using ISMTCollegePortal.Data;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Repositories;
using ISMTCollegePortal.Services;
using ISMTCollegePortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Administrator,SuperAdmin")]
public class EnrollmentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IRepository<Enrollment> _enrollments;
    private readonly IPaginationService _pagination;
    private readonly IActivityLogService _activityLog;

    public EnrollmentsController(
        ApplicationDbContext context,
        IRepository<Enrollment> enrollments,
        IPaginationService pagination,
        IActivityLogService activityLog)
    {
        _context = context;
        _enrollments = enrollments;
        _pagination = pagination;
        _activityLog = activityLog;
    }

    public async Task<IActionResult> Index(string? search, int? studentId, int? courseId, bool? isActive, int page = 1, int pageSize = 10)
    {
        var query = _enrollments.Query()
            .Include(e => e.Student).ThenInclude(s => s.User)
            .Include(e => e.Course).ThenInclude(c => c.Department)
            .Include(e => e.Semester)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(e =>
                e.Student.StudentId.Contains(search) ||
                e.Student.User.FirstName.Contains(search) ||
                e.Student.User.LastName.Contains(search) ||
                e.Course.Code.Contains(search) ||
                e.Course.Title.Contains(search));
        }

        if (studentId.HasValue)
            query = query.Where(e => e.StudentId == studentId.Value);

        if (courseId.HasValue)
            query = query.Where(e => e.CourseId == courseId.Value);

        if (isActive.HasValue)
            query = query.Where(e => e.IsActive == isActive.Value);

        query = query.OrderByDescending(e => e.EnrolledAt);

        var result = await _pagination.ToPagedAsync(query, page, pageSize, search);
        ViewBag.Search = search;
        ViewBag.StudentId = studentId;
        ViewBag.CourseId = courseId;
        ViewBag.IsActive = isActive;
        return View(result);
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildFormViewModelAsync(new EnrollmentFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EnrollmentFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(await BuildFormViewModelAsync(model));

        if (await _enrollments.AnyAsync(e =>
            e.StudentId == model.StudentId &&
            e.CourseId == model.CourseId &&
            e.SemesterId == model.SemesterId))
        {
            ModelState.AddModelError(string.Empty, "This student is already enrolled in the selected course for this semester.");
            return View(await BuildFormViewModelAsync(model));
        }

        var enrollment = new Enrollment
        {
            StudentId = model.StudentId,
            CourseId = model.CourseId,
            SemesterId = model.SemesterId,
            EnrolledAt = DateTime.UtcNow,
            IsActive = true
        };

        await _enrollments.AddAsync(enrollment);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Enrollment Created", nameof(Enrollment), enrollment.Id);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var enrollment = await _enrollments.Query()
            .Include(e => e.Student).ThenInclude(s => s.User)
            .Include(e => e.Course)
            .Include(e => e.Semester)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (enrollment == null) return NotFound();
        return View(enrollment);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var enrollment = await _enrollments.GetByIdAsync(id);
        if (enrollment == null) return NotFound();

        _enrollments.Remove(enrollment);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Enrollment Deleted", nameof(Enrollment), id);

        return RedirectToAction(nameof(Index));
    }

    private async Task<EnrollmentFormViewModel> BuildFormViewModelAsync(EnrollmentFormViewModel model)
    {
        model.Students = await _context.Students
            .Include(s => s.User)
            .Where(s => s.IsActive)
            .OrderBy(s => s.User.LastName)
            .ToListAsync();

        model.Courses = await _context.Courses
            .Include(c => c.Department)
            .Where(c => c.IsActive)
            .OrderBy(c => c.Code)
            .ToListAsync();

        model.Semesters = await _context.Semesters
            .Where(s => s.IsActive)
            .OrderByDescending(s => s.StartDate)
            .ToListAsync();

        return model;
    }
}
