var builder = WebApplication.CreateBuilder(args);

// Add MVC and API controllers
builder.Services.AddControllersWithViews(); // MVC
builder.Services.AddControllers(); // API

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Map API controllers (attribute routing)
app.MapControllers();

app.Run();
