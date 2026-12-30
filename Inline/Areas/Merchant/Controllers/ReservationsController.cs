using Microsoft.AspNetCore.Mvc;

namespace Inline.Areas.Merchant.Controllers;

[Area("Merchant")]
public class ReservationsController : Controller {
    public IActionResult Index() {
        return View();
    }

    public IActionResult TimeSlots() {
        return View();
    }

    public IActionResult Customers() {
        return View();
    }
}