using System.ComponentModel.DataAnnotations;

namespace ISMTCollegePortal.Models.Entities;

public class LearningMaterial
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
    public string? FilePath { get; set; }

    [MaxLength(255)]
    public string? FileName { get; set; }

    [MaxLength(500)]
    public string? ExternalUrl { get; set; }

    public bool IsPublished { get; set; } = true;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public Course Course { get; set; } = null!;
    public Faculty Faculty { get; set; } = null!;
}
