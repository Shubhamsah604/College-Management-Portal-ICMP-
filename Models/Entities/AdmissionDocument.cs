using System.ComponentModel.DataAnnotations;

namespace ISMTCollegePortal.Models.Entities;

public class AdmissionDocument
{
    public int Id { get; set; }
    public int AdmissionId { get; set; }

    [Required, MaxLength(100)]
    public string DocumentType { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string FileName { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string FilePath { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ContentType { get; set; }

    public long FileSize { get; set; }
    public bool IsVerified { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public Admission Admission { get; set; } = null!;
}
