using Inline.Areas.Merchant.Services;

var Builder = WebApplication.CreateBuilder(args);

Builder.Services.AddControllersWithViews();

// 註冊商家基本資料服務
Builder.Services.AddScoped<
    IStoreBasicInfoService,
    StoreBasicInfoService>();

var App = Builder.Build();

App.UseHttpsRedirection();

App.MapStaticAssets();

// 網站首頁直接進商家後台
App.MapGet("/", () => Results.Redirect("/Merchant"));

// 商家後台，網址 /Merchant 開頭
App.MapAreaControllerRoute(
                           name: "Merchant",
                           areaName: "Merchant",
                           pattern: "Merchant/{controller=Host}/{action=Index}/{id?}");


// 平台後台，網址 /Admin 開頭
App.MapAreaControllerRoute(
                           name: "Admin",
                           areaName: "Admin",
                           pattern: "Admin/{controller=Home}/{action=Index}/{id?}");

// 消費者前台，網址 /Customer 開頭
App.MapAreaControllerRoute(
                           name: "Customer",
                           areaName: "Customer",
                           pattern: "Customer/{controller=Home}/{action=Index}/{id?}");

App.Run();