using Microsoft.AspNetCore.Mvc;

namespace Inline.Controllers;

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
