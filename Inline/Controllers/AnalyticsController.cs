using Microsoft.AspNetCore.Mvc;

namespace Inline.Controllers;

public class AnalyticsController : Controller {
    public IActionResult Index() {
        return View();
    }
}
