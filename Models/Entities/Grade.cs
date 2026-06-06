using System.ComponentModel.DataAnnotations;

namespace ISMTCollegePortal.Models.Entities;

public class Grade
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }

    [MaxLength(50)]
    public string GradeType { get; set; } = "Final";

    public decimal Score { get; set; }

    [MaxLength(5)]
    public string? LetterGrade { get; set; }

    [MaxLength(500)]
    public string? Comments { get; set; }

    public int? EnteredByFacultyId { get; set; }
    public DateTime EnteredAt { get; set; } = DateTime.UtcNow;

    public Student Student { get; set; } = null!;
    public Course Course { get; set; } = null!;
    public Faculty? EnteredByFaculty { get; set; }
}
