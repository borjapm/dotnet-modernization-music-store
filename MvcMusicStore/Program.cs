using Microsoft.EntityFrameworkCore;
using MvcMusicStore.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Migrated from Global.asax RegisterGlobalFilters:
    // filters.Add(new HandleErrorAttribute()) — in ASP.NET Core, the exception
    // handler middleware replaces HandleErrorAttribute for global error handling.
});

// Register EF Core DbContext (connection string from appsettings.json).
builder.Services.AddDbContext<MusicStoreEntities>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MusicStoreEntities")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Migrated from Global.asax RegisterRoutes: Default route.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// NOTE: Database.SetInitializer(new SampleData()) was removed.
// EF Core migrations replace the legacy database initializer.

app.Run();
