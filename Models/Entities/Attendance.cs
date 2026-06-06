using ISMTCollegePortal.Models.Enums;

namespace ISMTCollegePortal.Models.Entities;

public class Attendance
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime Date { get; set; }
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;

    [System.ComponentModel.DataAnnotations.MaxLength(300)]
    public string? Notes { get; set; }

    public int? MarkedByFacultyId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Student Student { get; set; } = null!;
    public Course Course { get; set; } = null!;
    public Faculty? MarkedByFaculty { get; set; }
}
