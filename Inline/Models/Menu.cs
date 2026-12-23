namespace Inline.Models;

// 上方小類
public class MenuPage {
    public string Title { get; set; } = "";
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
                new MenuPage { Title = "帶位安排2", Action = "Index2" }
            ]
        },
        new MenuGroup {
            Title = "訂位管理", Icon = "IconArrive", Controller = "booking",
            Pages = [
                new MenuPage { Title = "訂位列表", Action = "Index" },
                new MenuPage { Title = "訂位時段", Action = "Slots" }
            ]
        },
        new MenuGroup {
            Title = "營運分析", Icon = "IconChart", Controller = "Analytics",
            Pages = [
                new MenuPage { Title = "營運分析", Action = "Index" }
            ]
        },
        new MenuGroup {
            Title = "員工帳號管理", Icon = "IconStaff", Controller = "Staff",
            Pages = [
                new MenuPage { Title = "員工帳號管理", Action = "Index" }
            ]
        },
        new MenuGroup {
            Title = "座位規劃", Icon = "IconSeats", Controller = "Seat",
            Pages = [
                new MenuPage { Title = "座位規劃", Action = "Index" }
            ]
        },
        new MenuGroup {
            Title = "標籤庫設定", Icon = "IconTag", Controller = "Tag",
            Pages = [
                new MenuPage { Title = "標籤庫設定", Action = "Index" }
            ]
        },
        new MenuGroup {
            Title = "設定", Icon = "IconSettings", Controller = "Setting",
            Pages = [
                new MenuPage { Title = "帳戶資訊", Action = "Account" },
                new MenuPage { Title = "訂位設定", Action = "Booking" },
                new MenuPage { Title = "顯示設定", Action = "Display" }
            ]
        }
    ];
}
