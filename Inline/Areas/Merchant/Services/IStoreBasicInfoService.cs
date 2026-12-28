using Inline.Areas.Merchant.ViewModels;
namespace Inline.Areas.Merchant.Services {

    public interface IStoreBasicInfoService {
        // 取得商家基本資訊
        StoreBasicInfoViewModel GetStoreBasicInfo();

        // 驗證人均消費區間
        bool IsPriceRangeValid(int? minPrice, int? maxPrice);
    }
}