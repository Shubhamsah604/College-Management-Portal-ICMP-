using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Controllers;

public class FaqController : Controller
{
    private readonly IRepository<FaqItem> _faqs;

    public FaqController(IRepository<FaqItem> faqs)
    {
        _faqs = faqs;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _faqs.Query().Where(f => f.IsActive).OrderBy(f => f.DisplayOrder).ToListAsync();
        return View(items);
    }
}
