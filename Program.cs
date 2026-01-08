using Serilog;
using Microsoft.AspNetCore.Localization;
using System.Globalization;


namespace SerilogLocalizationPractice
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 1️⃣ Create Serilog logger FIRST
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File(
                    path: "Logs/log-.txt",
                    rollingInterval: RollingInterval.Day
                )
                .CreateLogger();

            var builder = WebApplication.CreateBuilder(args);

            // 2️⃣ Attach Serilog to ASP.NET Core
            builder.Host.UseSerilog();

            // 3️⃣ MVC + Localization
            builder.Services.AddControllersWithViews();
            builder.Services.AddLocalization(options =>
            {
                options.ResourcesPath = "Resources";
            });

            var app = builder.Build();

            // 4️⃣ Log every HTTP request automatically
            app.UseSerilogRequestLogging();

            // 5️⃣ Localization middleware
            var cultures = new[]
            {
                new CultureInfo("en-US"),
                new CultureInfo("bn-BD")
            };

            var localizationOptions = new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("en-US"),
                SupportedCultures = cultures,
                SupportedUICultures = cultures
            };

            localizationOptions.RequestCultureProviders.Insert(
                0,
                new QueryStringRequestCultureProvider()
            );

            app.UseRequestLocalization(localizationOptions);

            // Pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Auth}/{action=Login}/{id?}");

            app.Run();
        }
    }
}
