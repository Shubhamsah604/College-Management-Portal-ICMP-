using ISMTCollegePortal.Data;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Repositories;
using ISMTCollegePortal.Services;
using ISMTCollegePortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ISMTCollegePortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Administrator,SuperAdmin")]
public class AnnouncementsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IRepository<Announcement> _announcements;
    private readonly IPaginationService _pagination;
    private readonly IActivityLogService _activityLog;

    public AnnouncementsController(
        ApplicationDbContext context,
        IRepository<Announcement> announcements,
        IPaginationService pagination,
        IActivityLogService activityLog)
    {
        _context = context;
        _announcements = announcements;
        _pagination = pagination;
        _activityLog = activityLog;
    }

    public async Task<IActionResult> Index(string? search, bool? isPublished, int page = 1, int pageSize = 10)
    {
        var query = _announcements.Query().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(a => a.Title.Contains(search) || a.Content.Contains(search));
        }

        if (isPublished.HasValue)
            query = query.Where(a => a.IsPublished == isPublished.Value);

        query = query.OrderByDescending(a => a.IsPinned).ThenByDescending(a => a.CreatedAt);

        var result = await _pagination.ToPagedAsync(query, page, pageSize, search);
        ViewBag.Search = search;
        ViewBag.IsPublished = isPublished;
        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var announcement = await _announcements.GetByIdAsync(id);
        if (announcement == null) return NotFound();
        return View(announcement);
    }

    public IActionResult Create() => View(new Announcement());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Announcement announcement)
    {
        if (!ModelState.IsValid) return View(announcement);

        announcement.CreatedAt = DateTime.UtcNow;
        announcement.CreatedByUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        await _announcements.AddAsync(announcement);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Announcement Created", nameof(Announcement), announcement.Id, announcement.Title);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var announcement = await _announcements.GetByIdAsync(id);
        if (announcement == null) return NotFound();
        return View(announcement);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Announcement announcement)
    {
        if (id != announcement.Id) return NotFound();
        if (!ModelState.IsValid) return View(announcement);

        _announcements.Update(announcement);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Announcement Updated", nameof(Announcement), announcement.Id, announcement.Title);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var announcement = await _announcements.GetByIdAsync(id);
        if (announcement == null) return NotFound();
        return View(announcement);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var announcement = await _announcements.GetByIdAsync(id);
        if (announcement == null) return NotFound();

        _announcements.Remove(announcement);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Announcement Deleted", nameof(Announcement), id, announcement.Title);

        return RedirectToAction(nameof(Index));
    }
}
