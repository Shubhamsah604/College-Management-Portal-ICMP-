using System.ComponentModel.DataAnnotations;

namespace ISMTCollegePortal.Models.Entities;

public class Department
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(150)]
    public string? HeadOfDepartment { get; set; }

    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(20)]
    public string? Phone { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Faculty> FacultyMembers { get; set; } = new List<Faculty>();
    public ICollection<Course> Courses { get; set; } = new List<Course>();
}
