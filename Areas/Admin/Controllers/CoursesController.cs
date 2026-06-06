using ISMTCollegePortal.Data;
using ISMTCollegePortal.Models.Entities;
using FacultyEntity = ISMTCollegePortal.Models.Entities.Faculty;
using ISMTCollegePortal.Repositories;
using ISMTCollegePortal.Services;
using ISMTCollegePortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Administrator,SuperAdmin")]
public class CoursesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IRepository<Course> _courses;
    private readonly IPaginationService _pagination;
    private readonly IActivityLogService _activityLog;

    public CoursesController(
        ApplicationDbContext context,
        IRepository<Course> courses,
        IPaginationService pagination,
        IActivityLogService activityLog)
    {
        _context = context;
        _courses = courses;
        _pagination = pagination;
        _activityLog = activityLog;
    }

    public async Task<IActionResult> Index(string? search, int? departmentId, int? facultyId, bool? isActive, int page = 1, int pageSize = 10)
    {
        var query = _courses.Query()
            .Include(c => c.Department)
            .Include(c => c.AssignedFaculty!).ThenInclude(f => f.User)
            .Include(c => c.Semester)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(c => c.Code.Contains(search) || c.Title.Contains(search));
        }

        if (departmentId.HasValue)
            query = query.Where(c => c.DepartmentId == departmentId.Value);

        if (facultyId.HasValue)
            query = query.Where(c => c.FacultyId == facultyId.Value);

        if (isActive.HasValue)
            query = query.Where(c => c.IsActive == isActive.Value);

        query = query.OrderBy(c => c.Code);

        var result = await _pagination.ToPagedAsync(query, page, pageSize, search);
        await PopulateFiltersAsync(departmentId, facultyId, isActive);
        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var course = await _courses.Query()
            .Include(c => c.Department)
            .Include(c => c.AssignedFaculty!).ThenInclude(f => f.User)
            .Include(c => c.Semester)
            .Include(c => c.Enrollments).ThenInclude(e => e.Student).ThenInclude(s => s.User)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null) return NotFound();
        return View(course);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View(new Course());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Course course)
    {
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(course.DepartmentId, course.FacultyId, course.SemesterId);
            return View(course);
        }

        if (await _courses.AnyAsync(c => c.Code == course.Code))
        {
            ModelState.AddModelError(nameof(course.Code), "Course code already exists.");
            await PopulateDropdownsAsync(course.DepartmentId, course.FacultyId, course.SemesterId);
            return View(course);
        }

        course.CreatedAt = DateTime.UtcNow;
        await _courses.AddAsync(course);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Course Created", nameof(Course), course.Id, course.Code);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var course = await _courses.GetByIdAsync(id);
        if (course == null) return NotFound();

        await PopulateDropdownsAsync(course.DepartmentId, course.FacultyId, course.SemesterId);
        return View(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Course course)
    {
        if (id != course.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            await PopulateDropdownsAsync(course.DepartmentId, course.FacultyId, course.SemesterId);
            return View(course);
        }

        if (await _courses.AnyAsync(c => c.Code == course.Code && c.Id != id))
        {
            ModelState.AddModelError(nameof(course.Code), "Course code already exists.");
            await PopulateDropdownsAsync(course.DepartmentId, course.FacultyId, course.SemesterId);
            return View(course);
        }

        _courses.Update(course);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Course Updated", nameof(Course), course.Id, course.Code);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var course = await _courses.Query()
            .Include(c => c.Department)
            .Include(c => c.AssignedFaculty!).ThenInclude(f => f.User)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null) return NotFound();
        return View(course);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var course = await _courses.GetByIdAsync(id);
        if (course == null) return NotFound();

        _courses.Remove(course);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Course Deleted", nameof(Course), id, course.Code);

        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync(int? departmentId = null, int? facultyId = null, int? semesterId = null)
    {
        ViewBag.Departments = new SelectList(
            await _context.Departments.Where(d => d.IsActive).OrderBy(d => d.Name).ToListAsync(),
            nameof(Department.Id),
            nameof(Department.Name),
            departmentId);

        ViewBag.Faculty = new SelectList(
            await _context.Faculty.Include(f => f.User).Where(f => f.IsActive).OrderBy(f => f.User.LastName)
                .Select(f => new { f.Id, Name = f.User.FirstName + " " + f.User.LastName }).ToListAsync(),
            "Id",
            "Name",
            facultyId);

        ViewBag.Semesters = new SelectList(
            await _context.Semesters.Where(s => s.IsActive).OrderByDescending(s => s.StartDate).ToListAsync(),
            nameof(Semester.Id),
            nameof(Semester.Name),
            semesterId);
    }

    private async Task PopulateFiltersAsync(int? departmentId, int? facultyId, bool? isActive)
    {
        ViewBag.Departments = new SelectList(
            await _context.Departments.Where(d => d.IsActive).OrderBy(d => d.Name).ToListAsync(),
            nameof(Department.Id),
            nameof(Department.Name),
            departmentId);

        ViewBag.FacultyList = new SelectList(
            await _context.Faculty.Include(f => f.User).Where(f => f.IsActive).OrderBy(f => f.User.LastName)
                .Select(f => new { f.Id, Name = f.User.FirstName + " " + f.User.LastName }).ToListAsync(),
            "Id",
            "Name",
            facultyId);

        ViewBag.DepartmentId = departmentId;
        ViewBag.FacultyId = facultyId;
        ViewBag.IsActive = isActive;
        ViewBag.Search = Request.Query["search"].ToString();
    }
}
