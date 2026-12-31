using Microsoft.AspNetCore.Mvc;
using Inline.Areas.Merchant.ViewModels;
using Inline.Areas.Merchant.Services;

namespace Inline.Areas.Merchant.Controllers;

[Area("Merchant")]
public class SettingController : Controller {
    private readonly IStoreBasicInfoService _service;
    public SettingController(IStoreBasicInfoService service) {
        _service = service;
    }

    // GET: 取得商家基本資料
    [HttpGet]
    public IActionResult Index() {
        var model = _service.GetStoreBasicInfo();

        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(StoreBasicInfoViewModel model) {
        // 驗證人均消費區間
        if (!_service.IsPriceRangeValid(
            model.MinPricePerson,
            model.MaxPricePerson)) {
                ModelState.AddModelError(nameof(model.MaxPricePerson),
                    "最高人均消費不得低於最低人均消費");
        }

        // 檢查所有資料驗證結果
        if (!ModelState.IsValid) {
            return View(model);
            // 保存資料的邏輯
        }

        // 未來加入儲存資料的邏輯
        ViewBag.Message = "已成功接收表單資料(尚未儲存)！";

        return View(model);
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