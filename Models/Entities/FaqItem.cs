using System.ComponentModel.DataAnnotations;

namespace ISMTCollegePortal.Models.Entities;

public class FaqItem
{
    public int Id { get; set; }

    [Required, MaxLength(300)]
    public string Question { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string Answer { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Category { get; set; }

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
