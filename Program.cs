using LnkMaker.Components;
using LnkMaker.Context;
using LnkMaker.Services;
using Microsoft.EntityFrameworkCore;

namespace LnkMaker
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddDatabase(builder.Configuration);

            builder.Services.AddSingleton(new HashidsNet.Hashids(builder.Configuration.GetSection("Hashids")["Salt"], 6));
            builder.Services.AddSingleton<QRCodeService>();

            builder.Services.AddHostedService<CleanerService>();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ShortContext>();
                db.Database.EnsureCreated();
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            //app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
