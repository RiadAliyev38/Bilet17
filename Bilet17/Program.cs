using Bilet17.DAL;
using Bilet17.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bilet17
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));

            });

            builder.Services.AddIdentity<AppUser,IdentityRole>(ops=>

            {
                ops.Password.RequiredLength = 8;
                ops.User.RequireUniqueEmail = true;
                //ops.Lockout.AllowedForNewUsers = true;
                ops.Lockout.MaxFailedAccessAttempts = 5;
                ops.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            }
            ).AddEntityFrameworkStores<AppDbContext>().AddDefaultTokenProviders();

            var app = builder.Build();

            
           


            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
            );

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
