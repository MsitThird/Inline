var Builder = WebApplication.CreateBuilder(args);

Builder.Services.AddControllersWithViews();

var App = Builder.Build();

App.UseHttpsRedirection();

App.MapStaticAssets();

App.MapControllerRoute(
    name: "default",
    pattern: "{controller=Booking}/{action=Index}/{id?}");

App.Run();
