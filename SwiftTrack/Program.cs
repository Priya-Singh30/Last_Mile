using DeliveryTrackingSystem.Data;
using Microsoft.EntityFrameworkCore;
using SwiftTrack.Service;


var builder = WebApplication.CreateBuilder(args);

var strConn = builder.Configuration.GetSection("ConnectionString")["DefaultConnection"];
builder.Services.AddHttpClient<DistanceService>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
   options.UseSqlServer(strConn));
       

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthorization();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
