using System.ComponentModel.DataAnnotations;
using ISMTCollegePortal.Models.Enums;

namespace ISMTCollegePortal.Models.Entities;

public class Announcement
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string Content { get; set; } = string.Empty;

    public AnnouncementAudience Audience { get; set; } = AnnouncementAudience.All;
    public bool IsPublished { get; set; } = true;
    public bool IsPinned { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(450)]
    public string? CreatedByUserId { get; set; }
}
