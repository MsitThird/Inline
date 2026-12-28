using Microsoft.AspNetCore.Mvc;
using Inline.Areas.Merchant.ViewModels;

namespace Inline.Areas.Merchant.Controllers;

[Area("Merchant")]
public class SettingController : Controller {
    // GET: 取得商家基本資料
    [HttpGet]
    public IActionResult Index() {
        var model = new StoreBasicInfoViewModel {
            StoreName = "MVC測試餐廳",
            Phone = "04-1234-5678",
            Email = "demo@example.com",
            City = "台中市",
            District = "西區",
            Address = "測試路123號",
            MinPricePerson = 400,
            MaxPricePerson = 800
        };
        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(StoreBasicInfoViewModel model) {
        // 驗證人均消費區間
        if (model.MinPricePerson.HasValue &&
            model.MaxPricePerson.HasValue &&
            model.MaxPricePerson < model.MinPricePerson) {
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

}