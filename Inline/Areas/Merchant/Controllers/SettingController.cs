using Microsoft.AspNetCore.Mvc;

namespace Inline.Areas.Merchant.Controllers;

[Area("Merchant")]
public class SettingController : Controller {
    public IActionResult Index() {
        return View();
    }

    public IActionResult BusinessHours() {
        return View();
    }

    public IActionResult BookingPolicies() {
        return View();
    }

    public IActionResult NotificationSettings() {
        return View();
    }

    public IActionResult Subscription() {
        return View();
    }

    public IActionResult Display() {
        return View();
    }
}