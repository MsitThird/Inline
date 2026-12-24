using Microsoft.AspNetCore.Mvc;

namespace Inline.Areas.Merchant.Controllers;

[Area("Merchant")]
public class HostController : Controller {
    public IActionResult Index() {
        return View();
    }
}