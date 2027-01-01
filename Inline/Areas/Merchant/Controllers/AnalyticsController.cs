using Microsoft.AspNetCore.Mvc;

namespace Inline.Areas.Merchant.Controllers;

[Area("Merchant")]
public class AnalyticsController : Controller {
    public IActionResult Index() {
        return View();
    }

    public IActionResult Retention() {
        return View();
    }
}