using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using RamziBazaz.Web.Data;
using RamziBazaz.Web.Services;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<WebIdentityDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<WebIdentityDbContext>()
    .AddDefaultTokenProviders();

//builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
//{
//    // basic rules (you can tighten later)
//    options.Password.RequiredLength = 6;
//    options.Password.RequireDigit = false;
//    options.Password.RequireUppercase = false;
//    options.Password.RequireNonAlphanumeric = false;
//})
//.AddEntityFrameworkStores<WebIdentityDbContext>()
//.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
});


builder.Services.AddHttpClient("RamziApi", (sp, client) =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var baseUrl = config["ApiSettings:BaseUrl"];
    client.BaseAddress = new Uri(baseUrl!);
});

builder.Services.AddScoped<CityApiService>();
builder.Services.AddScoped<MarketApiService>();
builder.Services.AddScoped<HotelApiService>();
builder.Services.AddScoped<ReviewApiService>();
builder.Services.AddScoped<UserApiService>();
builder.Services.AddScoped<EntityImageApiService>();
builder.Services.AddScoped<BlogApiService>();
builder.Services.AddScoped<ContentPageApiService>();
builder.Services.AddScoped<ContentBlockApiService>();
builder.Services.AddScoped<ToolsApiService>();
builder.Services.AddScoped<TradeDictionaryApiService>();
builder.Services.AddScoped<SavedItemsService>();

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services.AddRazorPages()
    .AddDataAnnotationsLocalization(); // optional, for validation messages

var app = builder.Build();

var supportedCultures = new[] { "en", "ar", "ku" };

var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("ar")
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);

// Query string first (?culture=ar), then cookie
localizationOptions.RequestCultureProviders.Insert(0, new QueryStringRequestCultureProvider());
localizationOptions.RequestCultureProviders.Insert(1, new CookieRequestCultureProvider());


using (var scope = app.Services.CreateScope())
{
    //await IdentitySeed.SeedAsync(scope.ServiceProvider);
}
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRequestLocalization(localizationOptions);

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
