using System.ComponentModel.DataAnnotations;

namespace Inline.Areas.Merchant.ViewModels;

public class StoreBasicInfoViewModel {
    [Required(ErrorMessage = "請輸入商家名稱")]
    public string StoreName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    [EmailAddress(ErrorMessage = "請輸入正確的 Email 格式")]
    public string? Email { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    public string? Address { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "最低人均消費不得為負數")]
    public int? MinPricePerson { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "最高人均消費不得為負數")]
    public int? MaxPricePerson { get; set; }
}
