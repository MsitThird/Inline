using Inline.Areas.Merchant.ViewModels;

namespace Inline.Areas.Merchant.Services;

public class StoreBasicInfoService : IStoreBasicInfoService 
    {
    // 保留原本的 Mock Data 與驗證邏輯
    public StoreBasicInfoViewModel GetStoreBasicInfo() {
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
        return model;
    }
    // 驗證人均消費區間是否合理
    public bool IsPriceRangeValid(int? minPrice, int? maxPrice) {
        if (minPrice.HasValue && maxPrice.HasValue) {
            if (maxPrice.Value < minPrice.Value) {
            return false;
            }

        }
        return true; // 如果其中一個值為 null，則視為有效
    }
}
