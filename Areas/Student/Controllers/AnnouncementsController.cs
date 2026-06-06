using ISMTCollegePortal.Models.Constants;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Models.Enums;
using ISMTCollegePortal.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Areas.Student.Controllers;

[Area("Student")]
[Authorize(Roles = RoleNames.Student)]
public class AnnouncementsController : Controller
{
    private readonly IRepository<Announcement> _announcementRepository;

    public AnnouncementsController(IRepository<Announcement> announcementRepository)
    {
        _announcementRepository = announcementRepository;
    }

    public async Task<IActionResult> Index()
    {
        var now = DateTime.UtcNow;
        var announcements = await _announcementRepository.Query()
            .Where(a => a.IsPublished
                && (a.Audience == AnnouncementAudience.All || a.Audience == AnnouncementAudience.Students)
                && (a.ExpiresAt == null || a.ExpiresAt >= now))
            .OrderByDescending(a => a.IsPinned)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync();

        return View(announcements);
    }

    public async Task<IActionResult> Details(int id)
    {
        var now = DateTime.UtcNow;
        var announcement = await _announcementRepository.Query()
            .FirstOrDefaultAsync(a => a.Id == id
                && a.IsPublished
                && (a.Audience == AnnouncementAudience.All || a.Audience == AnnouncementAudience.Students)
                && (a.ExpiresAt == null || a.ExpiresAt >= now));

        if (announcement == null)
            return NotFound();

        return View(announcement);
    }
}
