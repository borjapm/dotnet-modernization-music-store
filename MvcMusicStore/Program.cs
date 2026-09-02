using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MvcMusicStore.Models;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Services
// ---------------------------------------------------------------------------

// EF Core — MusicStoreEntities (migrated from Entity Framework 4.3.1)
builder.Services.AddDbContext<MusicStoreEntities>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MusicStoreEntities")));

// ASP.NET Core Identity (replaces FormsAuthentication / SqlMembershipProvider)
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        // Relax password rules to match the original MVC Music Store defaults
        options.Password.RequireDigit = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequiredLength = 6;
    })
    .AddEntityFrameworkStores<MusicStoreEntities>()
    .AddDefaultTokenProviders();

// Cookie authentication configuration (replaces <authentication mode="Forms">)
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/LogOn";
    options.LogoutPath = "/Account/LogOff";
    options.AccessDeniedPath = "/Account/LogOn";
});

// Session (required by ShoppingCart — uses ISession SetString / GetString)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

// MVC with views (replaces FilterConfig.RegisterGlobalFilters — HandleErrorAttribute
// is superseded by UseExceptionHandler middleware below)
builder.Services.AddControllersWithViews();

// Database seeder (replaces Database.SetInitializer<MusicStoreEntities>(new SampleData()))
builder.Services.AddHostedService<SampleData>();

// ---------------------------------------------------------------------------
// Middleware pipeline
// ---------------------------------------------------------------------------

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    // Replaces GlobalFilters → HandleErrorAttribute from Global.asax.cs
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Authentication & Authorization (replaces Application_AuthenticateRequest)
app.UseAuthentication();
app.UseAuthorization();

// Session must be after routing and before endpoints
app.UseSession();

// Default route (replaces RouteConfig.RegisterRoutes from Global.asax.cs)
// Original: routes.MapRoute("Default", "{controller}/{action}/{id}",
//           new { controller = "Home", action = "Index", id = UrlParameter.Optional })
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
