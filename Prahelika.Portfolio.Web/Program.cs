using Microsoft.Extensions.Options;
using Prahelika.Portfolio.Web.Models;
using Prahelika.Portfolio.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddHealthChecks();                                   // NEW (5.3)

builder.Services.AddHealthChecks();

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
else
{
    // CHANGED: Render redirects http → https at its edge, so only redirect ourselves when running locally
    app.UseHttpsRedirection();
}

// NEW (5.3): for "not found" and other error codes, show the NotFound page but keep the real status code
app.UseStatusCodePagesWithReExecute("/NotFound");

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

// NEW (5.3): Render calls this to check the site is running
app.MapHealthChecks("/health");

// robots.txt: lets search engines in and points them to the sitemap
app.MapGet("/robots.txt", (HttpContext http, IOptions<PortfolioOptions> options) =>
    Results.Text(
        $"User-agent: *\nAllow: /\n\nSitemap: {SiteUrl.For(http, options.Value)}/sitemap.xml\n",
        "text/plain"));

// sitemap.xml: the list of pages for search engines (just the home page)
app.MapGet("/sitemap.xml", (HttpContext http, IOptions<PortfolioOptions> options) =>
    Results.Text(
        $"""
        <?xml version="1.0" encoding="UTF-8"?>
        <urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">
          <url><loc>{SiteUrl.For(http, options.Value)}/</loc></url>
        </urlset>
        """,
        "application/xml"));

app.Run();