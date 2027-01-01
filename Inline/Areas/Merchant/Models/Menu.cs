namespace Inline.Areas.Merchant.Models;

// 上方小類
public class MenuPage {
    // 一定要填，空白就報錯
    public required string Title {
        get;

        // 只有建立的時候可以填，之後不能改
        init {
            if (string.IsNullOrWhiteSpace(value)) {
                throw new Exception("Menu.cs 的小類沒有填 Title");
            }

            field = value;
        }
    }

    public string Action { get; set; } = "";
}

// 左側大類，一個大類對應一個 Controller
public class MenuGroup {
    public string Title { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Controller { get; set; } = "";
    public MenuPage[] Pages { get; set; } = [];
}

public static class Menu {
    // 要新增頁面時，在這裡加一筆
    public static MenuGroup[] Groups = [
        new MenuGroup {
            Title = "帶位安排", Icon = "IconHost", Controller = "Host",
            Pages = [
                new MenuPage { Title = "帶位安排", Action = "Index" },
            ]
        },
        new MenuGroup {
            Title = "訂位管理", Icon = "IconArrive", Controller = "Reservations",
            Pages = [
                new MenuPage { Title = "訂位列表", Action = "Index" },
                new MenuPage { Title = "訂位時段", Action = "TimeSlots" },
                new MenuPage { Title = "顧客總表", Action = "Customers" }
            ]
        },
        new MenuGroup {
            Title = "營運分析", Icon = "IconChart", Controller = "Analytics",
            Pages = [
                new MenuPage { Title = "人流分析", Action = "Index" },
                new MenuPage { Title = "回訪分析", Action = "Retention" }
            ]
        },
        new MenuGroup {
            Title = "員工帳號管理", Icon = "IconStaff", Controller = "Staff",
            Pages = [
                new MenuPage { Title = "員工帳號列表", Action = "Index" }
            ]
        },
        new MenuGroup {
            Title = "座位規劃", Icon = "IconSeats", Controller = "Seat",
            Pages = [
                new MenuPage { Title = "座位規劃表", Action = "Index" }
            ]
        },
        new MenuGroup {
            Title = "標籤庫設定", Icon = "IconTag", Controller = "Tag",
            Pages = [
                new MenuPage { Title = "標籤庫", Action = "Index" }
            ]
        },
        new MenuGroup {
            Title = "設定", Icon = "IconSettings", Controller = "Setting",
            Pages = [
                new MenuPage { Title = "店家基本資訊", Action = "Index" },
                new MenuPage { Title = "營業時間", Action = "BusinessHours" },
                new MenuPage { Title = "訂位規則", Action = "BookingPolicies" },
                new MenuPage { Title = "通知設定", Action = "NotificationSettings" },
                new MenuPage { Title = "顯示設定", Action = "Display" },
                new MenuPage { Title = "訂閱方案", Action = "Subscription" }
            ]
        }
    ];
}