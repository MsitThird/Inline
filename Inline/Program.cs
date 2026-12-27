var Builder = WebApplication.CreateBuilder(args);

Builder.Services.AddControllersWithViews();

var App = Builder.Build();

App.UseHttpsRedirection();

App.MapStaticAssets();

// 商家後台，網址 /Merchant 開頭
App.MapAreaControllerRoute(
                           name: "Merchant",
                           areaName: "Merchant",
                           pattern: "Merchant/{controller=Booking}/{action=Index}/{id?}");


// 平台後台，網址 /Admin 開頭
App.MapAreaControllerRoute(
                           name: "Admin",
                           areaName: "Admin",
                           pattern: "Admin/{controller=Home}/{action=Index}/{id?}");

// 消費者前台
App.MapControllerRoute(
                       name: "default",
                       pattern: "{controller=Home}/{action=Index}/{id?}");

App.Run();