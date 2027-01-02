using Microsoft.AspNetCore.Mvc;

namespace Inline.Areas.Admin.Controllers;

[Area("Admin")]
public class HomeController : Controller {
    public IActionResult Index() {
        return View();
    }

    public IActionResult PlatformAnalytics() {
        return View();
    }
}
