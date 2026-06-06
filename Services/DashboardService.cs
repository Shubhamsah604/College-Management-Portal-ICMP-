using ISMTCollegePortal.Models.Enums;
using ISMTCollegePortal.Repositories;
using ISMTCollegePortal.ViewModels;
using Microsoft.EntityFrameworkCore;
using ISMTCollegePortal.Models.Entities;

namespace ISMTCollegePortal.Services;

public class DashboardService : IDashboardService
{
    private readonly IRepository<Student> _students;
    private readonly IRepository<Faculty> _faculty;
    private readonly IRepository<Department> _departments;
    private readonly IRepository<Course> _courses;
    private readonly IRepository<Admission> _admissions;
    private readonly IRepository<Announcement> _announcements;
    private readonly IRepository<ContactMessage> _contacts;
    private readonly IRepository<ActivityLog> _activityLogs;
    private readonly IRepository<NewsEvent> _newsEvents;
    private readonly IRepository<Testimonial> _testimonials;
    private readonly IRepository<Enrollment> _enrollments;
    private readonly IRepository<Assignment> _assignments;
    private readonly IRepository<AssignmentSubmission> _submissions;
    private readonly IRepository<Attendance> _attendance;
    private readonly IRepository<Grade> _grades;
    private readonly IRepository<LearningMaterial> _materials;

    public DashboardService(
        IRepository<Student> students,
        IRepository<Faculty> faculty,
        IRepository<Department> departments,
        IRepository<Course> courses,
        IRepository<Admission> admissions,
        IRepository<Announcement> announcements,
        IRepository<ContactMessage> contacts,
        IRepository<ActivityLog> activityLogs,
        IRepository<NewsEvent> newsEvents,
        IRepository<Testimonial> testimonials,
        IRepository<Enrollment> enrollments,
        IRepository<Assignment> assignments,
        IRepository<AssignmentSubmission> submissions,
        IRepository<Attendance> attendance,
        IRepository<Grade> grades,
        IRepository<LearningMaterial> materials)
    {
        _students = students;
        _faculty = faculty;
        _departments = departments;
        _courses = courses;
        _admissions = admissions;
        _announcements = announcements;
        _contacts = contacts;
        _activityLogs = activityLogs;
        _newsEvents = newsEvents;
        _testimonials = testimonials;
        _enrollments = enrollments;
        _assignments = assignments;
        _submissions = submissions;
        _attendance = attendance;
        _grades = grades;
        _materials = materials;
    }

    public async Task<SuperAdminDashboardViewModel> GetSuperAdminDashboardAsync()
    {
        var admissions = await _admissions.Query().ToListAsync();
        var enrollments = await _enrollments.Query()
            .Include(e => e.Course).ThenInclude(c => c.Department)
            .Where(e => e.IsActive)
            .ToListAsync();

        return new SuperAdminDashboardViewModel
        {
            TotalStudents = await _students.CountAsync(s => s.IsActive),
            TotalFaculty = await _faculty.CountAsync(f => f.IsActive),
            TotalDepartments = await _departments.CountAsync(d => d.IsActive),
            TotalCourses = await _courses.CountAsync(c => c.IsActive),
            PendingAdmissions = admissions.Count(a => a.Status == AdmissionStatus.Pending || a.Status == AdmissionStatus.UnderReview),
            ApprovedAdmissions = admissions.Count(a => a.Status == AdmissionStatus.Approved || a.Status == AdmissionStatus.Enrolled),
            TotalUsers = await _students.CountAsync() + await _faculty.CountAsync(),
            RecentActivities = await _activityLogs.Query().OrderByDescending(a => a.CreatedAt).Take(10).ToListAsync(),
            RecentAnnouncements = await _announcements.Query().Where(a => a.IsPublished).OrderByDescending(a => a.CreatedAt).Take(5).ToListAsync(),
            AdmissionsByStatus = admissions.GroupBy(a => a.Status.ToString()).ToDictionary(g => g.Key, g => g.Count()),
            EnrollmentsByDepartment = enrollments
                .GroupBy(e => e.Course.Department.Name)
                .ToDictionary(g => g.Key, g => g.Count())
        };
    }

    public async Task<AdminDashboardViewModel> GetAdminDashboardAsync() => new()
    {
        TotalStudents = await _students.CountAsync(s => s.IsActive),
        TotalFaculty = await _faculty.CountAsync(f => f.IsActive),
        TotalCourses = await _courses.CountAsync(c => c.IsActive),
        PendingAdmissions = await _admissions.CountAsync(a => a.Status == AdmissionStatus.Pending || a.Status == AdmissionStatus.UnderReview),
        NewContactMessages = await _contacts.CountAsync(c => c.Status == ContactMessageStatus.New),
        RecentAdmissions = await _admissions.Query().Include(a => a.Department).OrderByDescending(a => a.SubmittedAt).Take(5).ToListAsync(),
        RecentMessages = await _contacts.Query().OrderByDescending(c => c.SubmittedAt).Take(5).ToListAsync(),
        RecentAnnouncements = await _announcements.Query().OrderByDescending(a => a.CreatedAt).Take(5).ToListAsync()
    };

