using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Models.Enums;

namespace ISMTCollegePortal.ViewModels;

public class SuperAdminDashboardViewModel
{
    public int TotalStudents { get; set; }
    public int TotalFaculty { get; set; }
    public int TotalDepartments { get; set; }
    public int TotalCourses { get; set; }
    public int PendingAdmissions { get; set; }
    public int ApprovedAdmissions { get; set; }
    public int TotalUsers { get; set; }
    public List<ActivityLog> RecentActivities { get; set; } = new();
    public List<Announcement> RecentAnnouncements { get; set; } = new();
    public Dictionary<string, int> AdmissionsByStatus { get; set; } = new();
    public Dictionary<string, int> EnrollmentsByDepartment { get; set; } = new();
}

public class AdminDashboardViewModel
{
    public int TotalStudents { get; set; }
    public int TotalFaculty { get; set; }
    public int TotalCourses { get; set; }
    public int PendingAdmissions { get; set; }
    public int NewContactMessages { get; set; }
    public List<Admission> RecentAdmissions { get; set; } = new();
    public List<ContactMessage> RecentMessages { get; set; } = new();
    public List<Announcement> RecentAnnouncements { get; set; } = new();
}

public class FacultyDashboardViewModel
{
    public string FacultyName { get; set; } = string.Empty;
    public int AssignedCourses { get; set; }
    public int TotalStudents { get; set; }
    public int PendingSubmissions { get; set; }
    public int UpcomingAssignments { get; set; }
    public decimal AverageAttendance { get; set; }
    public List<Course> Courses { get; set; } = new();
    public List<Assignment> RecentAssignments { get; set; } = new();
    public List<AssignmentSubmission> RecentSubmissions { get; set; } = new();
}

public class StudentDashboardViewModel
{
    public string StudentName { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public int EnrolledCourses { get; set; }
    public decimal AttendancePercentage { get; set; }
    public int PendingAssignments { get; set; }
    public List<Enrollment> Enrollments { get; set; } = new();
    public List<Assignment> UpcomingDeadlines { get; set; } = new();
    public List<Grade> RecentGrades { get; set; } = new();
    public List<Announcement> Announcements { get; set; } = new();
    public List<LearningMaterial> RecentMaterials { get; set; } = new();
}

public class HomePageViewModel
{
    public List<Course> FeaturedPrograms { get; set; } = new();
    public List<Announcement> Announcements { get; set; } = new();
    public List<NewsEvent> UpcomingEvents { get; set; } = new();
    public List<Testimonial> Testimonials { get; set; } = new();
    public int TotalStudents { get; set; }
    public int TotalFaculty { get; set; }
    public int TotalCourses { get; set; }
    public int TotalDepartments { get; set; }
}

public class AdmissionApplicationViewModel
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-18);
    public string Gender { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int DepartmentId { get; set; }
    public string Program { get; set; } = string.Empty;
    public string? PreviousEducation { get; set; }
    public List<Department> Departments { get; set; } = new();
    public IFormFile? Transcript { get; set; }
    public IFormFile? IdDocument { get; set; }
    public IFormFile? Photo { get; set; }
}

public class AdmissionReviewViewModel
{
    public int Id { get; set; }
    public AdmissionStatus Status { get; set; }
    public string? ReviewNotes { get; set; }
}
