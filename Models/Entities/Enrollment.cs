namespace ISMTCollegePortal.Models.Entities;

public class Enrollment
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public int SemesterId { get; set; }
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    [System.ComponentModel.DataAnnotations.MaxLength(5)]
    public string? FinalGrade { get; set; }

    public decimal? FinalScore { get; set; }

    public Student Student { get; set; } = null!;
    public Course Course { get; set; } = null!;
    public Semester Semester { get; set; } = null!;
}
