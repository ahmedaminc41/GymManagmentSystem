using GymManagmentSystemG06.Contexts;
using GymManagmentSystemG06.Repositories.Classes;
using GymManagmentSystemG06.Repositories.Interfaces;
using GymManagmentSystemG06.Services.Classes;
using GymManagmentSystemG06.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystemG06
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();


            // DI Container
            builder.Services.AddScoped<IPlanRepository, PlanRepository>(); // Register For PlanRepository as Services
            builder.Services.AddScoped<IMembershipRepository, MembershipRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();


            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            //builder.Services.AddScoped<IPlanRepository, PlanRepository>(); // Register For PlanRepository as Services
            //builder.Services.AddTransient<IPlanRepository, PlanRepository>(); // Register For PlanRepository as Services
            //builder.Services.AddSingleton<IPlanRepository, PlanRepository>(); // Register For PlanRepository as Services



            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnection"]);
            });


            // Built-in Services : Built-in Function 
            // Raleted Package :  Built-in Function (Inside The Package)

            // User-Defined Services

            // 1. AddScoped
            // 2. AddTranseint
            // 3. AddSinglenton


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
