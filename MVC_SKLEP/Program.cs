using Microsoft.EntityFrameworkCore;
using MVC_SKLEP.Models;
using Microsoft.AspNetCore.Authentication.Cookies;


namespace MVC_SKLEP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<MyDbContext>(o =>
                    o.UseSqlite("Data Source=sklep.db"));

            builder.Services.AddAuthentication("cookie")
                .AddCookie("cookie", options =>
                {
                    options.Cookie.Name = "MyAuthCookie";
                    options.LoginPath = "/Login/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                });
            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();


            app.UseStaticFiles();
            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
