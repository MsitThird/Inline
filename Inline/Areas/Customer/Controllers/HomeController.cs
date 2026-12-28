using Microsoft.AspNetCore.Mvc;

namespace Inline.Areas.Customer.Controllers;

[Area("Customer")]
public class HomeController : Controller {
    public IActionResult Index() {
        return View();
    }
}