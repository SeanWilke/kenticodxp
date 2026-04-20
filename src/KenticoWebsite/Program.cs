using KenticoWebsite;

var builder = WebApplication.CreateBuilder(args);

// Add Xperience by Kentico services (includes admin interface, content management, etc.)
builder.Services.AddKentico(features =>
{
    features.UsePageBuilder(options =>
    {
        options.ContentTypeNames = new[]
        {
            LandingPage.CONTENT_TYPE_NAME,
        };
    });
    features.UseWebPageRouting();
    features.UseEmailMarketing();
    features.UseEmailStatisticsLogging();
    features.UseActivityTracking();
});

builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.CheckConsentNeeded = context => true;
    options.MinimumSameSitePolicy = SameSiteMode.None;
    options.Secure = CookieSecurePolicy.Always;
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCookiePolicy();

app.UseKentico();

app.UseAuthentication();
app.UseAuthorization();

app.Kentico().MapRoutes();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
