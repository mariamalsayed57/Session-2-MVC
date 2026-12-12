using GymManagmentSystem.Contexts;
using GymManagmentSystem.DataSeeding;
using GymManagmentSystem.Interfaces;
using GymManagmentSystem.Proflles;
using GymManagmentSystem.Repositories.Classes;
using GymManagmentSystem.Repositories.Interfaces;
using GymManagmentSystem.Services.Classes;
using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace GymManagmentSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register services
            builder.Services.AddControllersWithViews(o =>
            {
                o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });

            builder.Services.AddDbContext<GymdbContext>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString(
                        "DefaultConnection"));
            });

            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });

            #region Repository
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();
            builder.Services.AddScoped<IMemberShipRepository, MemberShipRepository>();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<ITrainerRepository,TraineerRepository>();
            #endregion

            #region Services
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<ITraineerService, TraineerService>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();
            #endregion
            

            // Build the application
            var app = builder.Build();

            #region Data Seeding And Migrate Database
            await app.MigrateAndSeedingDatabase();
            #endregion

            // Configure the HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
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