using Microsoft.AspNetCore.Mvc;

namespace Inline.Controllers;

public class SeatController : Controller {
    public IActionResult Index() {
        return View();
    }
}
