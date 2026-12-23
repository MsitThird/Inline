using Microsoft.AspNetCore.Mvc;

namespace Inline.Controllers;

public class HostController : Controller {
    public IActionResult Index() {
        return View();
    }
}
