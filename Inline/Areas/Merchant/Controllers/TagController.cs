using Microsoft.AspNetCore.Mvc;

namespace Inline.Areas.Merchant.Controllers;

[Area("Merchant")]
public class TagController : Controller {
    public IActionResult Index() {
        return View();
    }
}
