using ISMTCollegePortal.Models.Constants;
using ISMTCollegePortal.Models.Entities;
using ISMTCollegePortal.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ISMTCollegePortal.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await context.Database.MigrateAsync();

        foreach (var role in RoleNames.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        if (await context.Departments.AnyAsync()) return;

        var departments = new[]
        {
            new Department { Code = "CS", Name = "Computer Science", Description = "Computing, software engineering, and information systems.", HeadOfDepartment = "Dr. Sarah Mitchell", Email = "cs@ismt.edu", Phone = "+1-555-0101" },
            new Department { Code = "BUS", Name = "Business Administration", Description = "Management, finance, marketing, and entrepreneurship.", HeadOfDepartment = "Prof. James Carter", Email = "business@ismt.edu", Phone = "+1-555-0102" },
            new Department { Code = "ENG", Name = "Engineering", Description = "Civil, mechanical, and electrical engineering programs.", HeadOfDepartment = "Dr. Emily Roberts", Email = "engineering@ismt.edu", Phone = "+1-555-0103" },
            new Department { Code = "ART", Name = "Arts & Humanities", Description = "Literature, history, philosophy, and creative arts.", HeadOfDepartment = "Prof. Linda Hayes", Email = "arts@ismt.edu", Phone = "+1-555-0104" }
        };
        context.Departments.AddRange(departments);

        var semester = new Semester
        {
            Name = "Spring 2026",
            Code = "SP26",
            StartDate = new DateTime(2026, 1, 15),
            EndDate = new DateTime(2026, 5, 30),
            IsCurrent = true,
            IsActive = true
        };
        context.Semesters.Add(semester);
        await context.SaveChangesAsync();

        var courses = new[]
        {
            new Course { Code = "CS101", Title = "Introduction to Programming", Credits = 3, DepartmentId = departments[0].Id, SemesterId = semester.Id, IsFeatured = true, Description = "Fundamentals of programming using C# and problem solving.", Schedule = "Mon/Wed 10:00 AM", Room = "CS-201", MaxEnrollment = 35 },
            new Course { Code = "CS201", Title = "Database Systems", Credits = 4, DepartmentId = departments[0].Id, SemesterId = semester.Id, IsFeatured = true, Description = "Relational databases, SQL Server, and EF Core.", Schedule = "Tue/Thu 2:00 PM", Room = "CS-305", MaxEnrollment = 30 },
            new Course { Code = "BUS101", Title = "Principles of Management", Credits = 3, DepartmentId = departments[1].Id, SemesterId = semester.Id, IsFeatured = true, Description = "Organizational behavior and strategic management.", Schedule = "Mon/Wed 1:00 PM", Room = "BUS-102", MaxEnrollment = 40 },
            new Course { Code = "ENG101", Title = "Engineering Mechanics", Credits = 4, DepartmentId = departments[2].Id, SemesterId = semester.Id, Description = "Statics, dynamics, and structural analysis.", Schedule = "Tue/Thu 9:00 AM", Room = "ENG-110", MaxEnrollment = 35 }
        };
        context.Courses.AddRange(courses);

        context.Announcements.AddRange(
            new Announcement { Title = "Spring 2026 Admissions Open", Content = "Applications for Spring 2026 intake are now being accepted. Apply online through our admissions portal.", Audience = AnnouncementAudience.Public, IsPinned = true, IsPublished = true },
            new Announcement { Title = "Mid-Term Examination Schedule", Content = "Mid-term examinations will commence from March 15, 2026. Check your course pages for detailed schedules.", Audience = AnnouncementAudience.Students, IsPublished = true }
        );

        context.NewsEvents.AddRange(
            new NewsEvent { Title = "Annual Tech Symposium 2026", Content = "Join industry leaders and faculty for ISMT's flagship technology conference.", Type = "Event", Location = "Main Auditorium", EventDate = DateTime.UtcNow.AddDays(30), IsFeatured = true, IsPublished = true },
            new NewsEvent { Title = "ISMT Ranked Top Regional College", Content = "ISMT College has been recognized for academic excellence and graduate employability.", Type = "News", IsPublished = true, IsFeatured = true }
        );

        context.Testimonials.AddRange(
            new Testimonial { AuthorName = "Michael Chen", AuthorTitle = "CS Graduate, Class of 2024", Content = "ISMT provided me with world-class education and internship opportunities that launched my career at a Fortune 500 company.", Rating = 5, DisplayOrder = 1 },
            new Testimonial { AuthorName = "Priya Sharma", AuthorTitle = "MBA Student", Content = "The faculty mentorship and industry connections at ISMT are exceptional. I gained practical skills that set me apart.", Rating = 5, DisplayOrder = 2 },
            new Testimonial { AuthorName = "David Okonkwo", AuthorTitle = "Engineering Alumni", Content = "State-of-the-art labs and a supportive learning environment made ISMT the perfect choice for my engineering degree.", Rating = 5, DisplayOrder = 3 }
        );

        context.FaqItems.AddRange(
            new FaqItem { Question = "What are the admission requirements?", Answer = "Applicants must submit academic transcripts, identification documents, and complete the online application form. Minimum GPA requirements vary by program.", Category = "Admissions", DisplayOrder = 1 },
            new FaqItem { Question = "How do I apply for financial aid?", Answer = "Financial aid applications are available through the student portal after admission. Contact the financial aid office for scholarship opportunities.", Category = "Financial Aid", DisplayOrder = 2 },
            new FaqItem { Question = "Can international students apply?", Answer = "Yes, ISMT welcomes international students. Additional documentation including visa support letters may be required.", Category = "Admissions", DisplayOrder = 3 }
        );

        await context.SaveChangesAsync();

        await SeedUserAsync(userManager, context, "superadmin@ismt.edu", "Super", "Admin", RoleNames.SuperAdmin, null, null);
        await SeedUserAsync(userManager, context, "admin@ismt.edu", "System", "Administrator", RoleNames.Administrator, null, null);

        var facultyUser = await SeedUserAsync(userManager, context, "faculty@ismt.edu", "Robert", "Anderson", RoleNames.Faculty, null, null);
        var faculty = new Faculty
        {
            UserId = facultyUser.Id,
            EmployeeId = "FAC-001",
            DepartmentId = departments[0].Id,
            Designation = "Associate Professor",
            Qualification = "Ph.D. Computer Science",
            Specialization = "Software Engineering",
            JoinDate = DateTime.UtcNow.AddYears(-5),
            OfficeLocation = "CS Building, Room 405"
        };
        context.Faculty.Add(faculty);
        await context.SaveChangesAsync();

        courses[0].FacultyId = faculty.Id;
        courses[1].FacultyId = faculty.Id;

        var studentUser = await SeedUserAsync(userManager, context, "student@ismt.edu", "Alex", "Johnson", RoleNames.Student, null, null);
        var student = new Student
        {
            UserId = studentUser.Id,
            StudentId = "STU-2026-001",
            DepartmentId = departments[0].Id,
            Program = "B.Sc. Computer Science",
            CurrentSemester = 3,
            EnrollmentYear = "2024",
            DateOfBirth = new DateTime(2002, 5, 15),
            Gender = "Male"
        };
        context.Students.Add(student);
        await context.SaveChangesAsync();

        context.Enrollments.AddRange(
            new Enrollment { StudentId = student.Id, CourseId = courses[0].Id, SemesterId = semester.Id },
            new Enrollment { StudentId = student.Id, CourseId = courses[1].Id, SemesterId = semester.Id }
        );

        context.Assignments.Add(new Assignment
        {
            CourseId = courses[0].Id,
            FacultyId = faculty.Id,
            Title = "Programming Assignment 1",
            Description = "Implement a console application demonstrating OOP principles.",
            DueDate = DateTime.UtcNow.AddDays(14),
            MaxPoints = 100
        });

        await context.SaveChangesAsync();
    }

    private static async Task<ApplicationUser> SeedUserAsync(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context,
        string email,
        string firstName,
        string lastName,
        string role,
        Student? student,
        Faculty? facultyProfile)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing != null) return existing;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            EmailConfirmed = true,
            IsActive = true
        };

        await userManager.CreateAsync(user, "Password@123");
        await userManager.AddToRoleAsync(user, role);
        return user;
    }
}
