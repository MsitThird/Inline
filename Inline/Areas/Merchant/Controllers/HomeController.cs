using Microsoft.AspNetCore.Mvc;

namespace Inline.Areas.Merchant.Controllers;

[Area("Merchant")]
public class HomeController : Controller {
    public IActionResult Index() {
        return View();
    }
}