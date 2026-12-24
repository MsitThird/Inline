using Microsoft.AspNetCore.Mvc;

namespace Inline.Areas.Merchant.Controllers;

[Area("Merchant")]
public class AccountController : Controller {
    public IActionResult Login() {
        return View();
    }
}
