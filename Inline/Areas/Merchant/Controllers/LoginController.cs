using Microsoft.AspNetCore.Mvc;

namespace Inline.Areas.Merchant.Controllers;

[Area("Merchant")]
public class LoginController : Controller {
    public IActionResult Index() {
        return View();
    }
}
