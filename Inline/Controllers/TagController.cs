using Microsoft.AspNetCore.Mvc;

namespace Inline.Controllers;

public class TagController : Controller {
    public IActionResult Index() {
        return View();
    }
}
