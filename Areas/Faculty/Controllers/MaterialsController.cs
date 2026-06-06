using System.Security.Claims;
using ISMTCollegePortal.Data;
using ISMTCollegePortal.Models.Constants;
using FacultyEntity = ISMTCollegePortal.Models.Entities.Faculty;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Repositories;
using ISMTCollegePortal.Services;
using ISMTCollegePortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Areas.Faculty.Controllers;

[Area("Faculty")]
[Authorize(Roles = RoleNames.Faculty)]
public class MaterialsController : Controller
{
    private readonly IRepository<FacultyEntity> _facultyRepository;
    private readonly IRepository<Course> _courseRepository;
    private readonly IRepository<LearningMaterial> _materialRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly ApplicationDbContext _context;

    public MaterialsController(
        IRepository<FacultyEntity> facultyRepository,
        IRepository<Course> courseRepository,
        IRepository<LearningMaterial> materialRepository,
        IFileStorageService fileStorageService,
        ApplicationDbContext context)
    {
        _facultyRepository = facultyRepository;
        _courseRepository = courseRepository;
        _materialRepository = materialRepository;
        _fileStorageService = fileStorageService;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var materials = await _materialRepository.Query()
            .Include(m => m.Course)
            .Where(m => m.FacultyId == faculty.Id)
            .OrderByDescending(m => m.UploadedAt)
            .ToListAsync();

        return View(materials);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var model = new FacultyMaterialFormViewModel
        {
            Courses = await GetFacultyCoursesAsync(faculty.Id)
        };

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FacultyMaterialFormViewModel model)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        model.Courses = await GetFacultyCoursesAsync(faculty.Id);
        if (!model.Courses.Any(c => c.Id == model.CourseId))
            ModelState.AddModelError(nameof(model.CourseId), "Invalid course selection.");

        if (model.File == null && string.IsNullOrWhiteSpace(model.ExternalUrl))
            ModelState.AddModelError(nameof(model.File), "Please upload a file or provide an external URL.");

        if (!ModelState.IsValid)
            return View(model);

        var material = new LearningMaterial
        {
            CourseId = model.CourseId,
            FacultyId = faculty.Id,
            Title = model.Title,
            Description = model.Description,
            MaterialType = model.MaterialType,
            ExternalUrl = model.ExternalUrl,
            IsPublished = model.IsPublished
        };

        if (model.File != null)
        {
            var (filePath, fileName) = await _fileStorageService.SaveFileAsync(model.File, "materials");
            material.FilePath = filePath;
            material.FileName = fileName;
        }

        await _materialRepository.AddAsync(material);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Learning material uploaded successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var material = await _materialRepository.Query()
            .FirstOrDefaultAsync(m => m.Id == id && m.FacultyId == faculty.Id);

        if (material == null)
            return NotFound();

        var model = new FacultyMaterialFormViewModel
        {
            Id = material.Id,
            CourseId = material.CourseId,
            Title = material.Title,
            Description = material.Description,
            MaterialType = material.MaterialType,
            ExternalUrl = material.ExternalUrl,
            IsPublished = material.IsPublished,
            Courses = await GetFacultyCoursesAsync(faculty.Id)
        };

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FacultyMaterialFormViewModel model)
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

        var material = await _materialRepository.Query()
            .FirstOrDefaultAsync(m => m.Id == id && m.FacultyId == faculty.Id);

        if (material == null)
            return NotFound();

        material.CourseId = model.CourseId;
        material.Title = model.Title;
        material.Description = model.Description;
        material.MaterialType = model.MaterialType;
        material.ExternalUrl = model.ExternalUrl;
        material.IsPublished = model.IsPublished;

        if (model.File != null)
        {
            if (!string.IsNullOrEmpty(material.FilePath))
                await _fileStorageService.DeleteFileAsync(material.FilePath);

            var (filePath, fileName) = await _fileStorageService.SaveFileAsync(model.File, "materials");
            material.FilePath = filePath;
            material.FileName = fileName;
        }

        _materialRepository.Update(material);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Learning material updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var faculty = await GetCurrentFacultyAsync();
        if (faculty == null)
            return NotFound();

        var material = await _materialRepository.Query()
            .FirstOrDefaultAsync(m => m.Id == id && m.FacultyId == faculty.Id);

        if (material == null)
            return NotFound();

        if (!string.IsNullOrEmpty(material.FilePath))
            await _fileStorageService.DeleteFileAsync(material.FilePath);

        _materialRepository.Remove(material);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Learning material deleted successfully.";
        return RedirectToAction(nameof(Index));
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
