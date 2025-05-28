
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authentication.Cookies;
using MvcMusicStore.Models;

    namespace MvcMusicStore
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add connection strings from Web.config
                builder.Configuration.GetSection("ConnectionStrings").GetChildren().ToList().ForEach(x =>
                {
                    builder.Configuration[x.Key] = x.Value;
                });

                // Register MusicStoreEntities with EF6
                builder.Services.AddScoped<MusicStoreEntities>();

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Add authentication (replacing Forms Authentication)
                builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                    .AddCookie(options =>
                    {
                        options.LoginPath = "/Account/LogOn";
                        options.ExpireTimeSpan = TimeSpan.FromMinutes(2880);
                    });

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews(options =>
                {
                    // Replace HandleErrorAttribute with ASP.NET Core's error handling
                    // The global exception handling is now handled by UseExceptionHandler middleware
                });

                // Register all areas
                builder.Services.AddMvc()
                    .AddMvcOptions(options => {});

                // Add client-side validation (from Web.config appSettings)
                builder.Services.AddMvc().AddViewOptions(options =>
                {
                    options.HtmlHelperOptions.ClientValidationEnabled = true;
                });

                var app = builder.Build();

                // Initialize database
using (var scope = app.Services.CreateScope())
                {
                    System.Data.Entity.Database.SetInitializer(new SampleData());
                    var context = scope.ServiceProvider.GetRequiredService<MusicStoreEntities>();
                    // Access the context to trigger initialization
                    context.Database.Initialize(force: true);
                }

                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                // Ignore .axd files (equivalent to routes.IgnoreRoute)
                app.UseRouting();

                app.UseAuthentication();
                app.UseAuthorization();

                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }
    }