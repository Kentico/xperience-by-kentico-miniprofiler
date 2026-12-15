using Kentico.Web.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddKentico();

builder.Services.AddAuthentication();

builder.Services.AddControllersWithViews();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddKenticoMiniProfiler();
}

var app = builder.Build();

app.InitKentico();

app.UseStaticFiles();

app.UseCookiePolicy();

app.UseAuthentication();

app.UseKentico();

if (app.Environment.IsDevelopment())
{
    app.UseMiniProfiler();
}

app.Kentico().MapRoutes();

app.MapDefaultControllerRoute();

app.Run();
