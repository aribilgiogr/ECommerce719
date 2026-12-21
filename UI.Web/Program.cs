using Business;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddBusiness(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Ürün adından oluşan url(slug) bilgisine bağımlı özel rota. Sadece uygun koşul (pattern) sağlanırsa çalışır.
app.MapControllerRoute(
    name: "product-detail",
    pattern: "p/{slug}",
    defaults: new { Controller = "Home", Action = "ProductDetails" })
    .WithStaticAssets();

// Global/Varsayılan rota kurgusu
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
