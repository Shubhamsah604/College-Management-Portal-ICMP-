using ISMTCollegePortal.Data;
using ISMTCollegePortal.Models.Constants;
using ISMTCollegePortal.Models.Entities;
using FacultyEntity = ISMTCollegePortal.Models.Entities.Faculty;
using ISMTCollegePortal.Repositories;
using ISMTCollegePortal.Services;
using ISMTCollegePortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Administrator,SuperAdmin")]
public class FacultyController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IRepository<FacultyEntity> _faculty;
    private readonly IPaginationService _pagination;
    private readonly IActivityLogService _activityLog;
    private readonly UserManager<ApplicationUser> _userManager;

    public FacultyController(
        ApplicationDbContext context,
        IRepository<FacultyEntity> faculty,
        IPaginationService pagination,
        IActivityLogService activityLog,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _faculty = faculty;
        _pagination = pagination;
        _activityLog = activityLog;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? search, int? departmentId, bool? isActive, int page = 1, int pageSize = 10)
    {
        var query = _faculty.Query()
            .Include(f => f.User)
            .Include(f => f.Department)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(f =>
                f.EmployeeId.Contains(search) ||
                f.User.FirstName.Contains(search) ||
                f.User.LastName.Contains(search) ||
                f.User.Email!.Contains(search) ||
                (f.Designation != null && f.Designation.Contains(search)));
        }

        if (departmentId.HasValue)
            query = query.Where(f => f.DepartmentId == departmentId.Value);

        if (isActive.HasValue)
            query = query.Where(f => f.IsActive == isActive.Value);

        query = query.OrderByDescending(f => f.CreatedAt);

        var result = await _pagination.ToPagedAsync(query, page, pageSize, search);
        await PopulateFiltersAsync(departmentId, isActive);
        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var faculty = await _faculty.Query()
            .Include(f => f.User)
            .Include(f => f.Department)
            .Include(f => f.AssignedCourses)
            .Include(f => f.CreatedAssignments)
            .Include(f => f.UploadedMaterials)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (faculty == null) return NotFound();
        return View(faculty);
    }

    public async Task<IActionResult> Profile(int id)
    {
        var faculty = await _faculty.Query()
            .Include(f => f.User)
            .Include(f => f.Department)
            .Include(f => f.AssignedCourses).ThenInclude(c => c.Department)
            .Include(f => f.AssignedCourses).ThenInclude(c => c.Semester)
            .Include(f => f.CreatedAssignments).ThenInclude(a => a.Course)
            .Include(f => f.UploadedMaterials).ThenInclude(m => m.Course)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (faculty == null) return NotFound();
        return View(faculty);
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildFormViewModelAsync(new FacultyFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FacultyFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(await BuildFormViewModelAsync(model));

        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Password is required.");
            return View(await BuildFormViewModelAsync(model));
        }

        if (await _faculty.AnyAsync(f => f.EmployeeId == model.EmployeeId))
        {
            ModelState.AddModelError(nameof(model.EmployeeId), "Employee ID already exists.");
            return View(await BuildFormViewModelAsync(model));
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            EmailConfirmed = true,
            IsActive = model.IsActive
        };

        var createResult = await _userManager.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(await BuildFormViewModelAsync(model));
        }

        await _userManager.AddToRoleAsync(user, RoleNames.Faculty);

        var faculty = new FacultyEntity
        {
            UserId = user.Id,
            EmployeeId = model.EmployeeId,
            DepartmentId = model.DepartmentId,
            Designation = model.Designation,
            Qualification = model.Qualification,
            Specialization = model.Specialization,
            JoinDate = model.JoinDate,
            OfficePhone = model.OfficePhone,
            OfficeLocation = model.OfficeLocation,
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _faculty.AddAsync(faculty);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Faculty Created", nameof(FacultyEntity), faculty.Id, faculty.EmployeeId);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var faculty = await _faculty.Query().Include(f => f.User).FirstOrDefaultAsync(f => f.Id == id);
        if (faculty == null) return NotFound();

        var model = new FacultyFormViewModel
        {
            Id = faculty.Id,
            UserId = faculty.UserId,
            FirstName = faculty.User.FirstName,
            LastName = faculty.User.LastName,
            Email = faculty.User.Email ?? string.Empty,
            EmployeeId = faculty.EmployeeId,
            DepartmentId = faculty.DepartmentId,
            Designation = faculty.Designation,
            Qualification = faculty.Qualification,
            Specialization = faculty.Specialization,
            JoinDate = faculty.JoinDate,
            OfficePhone = faculty.OfficePhone,
            OfficeLocation = faculty.OfficeLocation,
            IsActive = faculty.IsActive
        };

        return View(await BuildFormViewModelAsync(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, FacultyFormViewModel model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid)
            return View(await BuildFormViewModelAsync(model));

        var faculty = await _faculty.Query().Include(f => f.User).FirstOrDefaultAsync(f => f.Id == id);
        if (faculty == null) return NotFound();

        if (await _faculty.AnyAsync(f => f.EmployeeId == model.EmployeeId && f.Id != id))
        {
            ModelState.AddModelError(nameof(model.EmployeeId), "Employee ID already exists.");
            return View(await BuildFormViewModelAsync(model));
        }

        faculty.User.FirstName = model.FirstName;
        faculty.User.LastName = model.LastName;
        faculty.User.Email = model.Email;
        faculty.User.UserName = model.Email;
        faculty.User.IsActive = model.IsActive;

        faculty.EmployeeId = model.EmployeeId;
        faculty.DepartmentId = model.DepartmentId;
        faculty.Designation = model.Designation;
        faculty.Qualification = model.Qualification;
        faculty.Specialization = model.Specialization;
        faculty.JoinDate = model.JoinDate;
        faculty.OfficePhone = model.OfficePhone;
        faculty.OfficeLocation = model.OfficeLocation;
        faculty.IsActive = model.IsActive;

        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(faculty.User);
            var passwordResult = await _userManager.ResetPasswordAsync(faculty.User, token, model.Password);
            if (!passwordResult.Succeeded)
            {
                foreach (var error in passwordResult.Errors)
                    ModelState.AddModelError(nameof(model.Password), error.Description);
                return View(await BuildFormViewModelAsync(model));
            }
        }

        _faculty.Update(faculty);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Faculty Updated", nameof(FacultyEntity), faculty.Id, faculty.EmployeeId);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var faculty = await _faculty.Query()
            .Include(f => f.User)
            .Include(f => f.Department)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (faculty == null) return NotFound();
        return View(faculty);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var faculty = await _faculty.Query().Include(f => f.User).FirstOrDefaultAsync(f => f.Id == id);
        if (faculty == null) return NotFound();

        var user = faculty.User;
        _faculty.Remove(faculty);
        await _context.SaveChangesAsync();

        await _userManager.DeleteAsync(user);
        await _activityLog.LogAsync(User.Identity?.Name, "Faculty Deleted", nameof(FacultyEntity), id, faculty.EmployeeId);

        return RedirectToAction(nameof(Index));
    }

    private async Task<FacultyFormViewModel> BuildFormViewModelAsync(FacultyFormViewModel model)
    {
        model.Departments = await _context.Departments.Where(d => d.IsActive).OrderBy(d => d.Name).ToListAsync();
        return model;
    }

    private async Task PopulateFiltersAsync(int? departmentId, bool? isActive)
    {
        ViewBag.Departments = new SelectList(
            await _context.Departments.Where(d => d.IsActive).OrderBy(d => d.Name).ToListAsync(),
            nameof(Department.Id),
            nameof(Department.Name),
            departmentId);

        ViewBag.DepartmentId = departmentId;
        ViewBag.IsActive = isActive;
        ViewBag.Search = Request.Query["search"].ToString();
    }
}
