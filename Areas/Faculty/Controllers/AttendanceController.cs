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
public class AttendanceController : Controller
{
    private readonly IRepository<FacultyEntity> _facultyRepository;
    private readonly IRepository<Course> _courseRepository;
    private readonly IRepository<Attendance> _attendanceRepository;
    private readonly ApplicationDbContext _context;

    public AttendanceController(
        IRepository<FacultyEntity> facultyRepository,
        IRepository<Course> courseRepository,
        IRepository<Attendance> attendanceRepository,
        ApplicationDbContext context)
    {
        _facultyRepository = facultyRepository;
        _courseRepository = courseRepository;
        _attendanceRepository = attendanceRepository;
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

    [HttpGet]
    public async Task<IActionResult> Mark(int courseId, DateTime? date)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var course = await _courseRepository.Query()
            .Include(c => c.Enrollments).ThenInclude(e => e.Student).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(c => c.Id == courseId && c.FacultyId == faculty.Id);

        if (course == null)
            return NotFound();

        var attendanceDate = (date ?? DateTime.Today).Date;
        var existingRecords = await _attendanceRepository.Query()
            .Where(a => a.CourseId == courseId && a.Date.Date == attendanceDate)
            .ToListAsync();

        var model = new MarkAttendanceViewModel
        {
            CourseId = course.Id,
            CourseName = $"{course.Code} - {course.Title}",
            Date = attendanceDate,
            Entries = course.Enrollments
                .Where(e => e.IsActive)
                .OrderBy(e => e.Student.User.LastName)
                .Select(e =>
                {
                    var existing = existingRecords.FirstOrDefault(a => a.StudentId == e.StudentId);
                    return new AttendanceEntryViewModel
                    {
                        StudentId = e.StudentId,
                        StudentName = e.Student.User.FullName,
                        Status = existing?.Status ?? Models.Enums.AttendanceStatus.Present,
                        Notes = existing?.Notes
                    };
                })
                .ToList()
        };

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Mark(MarkAttendanceViewModel model)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var course = await _courseRepository.Query()
            .FirstOrDefaultAsync(c => c.Id == model.CourseId && c.FacultyId == faculty.Id);

        if (course == null)
            return NotFound();

        var attendanceDate = model.Date.Date;
        var existingRecords = await _attendanceRepository.Query()
            .Where(a => a.CourseId == model.CourseId && a.Date.Date == attendanceDate)
            .ToListAsync();

        foreach (var entry in model.Entries)
        {
            var existing = existingRecords.FirstOrDefault(a => a.StudentId == entry.StudentId);
            if (existing != null)
            {
                existing.Status = entry.Status;
                existing.Notes = entry.Notes;
                existing.MarkedByFacultyId = faculty.Id;
                _attendanceRepository.Update(existing);
            }
            else
            {
                await _attendanceRepository.AddAsync(new Attendance
                {
                    StudentId = entry.StudentId,
                    CourseId = model.CourseId,
                    Date = attendanceDate,
                    Status = entry.Status,
                    Notes = entry.Notes,
                    MarkedByFacultyId = faculty.Id
                });
            }
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = "Attendance saved successfully.";
        return RedirectToAction(nameof(Records), new { courseId = model.CourseId });
    }

    public async Task<IActionResult> Records(int courseId)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var course = await _courseRepository.Query()
            .FirstOrDefaultAsync(c => c.Id == courseId && c.FacultyId == faculty.Id);

        if (course == null)
            return NotFound();

        var records = await _attendanceRepository.Query()
            .Include(a => a.Student).ThenInclude(s => s.User)
            .Where(a => a.CourseId == courseId)
            .OrderByDescending(a => a.Date)
            .ThenBy(a => a.Student.User.LastName)
            .ToListAsync();

        ViewBag.Course = course;
        return View(records);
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
