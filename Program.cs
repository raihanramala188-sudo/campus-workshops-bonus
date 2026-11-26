using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WorkshopsSite.Data;
using WorkshopsSite.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<LocalEditor>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
.AddCookie(o => o.LoginPath = "/Account/Login");
builder.Services.AddAuthorization();

var connection = new SqliteConnectionStringBuilder
{
DataSource = Path.Combine(builder.Environment.ContentRootPath, "campus.db")
};

builder.Services.AddDbContext<CatalogDB>(options => options.UseSqlite(connection.ToString()));

var app = builder.Build();

if (args.Contains("--set-editor-password"))
{
app.Services.GetRequiredService<LocalEditor>().Configure();
return;
}

using (var scope = app.Services.CreateScope())
{
var db = scope.ServiceProvider.GetRequiredService<CatalogDB>();
db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
name: "default",
pattern: "{controller=Workshops}/{action=Index}/{id?}")
.WithStaticAssets();

app.Run();