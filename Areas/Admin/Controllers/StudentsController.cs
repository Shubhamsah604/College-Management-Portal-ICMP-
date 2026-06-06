using ISMTCollegePortal.Data;
using ISMTCollegePortal.Models.Constants;
using ISMTCollegePortal.Models.Entities;
using StudentEntity = ISMTCollegePortal.Models.Entities.Student;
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
public class StudentsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IRepository<StudentEntity> _students;
    private readonly IPaginationService _pagination;
    private readonly IActivityLogService _activityLog;
    private readonly UserManager<ApplicationUser> _userManager;

    public StudentsController(
        ApplicationDbContext context,
        IRepository<StudentEntity> students,
        IPaginationService pagination,
        IActivityLogService activityLog,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _students = students;
        _pagination = pagination;
        _activityLog = activityLog;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? search, int? departmentId, bool? isActive, int page = 1, int pageSize = 10)
    {
        var query = _students.Query()
            .Include(s => s.User)
            .Include(s => s.Department)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(s =>
                s.StudentId.Contains(search) ||
                s.User.FirstName.Contains(search) ||
                s.User.LastName.Contains(search) ||
                s.User.Email!.Contains(search) ||
                (s.Program != null && s.Program.Contains(search)));
        }

        if (departmentId.HasValue)
            query = query.Where(s => s.DepartmentId == departmentId.Value);

        if (isActive.HasValue)
            query = query.Where(s => s.IsActive == isActive.Value);

        query = query.OrderByDescending(s => s.CreatedAt);

        var result = await _pagination.ToPagedAsync(query, page, pageSize, search);
        await PopulateFiltersAsync(departmentId, isActive);
        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await _students.Query()
            .Include(s => s.User)
            .Include(s => s.Department)
            .Include(s => s.Enrollments).ThenInclude(e => e.Course)
            .Include(s => s.Enrollments).ThenInclude(e => e.Semester)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null) return NotFound();
        return View(student);
    }

    public async Task<IActionResult> Profile(int id)
    {
        var student = await _students.Query()
            .Include(s => s.User)
            .Include(s => s.Department)
            .Include(s => s.Enrollments).ThenInclude(e => e.Course).ThenInclude(c => c.Department)
            .Include(s => s.Enrollments).ThenInclude(e => e.Semester)
            .Include(s => s.Grades).ThenInclude(g => g.Course)
            .Include(s => s.AttendanceRecords).ThenInclude(a => a.Course)
            .Include(s => s.AssignmentSubmissions).ThenInclude(a => a.Assignment)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null) return NotFound();
        return View(student);
    }

    public async Task<IActionResult> Create()
    {
        return View(await BuildFormViewModelAsync(new StudentFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(await BuildFormViewModelAsync(model));

        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Password is required.");
            return View(await BuildFormViewModelAsync(model));
        }

        if (await _students.AnyAsync(s => s.StudentId == model.StudentId))
        {
            ModelState.AddModelError(nameof(model.StudentId), "Student ID already exists.");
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

        await _userManager.AddToRoleAsync(user, RoleNames.Student);

        var student = new StudentEntity
        {
            UserId = user.Id,
            StudentId = model.StudentId,
            DepartmentId = model.DepartmentId,
            Program = model.Program,
            CurrentSemester = model.CurrentSemester,
            EnrollmentYear = model.EnrollmentYear,
            DateOfBirth = model.DateOfBirth,
            Gender = model.Gender,
            Address = model.Address,
            EmergencyContact = model.EmergencyContact,
            EmergencyPhone = model.EmergencyPhone,
            IsActive = model.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _students.AddAsync(student);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Student Created", nameof(StudentEntity), student.Id, student.StudentId);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await _students.Query().Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id);
        if (student == null) return NotFound();

        var model = new StudentFormViewModel
        {
            Id = student.Id,
            UserId = student.UserId,
            FirstName = student.User.FirstName,
            LastName = student.User.LastName,
            Email = student.User.Email ?? string.Empty,
            StudentId = student.StudentId,
            DepartmentId = student.DepartmentId,
            Program = student.Program,
            CurrentSemester = student.CurrentSemester,
            EnrollmentYear = student.EnrollmentYear,
            DateOfBirth = student.DateOfBirth,
            Gender = student.Gender,
            Address = student.Address,
            EmergencyContact = student.EmergencyContact,
            EmergencyPhone = student.EmergencyPhone,
            IsActive = student.IsActive
        };

        return View(await BuildFormViewModelAsync(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudentFormViewModel model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid)
            return View(await BuildFormViewModelAsync(model));

        var student = await _students.Query().Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id);
        if (student == null) return NotFound();

        if (await _students.AnyAsync(s => s.StudentId == model.StudentId && s.Id != id))
        {
            ModelState.AddModelError(nameof(model.StudentId), "Student ID already exists.");
            return View(await BuildFormViewModelAsync(model));
        }

        student.User.FirstName = model.FirstName;
        student.User.LastName = model.LastName;
        student.User.Email = model.Email;
        student.User.UserName = model.Email;
        student.User.IsActive = model.IsActive;

        student.StudentId = model.StudentId;
        student.DepartmentId = model.DepartmentId;
        student.Program = model.Program;
        student.CurrentSemester = model.CurrentSemester;
        student.EnrollmentYear = model.EnrollmentYear;
        student.DateOfBirth = model.DateOfBirth;
        student.Gender = model.Gender;
        student.Address = model.Address;
        student.EmergencyContact = model.EmergencyContact;
        student.EmergencyPhone = model.EmergencyPhone;
        student.IsActive = model.IsActive;

        if (!string.IsNullOrWhiteSpace(model.Password))
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(student.User);
            var passwordResult = await _userManager.ResetPasswordAsync(student.User, token, model.Password);
            if (!passwordResult.Succeeded)
            {
                foreach (var error in passwordResult.Errors)
                    ModelState.AddModelError(nameof(model.Password), error.Description);
                return View(await BuildFormViewModelAsync(model));
            }
        }

        _students.Update(student);
        await _context.SaveChangesAsync();
        await _activityLog.LogAsync(User.Identity?.Name, "Student Updated", nameof(StudentEntity), student.Id, student.StudentId);

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var student = await _students.Query()
            .Include(s => s.User)
            .Include(s => s.Department)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null) return NotFound();
        return View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await _students.Query().Include(s => s.User).FirstOrDefaultAsync(s => s.Id == id);
        if (student == null) return NotFound();

        var user = student.User;
        _students.Remove(student);
        await _context.SaveChangesAsync();

        await _userManager.DeleteAsync(user);
        await _activityLog.LogAsync(User.Identity?.Name, "Student Deleted", nameof(StudentEntity), id, student.StudentId);

        return RedirectToAction(nameof(Index));
    }

    private async Task<StudentFormViewModel> BuildFormViewModelAsync(StudentFormViewModel model)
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
