using ISMTCollegePortal.Data;
using ISMTCollegePortal.Models.Enums;
using ISMTCollegePortal.Services;
using ISMTCollegePortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace ISMTCollegePortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Administrator,SuperAdmin")]
public class AdmissionsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IAdmissionService _admissionService;
    private readonly IActivityLogService _activityLog;

    public AdmissionsController(
        ApplicationDbContext context,
        IAdmissionService admissionService,
        IActivityLogService activityLog)
    {
        _context = context;
        _admissionService = admissionService;
        _activityLog = activityLog;
    }

    public async Task<IActionResult> Index(string? search, AdmissionStatus? status, int page = 1, int pageSize = 10)
    {
        var result = await _admissionService.GetPagedAsync(page, pageSize, search, status);

        ViewBag.Search = search;
        ViewBag.Status = status;
        ViewBag.Statuses = new SelectList(Enum.GetValues<AdmissionStatus>());
        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var admission = await _admissionService.GetWithDocumentsAsync(id);
        if (admission == null) return NotFound();
        return View(admission);
    }

    public async Task<IActionResult> Review(int id)
    {
        var admission = await _admissionService.GetWithDocumentsAsync(id);
        if (admission == null) return NotFound();

        var model = new AdmissionReviewViewModel
        {
            Id = admission.Id,
            Status = admission.Status,
            ReviewNotes = admission.ReviewNotes
        };

        ViewBag.Admission = admission;
        ViewBag.Statuses = new SelectList(Enum.GetValues<AdmissionStatus>(), admission.Status);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(int id, AdmissionReviewViewModel model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            var admission = await _admissionService.GetWithDocumentsAsync(id);
            if (admission == null) return NotFound();
            ViewBag.Admission = admission;
            ViewBag.Statuses = new SelectList(Enum.GetValues<AdmissionStatus>(), model.Status);
            return View(model);
        }

        var reviewerUserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        await _admissionService.ReviewAsync(id, model.Status, model.ReviewNotes, reviewerUserId);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(reviewerUserId, $"Admission Reviewed: {model.Status}", "Admission", id);

        return RedirectToAction(nameof(Details), new { id });
    }
}
