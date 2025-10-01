using Azure.Identity;
using Lab1SecureSoftwareDevelopment.Data;
using Lab1SecureSoftwareDevelopment.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Lab1SecureSoftwareDevelopment
{
    /// <summary>
    /// Program class using Main method
    /// </summary>
    public class Program
    {
   
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders()
                .AddDefaultUI();
                ;
            builder.Services.AddControllersWithViews();


            var KvUri = new Uri(builder.Configuration.GetSection("KVURI").Value);
            var azCred = new DefaultAzureCredential();

            builder.Configuration.AddAzureKeyVault(KvUri, azCred);

            SeedData.systemPassword = builder.Configuration.GetSection("Lab1SDDPassword").Value;

            var app = builder.Build();


            using (var scope = app.Services.CreateScope())
            {
                await SeedData.SeedUserAndRolesAsync(scope.ServiceProvider);
            }



            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapRazorPages();

            app.Run();
        }
    }
}
