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
public class LearningMaterialsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IRepository<LearningMaterial> _materials;
    private readonly IPaginationService _pagination;
    private readonly IFileStorageService _fileStorage;
    private readonly IActivityLogService _activityLog;

    public LearningMaterialsController(
        ApplicationDbContext context,
        IRepository<LearningMaterial> materials,
        IPaginationService pagination,
        IFileStorageService fileStorage,
        IActivityLogService activityLog)
    {
        _context = context;
        _materials = materials;
        _pagination = pagination;
        _fileStorage = fileStorage;
        _activityLog = activityLog;
    }

    public async Task<IActionResult> Index(string? search, int? courseId, int? facultyId, int page = 1, int pageSize = 10)
    {
        var query = _materials.Query()
            .Include(m => m.Course)
            .Include(m => m.Faculty).ThenInclude(f => f.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(m =>
                m.Title.Contains(search) ||
                (m.Description != null && m.Description.Contains(search)) ||
                (m.FileName != null && m.FileName.Contains(search)));
        }

        if (courseId.HasValue)
            query = query.Where(m => m.CourseId == courseId.Value);

        if (facultyId.HasValue)
            query = query.Where(m => m.FacultyId == facultyId.Value);

        query = query.OrderByDescending(m => m.UploadedAt);

        var result = await _pagination.ToPagedAsync(query, page, pageSize, search);
        ViewBag.Search = search;
        ViewBag.CourseId = courseId;
        ViewBag.FacultyId = facultyId;
        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var material = await _materials.Query()
            .Include(m => m.Course).ThenInclude(c => c.Department)
            .Include(m => m.Faculty).ThenInclude(f => f.User)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (material == null) return NotFound();
        return View(material);
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildFormViewModelAsync(new LearningMaterialFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LearningMaterialFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(await BuildFormViewModelAsync(model));

        if (model.File == null && string.IsNullOrWhiteSpace(model.ExternalUrl))
        {
            ModelState.AddModelError(nameof(model.File), "Upload a file or provide an external URL.");
            return View(await BuildFormViewModelAsync(model));
        }

        var material = new LearningMaterial
        {
            CourseId = model.CourseId,
            FacultyId = model.FacultyId,
            Title = model.Title,
            Description = model.Description,
            MaterialType = model.MaterialType,
            ExternalUrl = model.ExternalUrl,
            IsPublished = model.IsPublished,
            UploadedAt = DateTime.UtcNow
        };

        if (model.File != null && model.File.Length > 0)
        {
            var (path, name) = await _fileStorage.SaveFileAsync(model.File, "materials");
            material.FilePath = path;
            material.FileName = name;
        }

        await _materials.AddAsync(material);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Learning Material Created", nameof(LearningMaterial), material.Id, material.Title);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var material = await _materials.GetByIdAsync(id);
        if (material == null) return NotFound();

        var model = new LearningMaterialFormViewModel
        {
            Id = material.Id,
            CourseId = material.CourseId,
            FacultyId = material.FacultyId,
            Title = material.Title,
            Description = material.Description,
            MaterialType = material.MaterialType,
            ExternalUrl = material.ExternalUrl,
            IsPublished = material.IsPublished,
            FilePath = material.FilePath,
            FileName = material.FileName
        };

        return View(await BuildFormViewModelAsync(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LearningMaterialFormViewModel model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid)
            return View(await BuildFormViewModelAsync(model));

        var material = await _materials.GetByIdAsync(id);
        if (material == null) return NotFound();

        material.CourseId = model.CourseId;
        material.FacultyId = model.FacultyId;
        material.Title = model.Title;
        material.Description = model.Description;
        material.MaterialType = model.MaterialType;
        material.ExternalUrl = model.ExternalUrl;
        material.IsPublished = model.IsPublished;

        if (model.File != null && model.File.Length > 0)
        {
            if (!string.IsNullOrEmpty(material.FilePath))
                await _fileStorage.DeleteFileAsync(material.FilePath);

            var (path, name) = await _fileStorage.SaveFileAsync(model.File, "materials");
            material.FilePath = path;
            material.FileName = name;
        }

        _materials.Update(material);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Learning Material Updated", nameof(LearningMaterial), material.Id, material.Title);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var material = await _materials.Query()
            .Include(m => m.Course)
            .Include(m => m.Faculty).ThenInclude(f => f.User)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (material == null) return NotFound();
        return View(material);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var material = await _materials.GetByIdAsync(id);
        if (material == null) return NotFound();

        if (!string.IsNullOrEmpty(material.FilePath))
            await _fileStorage.DeleteFileAsync(material.FilePath);

        _materials.Remove(material);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Learning Material Deleted", nameof(LearningMaterial), id, material.Title);

        return RedirectToAction(nameof(Index));
    }

    private async Task<LearningMaterialFormViewModel> BuildFormViewModelAsync(LearningMaterialFormViewModel model)
    {
        model.Courses = await _context.Courses
            .Include(c => c.Department)
            .Where(c => c.IsActive)
            .OrderBy(c => c.Code)
            .ToListAsync();

        model.FacultyMembers = await _context.Faculty
            .Include(f => f.User)
            .Where(f => f.IsActive)
            .OrderBy(f => f.User.LastName)
            .ToListAsync();

        return model;
    }
}
