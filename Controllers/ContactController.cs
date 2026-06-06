using ISMTCollegePortal.Data;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Services;
using Microsoft.AspNetCore.Mvc;

namespace ISMTCollegePortal.Controllers;

public class ContactController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IActivityLogService _activityLog;

    public ContactController(ApplicationDbContext context, IActivityLogService activityLog)
    {
        _context = context;
        _activityLog = activityLog;
    }

    public IActionResult Index() => View(new ContactMessage());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactMessage model)
    {
        if (!ModelState.IsValid) return View(model);

        model.SubmittedAt = DateTime.UtcNow;
        _context.ContactMessages.Add(model);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(null, "Contact Message Received", nameof(ContactMessage), model.Id, model.Subject);

        TempData["Success"] = "Thank you for contacting us. We will respond within 2 business days.";
        return RedirectToAction(nameof(Index));
    }
}
