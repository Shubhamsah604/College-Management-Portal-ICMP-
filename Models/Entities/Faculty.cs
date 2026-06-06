using System.ComponentModel.DataAnnotations;

namespace ISMTCollegePortal.Models.Entities;

public class Faculty
{
    public int Id { get; set; }

    [Required, MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string EmployeeId { get; set; } = string.Empty;

    public int DepartmentId { get; set; }

    [MaxLength(100)]
    public string? Designation { get; set; }

    [MaxLength(200)]
    public string? Qualification { get; set; }

    [MaxLength(200)]
    public string? Specialization { get; set; }

    public DateTime? JoinDate { get; set; }

    [MaxLength(20)]
    public string? OfficePhone { get; set; }

    [MaxLength(100)]
    public string? OfficeLocation { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser User { get; set; } = null!;
    public Department Department { get; set; } = null!;

    public ICollection<Course> AssignedCourses { get; set; } = new List<Course>();
    public ICollection<Assignment> CreatedAssignments { get; set; } = new List<Assignment>();
    public ICollection<LearningMaterial> UploadedMaterials { get; set; } = new List<LearningMaterial>();
}