    public async Task<FacultyDashboardViewModel> GetFacultyDashboardAsync(string userId)
    {
        var faculty = await _faculty.Query()
            .Include(f => f.User)
            .Include(f => f.AssignedCourses).ThenInclude(c => c.Enrollments)
            .FirstOrDefaultAsync(f => f.UserId == userId)
            ?? throw new InvalidOperationException("Faculty profile not found.");

        var courseIds = faculty.AssignedCourses.Select(c => c.Id).ToList();
        var pendingSubmissions = courseIds.Count == 0 ? 0 : await _submissions.Query()
            .Include(s => s.Assignment)
            .CountAsync(s => !s.IsGraded && courseIds.Contains(s.Assignment.CourseId));

        var totalAttendance = courseIds.Count == 0 ? 0 :
            await _attendance.CountAsync(a => courseIds.Contains(a.CourseId));
        var presentCount = courseIds.Count == 0 ? 0 :
            await _attendance.CountAsync(a => courseIds.Contains(a.CourseId) && a.Status == AttendanceStatus.Present);

        return new FacultyDashboardViewModel
        {
            FacultyName = faculty.User.FullName,
            AssignedCourses = faculty.AssignedCourses.Count,
            TotalStudents = faculty.AssignedCourses.SelectMany(c => c.Enrollments.Where(e => e.IsActive)).Select(e => e.StudentId).Distinct().Count(),
            PendingSubmissions = pendingSubmissions,
            UpcomingAssignments = await _assignments.CountAsync(a => courseIds.Contains(a.CourseId) && a.DueDate >= DateTime.UtcNow),
            AverageAttendance = totalAttendance == 0 ? 0 : Math.Round((decimal)presentCount / totalAttendance * 100, 1),
            Courses = faculty.AssignedCourses.ToList(),
            RecentAssignments = await _assignments.Query().Where(a => courseIds.Contains(a.CourseId)).OrderByDescending(a => a.CreatedAt).Take(5).ToListAsync(),
            RecentSubmissions = await _submissions.Query()
                .Include(s => s.Student).ThenInclude(st => st.User)
                .Include(s => s.Assignment)
                .Where(s => courseIds.Contains(s.Assignment.CourseId))
                .OrderByDescending(s => s.SubmittedAt).Take(5).ToListAsync()
        };
    }

    public async Task<StudentDashboardViewModel> GetStudentDashboardAsync(string userId)
    {
        var student = await _students.Query()
            .Include(s => s.User)
            .Include(s => s.Enrollments).ThenInclude(e => e.Course)
            .FirstOrDefaultAsync(s => s.UserId == userId)
            ?? throw new InvalidOperationException("Student profile not found.");

        var courseIds = student.Enrollments.Where(e => e.IsActive).Select(e => e.CourseId).ToList();
        var totalAttendance = await _attendance.CountAsync(a => a.StudentId == student.Id && courseIds.Contains(a.CourseId));
        var presentCount = await _attendance.CountAsync(a => a.StudentId == student.Id && courseIds.Contains(a.CourseId) && a.Status == AttendanceStatus.Present);

        var submittedAssignmentIds = await _submissions.Query()
            .Where(s => s.StudentId == student.Id)
            .Select(s => s.AssignmentId)
            .ToListAsync();

        return new StudentDashboardViewModel
        {
            StudentName = student.User.FullName,
            StudentId = student.StudentId,
            EnrolledCourses = student.Enrollments.Count(e => e.IsActive),
            AttendancePercentage = totalAttendance == 0 ? 0 : Math.Round((decimal)presentCount / totalAttendance * 100, 1),
            PendingAssignments = await _assignments.CountAsync(a =>
                courseIds.Contains(a.CourseId) && a.IsPublished && a.DueDate >= DateTime.UtcNow && !submittedAssignmentIds.Contains(a.Id)),
            Enrollments = student.Enrollments.Where(e => e.IsActive).ToList(),
            UpcomingDeadlines = await _assignments.Query()
                .Include(a => a.Course)
                .Where(a => courseIds.Contains(a.CourseId) && a.DueDate >= DateTime.UtcNow)
                .OrderBy(a => a.DueDate).Take(5).ToListAsync(),
            RecentGrades = await _grades.Query()
                .Include(g => g.Course)
                .Where(g => g.StudentId == student.Id)
                .OrderByDescending(g => g.EnteredAt).Take(5).ToListAsync(),
            Announcements = await _announcements.Query()
                .Where(a => a.IsPublished && (a.Audience == AnnouncementAudience.All || a.Audience == AnnouncementAudience.Students))
                .OrderByDescending(a => a.CreatedAt).Take(5).ToListAsync(),
            RecentMaterials = await _materials.Query()
                .Include(m => m.Course)
                .Where(m => courseIds.Contains(m.CourseId) && m.IsPublished)
                .OrderByDescending(m => m.UploadedAt).Take(5).ToListAsync()
        };
    }

    public async Task<HomePageViewModel> GetHomePageDataAsync() => new()
    {
        FeaturedPrograms = await _courses.Query()
            .Include(c => c.Department)
            .Where(c => c.IsActive && c.IsFeatured)
            .Take(6).ToListAsync(),
        Announcements = await _announcements.Query()
            .Where(a => a.IsPublished && (a.Audience == AnnouncementAudience.All || a.Audience == AnnouncementAudience.Public))
            .OrderByDescending(a => a.IsPinned).ThenByDescending(a => a.CreatedAt)
            .Take(5).ToListAsync(),
        UpcomingEvents = await _newsEvents.Query()
            .Where(n => n.IsPublished && n.Type == "Event" && n.EventDate >= DateTime.UtcNow)
            .OrderBy(n => n.EventDate).Take(4).ToListAsync(),
        Testimonials = await _testimonials.Query().Where(t => t.IsActive).OrderBy(t => t.DisplayOrder).Take(6).ToListAsync(),
        TotalStudents = await _students.CountAsync(s => s.IsActive),
        TotalFaculty = await _faculty.CountAsync(f => f.IsActive),
        TotalCourses = await _courses.CountAsync(c => c.IsActive),
        TotalDepartments = await _departments.CountAsync(d => d.IsActive)
    };
}
