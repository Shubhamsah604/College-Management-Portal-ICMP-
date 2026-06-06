using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ISMTCollegePortal.Models.Entities;

public class Course
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Range(1, 12)]
    public int Credits { get; set; }

    public int DepartmentId { get; set; }
    public int? FacultyId { get; set; }
    public int? SemesterId { get; set; }

    [MaxLength(50)]
    public string? Schedule { get; set; }

    [MaxLength(100)]
    public string? Room { get; set; }

    public int MaxEnrollment { get; set; } = 40;
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Department Department { get; set; } = null!;
    public Faculty? AssignedFaculty { get; set; }
    public Semester? Semester { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
    public ICollection<LearningMaterial> LearningMaterials { get; set; } = new List<LearningMaterial>();
    public ICollection<Attendance> AttendanceRecords { get; set; } = new List<Attendance>();

    [NotMapped]
    public int EnrolledCount => Enrollments?.Count(e => e.IsActive) ?? 0;
}
