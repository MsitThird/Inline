using Microsoft.AspNetCore.Mvc;

namespace Inline.Controllers;

public class BookingController : Controller {
    public IActionResult Index() {
        return View();
    }

    public IActionResult Slots() {
        return View();
    }
}
