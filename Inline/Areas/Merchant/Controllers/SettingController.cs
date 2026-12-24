using Microsoft.AspNetCore.Mvc;

namespace Inline.Areas.Merchant.Controllers;

[Area("Merchant")]
public class SettingController : Controller {
    public IActionResult Account() {
        return View();
    }

    public IActionResult Booking() {
        return View();
    }

    public IActionResult Display() {
        return View();
    }
}
