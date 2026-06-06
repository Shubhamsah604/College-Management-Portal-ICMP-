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
public class DepartmentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IRepository<Department> _departments;
    private readonly IPaginationService _pagination;
    private readonly IActivityLogService _activityLog;

    public DepartmentsController(
        ApplicationDbContext context,
        IRepository<Department> departments,
        IPaginationService pagination,
        IActivityLogService activityLog)
    {
        _context = context;
        _departments = departments;
        _pagination = pagination;
        _activityLog = activityLog;
    }

    public async Task<IActionResult> Index(string? search, bool? isActive, int page = 1, int pageSize = 10)
    {
        var query = _departments.Query().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(d =>
                d.Code.Contains(search) ||
                d.Name.Contains(search) ||
                (d.HeadOfDepartment != null && d.HeadOfDepartment.Contains(search)));
        }

        if (isActive.HasValue)
            query = query.Where(d => d.IsActive == isActive.Value);

        query = query.OrderBy(d => d.Name);

        var result = await _pagination.ToPagedAsync(query, page, pageSize, search);
        ViewBag.Search = search;
        ViewBag.IsActive = isActive;
        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var department = await _departments.Query()
            .Include(d => d.FacultyMembers).ThenInclude(f => f.User)
            .Include(d => d.Courses)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department == null) return NotFound();
        return View(department);
    }

    public IActionResult Create() => View(new Department());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Department department)
    {
        if (!ModelState.IsValid) return View(department);

        if (await _departments.AnyAsync(d => d.Code == department.Code))
        {
            ModelState.AddModelError(nameof(department.Code), "Department code already exists.");
            return View(department);
        }

        department.CreatedAt = DateTime.UtcNow;
        await _departments.AddAsync(department);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Department Created", nameof(Department), department.Id, department.Code);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var department = await _departments.GetByIdAsync(id);
        if (department == null) return NotFound();
        return View(department);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Department department)
    {
        if (id != department.Id) return NotFound();
        if (!ModelState.IsValid) return View(department);

        if (await _departments.AnyAsync(d => d.Code == department.Code && d.Id != id))
        {
            ModelState.AddModelError(nameof(department.Code), "Department code already exists.");
            return View(department);
        }

        _departments.Update(department);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Department Updated", nameof(Department), department.Id, department.Code);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var department = await _departments.Query()
            .Include(d => d.FacultyMembers)
            .Include(d => d.Courses)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (department == null) return NotFound();
        return View(department);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var department = await _departments.GetByIdAsync(id);
        if (department == null) return NotFound();

        _departments.Remove(department);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Department Deleted", nameof(Department), id, department.Code);

        return RedirectToAction(nameof(Index));
    }
}
