using ISMTCollegePortal.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Faculty> Faculty => Set<Faculty>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Admission> Admissions => Set<Admission>();
    public DbSet<AdmissionDocument> AdmissionDocuments => Set<AdmissionDocument>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<AssignmentSubmission> AssignmentSubmissions => Set<AssignmentSubmission>();
    public DbSet<Attendance> AttendanceRecords => Set<Attendance>();
    public DbSet<Grade> Grades => Set<Grade>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<LearningMaterial> LearningMaterials => Set<LearningMaterial>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<NewsEvent> NewsEvents => Set<NewsEvent>();
    public DbSet<FaqItem> FaqItems => Set<FaqItem>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(e =>
        {
            e.HasOne(u => u.StudentProfile).WithOne(s => s.User).HasForeignKey<Student>(s => s.UserId);
            e.HasOne(u => u.FacultyProfile).WithOne(f => f.User).HasForeignKey<Faculty>(f => f.UserId);
        });

        builder.Entity<Student>(e =>
        {
            e.HasIndex(s => s.StudentId).IsUnique();
            e.HasOne(s => s.Department).WithMany().HasForeignKey(s => s.DepartmentId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Faculty>(e =>
        {
            e.HasIndex(f => f.EmployeeId).IsUnique();
            e.HasOne(f => f.Department).WithMany(d => d.FacultyMembers).HasForeignKey(f => f.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Course>(e =>
        {
            e.HasIndex(c => c.Code).IsUnique();
            e.HasOne(c => c.Department).WithMany(d => d.Courses).HasForeignKey(c => c.DepartmentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(c => c.AssignedFaculty).WithMany(f => f.AssignedCourses).HasForeignKey(c => c.FacultyId).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(c => c.Semester).WithMany(s => s.Courses).HasForeignKey(c => c.SemesterId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Enrollment>(e =>
        {
            e.HasIndex(en => new { en.StudentId, en.CourseId, en.SemesterId }).IsUnique();
            e.HasOne(en => en.Student).WithMany(s => s.Enrollments).HasForeignKey(en => en.StudentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(en => en.Course).WithMany(c => c.Enrollments).HasForeignKey(en => en.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(en => en.Semester).WithMany(s => s.Enrollments).HasForeignKey(en => en.SemesterId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Admission>(e =>
        {
            e.HasIndex(a => a.ApplicationNumber).IsUnique();
            e.HasOne(a => a.Department).WithMany().HasForeignKey(a => a.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<AdmissionDocument>(e =>
        {
            e.HasOne(d => d.Admission).WithMany(a => a.Documents).HasForeignKey(d => d.AdmissionId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Assignment>(e =>
        {
            e.HasOne(a => a.Course).WithMany(c => c.Assignments).HasForeignKey(a => a.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(a => a.Faculty).WithMany(f => f.CreatedAssignments).HasForeignKey(a => a.FacultyId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<AssignmentSubmission>(e =>
        {
            e.HasIndex(s => new { s.AssignmentId, s.StudentId }).IsUnique();
            e.HasOne(s => s.Assignment).WithMany(a => a.Submissions).HasForeignKey(s => s.AssignmentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(s => s.Student).WithMany(st => st.AssignmentSubmissions).HasForeignKey(s => s.StudentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Attendance>(e =>
        {
            e.HasIndex(a => new { a.StudentId, a.CourseId, a.Date }).IsUnique();
            e.HasOne(a => a.Student).WithMany(s => s.AttendanceRecords).HasForeignKey(a => a.StudentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(a => a.Course).WithMany(c => c.AttendanceRecords).HasForeignKey(a => a.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(a => a.MarkedByFaculty).WithMany().HasForeignKey(a => a.MarkedByFacultyId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Grade>(e =>
        {
            e.HasOne(g => g.Student).WithMany(s => s.Grades).HasForeignKey(g => g.StudentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(g => g.Course).WithMany().HasForeignKey(g => g.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(g => g.EnteredByFaculty).WithMany().HasForeignKey(g => g.EnteredByFacultyId).OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<LearningMaterial>(e =>
        {
            e.HasOne(m => m.Course).WithMany(c => c.LearningMaterials).HasForeignKey(m => m.CourseId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.Faculty).WithMany(f => f.UploadedMaterials).HasForeignKey(m => m.FacultyId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<AssignmentSubmission>().Property(s => s.Score).HasPrecision(5, 2);
        builder.Entity<Enrollment>().Property(e => e.FinalScore).HasPrecision(5, 2);
        builder.Entity<Grade>().Property(g => g.Score).HasPrecision(5, 2);
    }
}
