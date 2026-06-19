using Microsoft.AspNetCore.Identity;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;
using YapayZekaEntegrasyonu.Models;
using YapayZekaEntegrasyonu.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();
builder.Services.AddSignalR();
builder.Services.AddHttpClient("openai", c =>
{
    c.BaseAddress = new Uri("https://api.openai.com/");
});



builder.Services.AddDbContext<AIContext>();

builder.Services.AddIdentity<AppUser, IdentityRole>()
    .AddEntityFrameworkStores<AIContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<AIContext>();
builder.Services.AddScoped<AIService>();


// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseExceptionHandler("/Error/500");
app.UseStatusCodePagesWithReExecute("/Error/{0}");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAntiforgery();



app.MapHub<ChatHub>("/chathub");

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Default}/{action=Index}/{id?}") 
    .WithStaticAssets();


app.Run();
