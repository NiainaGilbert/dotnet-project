using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Douane.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<DouaneContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DouaneContext") ?? throw new InvalidOperationException("Connection string 'DouaneContext' not found.")));

// Add services to the container.
builder.Services.AddSession();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
