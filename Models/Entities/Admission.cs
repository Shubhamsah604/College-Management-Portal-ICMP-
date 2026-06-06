using System.ComponentModel.DataAnnotations;
using ISMTCollegePortal.Models.Enums;

namespace ISMTCollegePortal.Models.Entities;

public class Admission
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string ApplicationNumber { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, MaxLength(150), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    [MaxLength(20)]
    public string Gender { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Address { get; set; } = string.Empty;

    public int DepartmentId { get; set; }

    [MaxLength(100)]
    public string Program { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? PreviousEducation { get; set; }

    public AdmissionStatus Status { get; set; } = AdmissionStatus.Pending;

    [MaxLength(1000)]
    public string? ReviewNotes { get; set; }

    [MaxLength(450)]
    public string? ReviewedByUserId { get; set; }

    public DateTime? ReviewedAt { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public Department Department { get; set; } = null!;
    public ICollection<AdmissionDocument> Documents { get; set; } = new List<AdmissionDocument>();

    public string FullName => $"{FirstName} {LastName}";
}
