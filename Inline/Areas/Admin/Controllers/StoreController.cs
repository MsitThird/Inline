using Microsoft.AspNetCore.Mvc;

namespace Inline.Areas.Admin.Controllers;

[Area("Admin")]
public class StoreController : Controller {
    public IActionResult Index() {
        return View();
    }
}
