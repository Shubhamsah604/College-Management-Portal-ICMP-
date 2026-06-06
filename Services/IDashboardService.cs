using ISMTCollegePortal.ViewModels;

namespace ISMTCollegePortal.Services;

public interface IDashboardService
{
    Task<SuperAdminDashboardViewModel> GetSuperAdminDashboardAsync();
    Task<AdminDashboardViewModel> GetAdminDashboardAsync();
    Task<FacultyDashboardViewModel> GetFacultyDashboardAsync(string userId);
    Task<StudentDashboardViewModel> GetStudentDashboardAsync(string userId);
    Task<HomePageViewModel> GetHomePageDataAsync();
}
