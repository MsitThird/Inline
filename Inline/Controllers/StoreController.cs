using Microsoft.AspNetCore.Mvc;

namespace Inline.Controllers;

public class StoreController : Controller {
    public IActionResult Index() {
        return View();
    }
}
