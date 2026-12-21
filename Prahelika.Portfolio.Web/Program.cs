using Microsoft.Extensions.Options;
using Prahelika.Portfolio.Web.Models;
using Prahelika.Portfolio.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Portfolio content: path from appsettings.json, loaded once and shared by every page
builder.Services.Configure<PortfolioOptions>(
    builder.Configuration.GetSection(PortfolioOptions.Section));

builder.Services.AddSingleton(services =>
{
    var options = services.GetRequiredService<IOptions<PortfolioOptions>>().Value;
    var env = services.GetRequiredService<IWebHostEnvironment>();
    var path = Path.Combine(env.ContentRootPath, options.ContentPath);
    return PortfolioContentLoader.Load(path);
});

var app = builder.Build();

// Load the content now, so a broken portfolio.json stops the site at startup
app.Services.GetRequiredService<PortfolioContent>();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
