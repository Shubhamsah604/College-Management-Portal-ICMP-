using System.ComponentModel.DataAnnotations;

namespace ISMTCollegePortal.Models.Entities;

public class AssignmentSubmission
{
    public int Id { get; set; }
    public int AssignmentId { get; set; }
    public int StudentId { get; set; }

    [MaxLength(2000)]
    public string? SubmissionText { get; set; }

    [MaxLength(500)]
    public string? FilePath { get; set; }

    [MaxLength(255)]
    public string? FileName { get; set; }

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public decimal? Score { get; set; }

    [MaxLength(500)]
    public string? Feedback { get; set; }

    public bool IsGraded { get; set; }
    public DateTime? GradedAt { get; set; }

    public Assignment Assignment { get; set; } = null!;
    public Student Student { get; set; } = null!;
}
