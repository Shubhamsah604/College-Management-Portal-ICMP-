using ISMTCollegePortal.Data;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Models.Enums;
using ISMTCollegePortal.Repositories;
using ISMTCollegePortal.Services;
using ISMTCollegePortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Administrator,SuperAdmin")]
public class ContactMessagesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IRepository<ContactMessage> _messages;
    private readonly IPaginationService _pagination;
    private readonly IActivityLogService _activityLog;

    public ContactMessagesController(
        ApplicationDbContext context,
        IRepository<ContactMessage> messages,
        IPaginationService pagination,
        IActivityLogService activityLog)
    {
        _context = context;
        _messages = messages;
        _pagination = pagination;
        _activityLog = activityLog;
    }

    public async Task<IActionResult> Index(string? search, ContactMessageStatus? status, int page = 1, int pageSize = 10)
    {
        var query = _messages.Query().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(m =>
                m.Name.Contains(search) ||
                m.Email.Contains(search) ||
                m.Subject.Contains(search) ||
                m.Message.Contains(search));
        }

        if (status.HasValue)
            query = query.Where(m => m.Status == status.Value);

        query = query.OrderByDescending(m => m.SubmittedAt);

        var result = await _pagination.ToPagedAsync(query, page, pageSize, search);
        ViewBag.Search = search;
        ViewBag.Status = status;
        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var message = await _messages.GetByIdAsync(id);
        if (message == null) return NotFound();

        if (message.Status == ContactMessageStatus.New)
        {
            message.Status = ContactMessageStatus.InProgress;
            _messages.Update(message);
            await _context.SaveChangesAsync();
        }

        return View(message);
    }

    public async Task<IActionResult> Respond(int id)
    {
        var message = await _messages.GetByIdAsync(id);
        if (message == null) return NotFound();

        var model = new ContactMessageRespondViewModel
        {
            Id = message.Id,
            AdminResponse = message.AdminResponse ?? string.Empty,
            Message = message
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Respond(int id, ContactMessageRespondViewModel model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            model.Message = await _messages.GetByIdAsync(id);
            if (model.Message == null) return NotFound();
            return View(model);
        }

        var message = await _messages.GetByIdAsync(id);
        if (message == null) return NotFound();

        message.AdminResponse = model.AdminResponse;
        message.Status = ContactMessageStatus.Resolved;
        message.RespondedAt = DateTime.UtcNow;

        _messages.Update(message);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Contact Message Responded", nameof(ContactMessage), message.Id, message.Subject);

        return RedirectToAction(nameof(Details), new { id });
    }
}
