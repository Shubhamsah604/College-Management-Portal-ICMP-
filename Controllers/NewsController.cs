using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Controllers;

public class NewsController : Controller
{
    private readonly IRepository<NewsEvent> _news;

    public NewsController(IRepository<NewsEvent> news)
    {
        _news = news;
    }

    public async Task<IActionResult> Index(string? type)
    {
        var query = _news.Query().Where(n => n.IsPublished);
        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(n => n.Type == type);

        ViewBag.Type = type;
        return View(await query.OrderByDescending(n => n.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await _news.GetByIdAsync(id);
        if (item == null || !item.IsPublished) return NotFound();
        return View(item);
    }
}
