using System.ComponentModel.DataAnnotations;
using ISMTCollegePortal.Models.Entities;

namespace ISMTCollegePortal.ViewModels;

public class StudentFormViewModel
{
    public int Id { get; set; }
    public string? UserId { get; set; }

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Required, MaxLength(30)]
    public string StudentId { get; set; } = string.Empty;

    public int? DepartmentId { get; set; }

    [MaxLength(100)]
    public string? Program { get; set; }

    [Range(1, 12)]
    public int CurrentSemester { get; set; } = 1;

    [MaxLength(20)]
    public string? EnrollmentYear { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DateOfBirth { get; set; }

    [MaxLength(20)]
    public string? Gender { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? EmergencyContact { get; set; }

    [MaxLength(20)]
    public string? EmergencyPhone { get; set; }

    public bool IsActive { get; set; } = true;

    public List<Department> Departments { get; set; } = new();
}

public class FacultyFormViewModel
{
    public int Id { get; set; }
    public string? UserId { get; set; }

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Required, MaxLength(30)]
    public string EmployeeId { get; set; } = string.Empty;

    public int DepartmentId { get; set; }

    [MaxLength(100)]
    public string? Designation { get; set; }

    [MaxLength(200)]
    public string? Qualification { get; set; }

    [MaxLength(200)]
    public string? Specialization { get; set; }

    [DataType(DataType.Date)]
    public DateTime? JoinDate { get; set; }

    [MaxLength(20)]
    public string? OfficePhone { get; set; }

    [MaxLength(100)]
    public string? OfficeLocation { get; set; }

    public bool IsActive { get; set; } = true;

    public List<Department> Departments { get; set; } = new();
}

public class ContactMessageRespondViewModel
{
    public int Id { get; set; }

    [Required, MaxLength(1000)]
    public string AdminResponse { get; set; } = string.Empty;

    public ContactMessage? Message { get; set; }
}

public class LearningMaterialFormViewModel
{
    public int Id { get; set; }

    public int CourseId { get; set; }
    public int FacultyId { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(50)]
    public string MaterialType { get; set; } = "Document";

    [MaxLength(500)]
    public string? ExternalUrl { get; set; }

    public bool IsPublished { get; set; } = true;

    public string? FilePath { get; set; }
    public string? FileName { get; set; }

    public IFormFile? File { get; set; }

    public List<Course> Courses { get; set; } = new();
    public List<Faculty> FacultyMembers { get; set; } = new();
}

public class EnrollmentFormViewModel
{
    [Required]
    public int StudentId { get; set; }

    [Required]
    public int CourseId { get; set; }

    [Required]
    public int SemesterId { get; set; }

    public List<Student> Students { get; set; } = new();
    public List<Course> Courses { get; set; } = new();
    public List<Semester> Semesters { get; set; } = new();
}
