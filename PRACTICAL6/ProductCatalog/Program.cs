var builder = WebApplication.CreateBuilder(args);

// Add MVC services (Controllers and Razor Views)
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Custom named route for product catalog browsing
app.MapControllerRoute(
    name: "product_catalog",
    pattern: "catalog/{action=Index}/{id?}",
    defaults: new { controller = "Product" });

// Default MVC route pointing to ProductController.Dashboard
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Dashboard}/{id?}");

app.Run();
