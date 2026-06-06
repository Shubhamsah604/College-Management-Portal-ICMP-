using System.ComponentModel.DataAnnotations;

namespace ISMTCollegePortal.Models.Entities;

public class Assignment
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public int FacultyId { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public DateTime DueDate { get; set; }
    public int MaxPoints { get; set; } = 100;
    public bool IsPublished { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Course Course { get; set; } = null!;
    public Faculty Faculty { get; set; } = null!;
    public ICollection<AssignmentSubmission> Submissions { get; set; } = new List<AssignmentSubmission>();
}
