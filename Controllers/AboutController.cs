using Microsoft.AspNetCore.Mvc;

namespace ISMTCollegePortal.Controllers;

public class AboutController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Mission() => View();
    public IActionResult Leadership() => View();
}
