namespace ISMTCollegePortal.Services;

public interface IRoleRedirectService
{
    string GetDashboardUrl(IList<string> roles);
}

public class RoleRedirectService : IRoleRedirectService
{
    public string GetDashboardUrl(IList<string> roles)
    {
        if (roles.Contains(Models.Constants.RoleNames.SuperAdmin))
            return "/SuperAdmin/Dashboard";
        if (roles.Contains(Models.Constants.RoleNames.Administrator))
            return "/Admin/Dashboard";
        if (roles.Contains(Models.Constants.RoleNames.Faculty))
            return "/Faculty/Dashboard";
        if (roles.Contains(Models.Constants.RoleNames.Student))
            return "/Student/Dashboard";
        return "/";
    }
}
