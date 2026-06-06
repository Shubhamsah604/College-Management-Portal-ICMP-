using ISMTCollegePortal.Data;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Services;
using ISMTCollegePortal.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Controllers;

public class AdmissionsController : Controller
{
    private readonly IAdmissionService _admissionService;
    private readonly ApplicationDbContext _context;

    public AdmissionsController(IAdmissionService admissionService, ApplicationDbContext context)
    {
        _admissionService = admissionService;
        _context = context;
    }

    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> Apply()
    {
        var model = new AdmissionApplicationViewModel
        {
            Departments = await _context.Departments.Where(d => d.IsActive).OrderBy(d => d.Name).ToListAsync()
        };
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(AdmissionApplicationViewModel model)
    {
        model.Departments = await _context.Departments.Where(d => d.IsActive).OrderBy(d => d.Name).ToListAsync();
        if (!ModelState.IsValid) return View(model);

        var admission = await _admissionService.SubmitApplicationAsync(model);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Application submitted successfully! Your application number is {admission.ApplicationNumber}.";
        return RedirectToAction(nameof(Confirmation), new { id = admission.Id });
    }

    public async Task<IActionResult> Confirmation(int id)
    {
        var admission = await _admissionService.GetWithDocumentsAsync(id);
        if (admission == null) return NotFound();
        return View(admission);
    }

    [HttpGet]
    public IActionResult Track() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Track(string applicationNumber, string email)
    {
        var admission = await _context.Admissions
            .Include(a => a.Department)
            .FirstOrDefaultAsync(a => a.ApplicationNumber == applicationNumber && a.Email == email);

        if (admission == null)
        {
            ModelState.AddModelError(string.Empty, "No application found with the provided details.");
            return View();
        }

        return View("TrackResult", admission);
    }
}
