
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Data.Entity;
using MvcMusicStore.Models;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace MvcMusicStore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add connection strings
            builder.Configuration.AddInMemoryCollection(new Dictionary<string, string> {
                { "ConnectionStrings:MusicStoreEntities", "Data Source=.;Initial Catalog=MusicStore;Integrated Security=SSPI" },
                { "ConnectionStrings:identitydb", "Data Source=.;Initial Catalog=Identity;Integrated Security=SSPI" }
            });

            // Add services to the container
            builder.Services.AddControllersWithViews(options =>
            {
                // Replace HandleErrorAttribute with error handling middleware
                options.EnableEndpointRouting = false;
            });

            // Add areas support
            builder.Services.AddMvc().AddMvcOptions(options =>
            {
                // Client validation is enabled by default in .NET Core
            });

            // Add authentication (migrated from Forms Authentication)
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/LogOn";
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(2880);
                });

            // Add session support
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(2880);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Database initializer will be set directly
            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();

            // Initialize the database
using (var scope = app.Services.CreateScope())
            {
// Set database initializer directly using EF6 approach
                Database.SetInitializer(new SampleData());

                // Configure Entity Framework with connection string
                System.Data.Entity.Database.DefaultConnectionFactory =
                    new System.Data.Entity.Infrastructure.SqlConnectionFactory(
                        builder.Configuration.GetConnectionString("MusicStoreEntities"));
            }

            // Configure routes
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                    name: "ignore",
                    pattern: "{resource}.axd/{*pathInfo}",
                    defaults: new { controller = "Error", action = "NotFound" });

                // Register all areas
                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
            });

            app.Run();
        }
    }
}
