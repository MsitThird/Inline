using Microsoft.AspNetCore.Mvc;

namespace Inline.Areas.Merchant.Controllers;

[Area("Merchant")]
public class BookingController : Controller {
    public IActionResult Index() {
        return View();
    }

    public IActionResult Slots() {
        return View();
    }
}
