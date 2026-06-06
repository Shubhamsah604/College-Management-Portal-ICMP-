using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Models.Enums;

namespace ISMTCollegePortal.ViewModels;

public class UserWithRolesViewModel
{
    public ApplicationUser User { get; set; } = null!;
    public IList<string> Roles { get; set; } = new List<string>();
}

public class ReportsViewModel
{
    public int TotalAdmissions { get; set; }
    public int TotalEnrollments { get; set; }
    public int ActiveEnrollments { get; set; }
    public Dictionary<string, int> AdmissionsByStatus { get; set; } = new();
    public Dictionary<string, int> EnrollmentsByDepartment { get; set; } = new();
    public Dictionary<string, int> AdmissionsByMonth { get; set; } = new();
    public Dictionary<string, int> EnrollmentsByMonth { get; set; } = new();
}

public class RoleWithCountViewModel
{
    public string RoleName { get; set; } = string.Empty;
    public int UserCount { get; set; }
}

public class RoleUsersViewModel
{
    public string RoleName { get; set; } = string.Empty;
    public List<ApplicationUser> Users { get; set; } = new();
}

public class AssignmentFormViewModel
{
    public int Id { get; set; }
    public int CourseId { get; set; }

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.MaxLength(2000)]
    public string? Description { get; set; }

    public DateTime DueDate { get; set; } = DateTime.UtcNow.AddDays(7);
    public int MaxPoints { get; set; } = 100;
    public bool IsPublished { get; set; } = true;
    public List<Course> Courses { get; set; } = new();
}

public class GradeSubmissionViewModel
{
    public int SubmissionId { get; set; }
    public decimal Score { get; set; }

    [System.ComponentModel.DataAnnotations.MaxLength(500)]
    public string? Feedback { get; set; }
}

public class AttendanceEntryViewModel
{
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
    public string? Notes { get; set; }
}

public class MarkAttendanceViewModel
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Today;
    public List<AttendanceEntryViewModel> Entries { get; set; } = new();
}

public class GradeFormViewModel
{
    public int? Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.MaxLength(50)]
    public string GradeType { get; set; } = "Final";

    [System.ComponentModel.DataAnnotations.Range(0, 100)]
    public decimal Score { get; set; }

    [System.ComponentModel.DataAnnotations.MaxLength(5)]
    public string? LetterGrade { get; set; }

    [System.ComponentModel.DataAnnotations.MaxLength(500)]
    public string? Comments { get; set; }
}

public class FacultyMaterialFormViewModel
{
    public int Id { get; set; }
    public int CourseId { get; set; }

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.MaxLength(1000)]
    public string? Description { get; set; }

    [System.ComponentModel.DataAnnotations.MaxLength(50)]
    public string MaterialType { get; set; } = "Document";

    [System.ComponentModel.DataAnnotations.MaxLength(500)]
    public string? ExternalUrl { get; set; }

    public bool IsPublished { get; set; } = true;
    public IFormFile? File { get; set; }
    public List<Course> Courses { get; set; } = new();
}

public class StudentAssignmentSubmissionViewModel
{
    public int AssignmentId { get; set; }
    public Assignment Assignment { get; set; } = null!;

    [System.ComponentModel.DataAnnotations.MaxLength(2000)]
    public string? SubmissionText { get; set; }

    public IFormFile? File { get; set; }
    public AssignmentSubmission? ExistingSubmission { get; set; }
}
