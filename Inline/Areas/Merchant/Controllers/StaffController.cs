using Microsoft.AspNetCore.Mvc;

namespace Inline.Areas.Merchant.Controllers;

[Area("Merchant")]
public class StaffController : Controller {
    public IActionResult Index() {
        return View();
    }
}
