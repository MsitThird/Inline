using Microsoft.AspNetCore.Mvc;

namespace Inline.Controllers;

public class StaffController : Controller {
    public IActionResult Index() {
        return View();
    }
}
