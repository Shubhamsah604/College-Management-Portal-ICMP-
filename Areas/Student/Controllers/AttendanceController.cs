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
public class AttendanceController : Controller
{
    private readonly IRepository<StudentEntity> _studentRepository;
    private readonly IRepository<Attendance> _attendanceRepository;

    public AttendanceController(
        IRepository<StudentEntity> studentRepository,
        IRepository<Attendance> attendanceRepository)
    {
        _studentRepository = studentRepository;
        _attendanceRepository = attendanceRepository;
    }

    public async Task<IActionResult> Index()
    {
        var student = await GetCurrentStudentAsync();
        if (student == null)
            return NotFound();

        var records = await _attendanceRepository.Query()
            .Include(a => a.Course)
            .Where(a => a.StudentId == student.Id)
            .OrderByDescending(a => a.Date)
            .ThenBy(a => a.Course.Code)
            .ToListAsync();

        return View(records);
    }

    public async Task<IActionResult> Course(int courseId)
    {
        var student = await GetCurrentStudentAsync();
        if (student == null)
            return NotFound();

        var records = await _attendanceRepository.Query()
            .Include(a => a.Course)
            .Where(a => a.StudentId == student.Id && a.CourseId == courseId)
            .OrderByDescending(a => a.Date)
            .ToListAsync();

        if (!records.Any())
            return NotFound();

        ViewBag.Course = records.First().Course;
        return View(records);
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
