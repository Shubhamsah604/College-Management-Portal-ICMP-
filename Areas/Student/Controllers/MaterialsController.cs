using System.Security.Claims;
using ISMTCollegePortal.Models.Constants;
using StudentEntity = ISMTCollegePortal.Models.Entities.Student;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Repositories;
using ISMTCollegePortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Areas.Student.Controllers;

[Area("Student")]
[Authorize(Roles = RoleNames.Student)]
public class MaterialsController : Controller
{
    private readonly IRepository<StudentEntity> _studentRepository;
    private readonly IRepository<LearningMaterial> _materialRepository;
    private readonly IFileStorageService _fileStorageService;

    public MaterialsController(
        IRepository<StudentEntity> studentRepository,
        IRepository<LearningMaterial> materialRepository,
        IFileStorageService fileStorageService)
    {
        _studentRepository = studentRepository;
        _materialRepository = materialRepository;
        _fileStorageService = fileStorageService;
    }

    public async Task<IActionResult> Index()
    {
        var student = await GetCurrentStudentAsync();
        if (student == null)
            return NotFound();

        var courseIds = await _studentRepository.Query()
            .Where(s => s.Id == student.Id)
            .SelectMany(s => s.Enrollments)
            .Where(e => e.IsActive)
            .Select(e => e.CourseId)
            .ToListAsync();

        var materials = await _materialRepository.Query()
            .Include(m => m.Course)
            .Include(m => m.Faculty).ThenInclude(f => f.User)
            .Where(m => courseIds.Contains(m.CourseId) && m.IsPublished)
            .OrderByDescending(m => m.UploadedAt)
            .ToListAsync();

        return View(materials);
    }

    public async Task<IActionResult> Course(int courseId)
    {
        var student = await GetCurrentStudentAsync();
        if (student == null)
            return NotFound();

        var isEnrolled = await _studentRepository.Query()
            .Where(s => s.Id == student.Id)
            .SelectMany(s => s.Enrollments)
            .AnyAsync(e => e.CourseId == courseId && e.IsActive);

        if (!isEnrolled)
            return NotFound();

        var materials = await _materialRepository.Query()
            .Include(m => m.Course)
            .Include(m => m.Faculty).ThenInclude(f => f.User)
            .Where(m => m.CourseId == courseId && m.IsPublished)
            .OrderByDescending(m => m.UploadedAt)
            .ToListAsync();

        if (!materials.Any())
        {
            ViewBag.CourseId = courseId;
            return View(materials);
        }

        ViewBag.Course = materials.First().Course;
        return View(materials);
    }

    public async Task<IActionResult> Download(int id)
    {
        var student = await GetCurrentStudentAsync();
        if (student == null)
            return NotFound();

        var courseIds = await _studentRepository.Query()
            .Where(s => s.Id == student.Id)
            .SelectMany(s => s.Enrollments)
            .Where(e => e.IsActive)
            .Select(e => e.CourseId)
            .ToListAsync();

        var material = await _materialRepository.Query()
            .FirstOrDefaultAsync(m => m.Id == id && courseIds.Contains(m.CourseId) && m.IsPublished);

        if (material == null)
            return NotFound();

        if (!string.IsNullOrEmpty(material.ExternalUrl))
            return Redirect(material.ExternalUrl);

        if (string.IsNullOrEmpty(material.FilePath))
            return NotFound();

        return Redirect(_fileStorageService.GetFileUrl(material.FilePath));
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
