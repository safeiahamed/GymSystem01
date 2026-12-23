using GymSystem.Contexts;
using GymSystem.Entities.Identity;
using GymSystem.Profiles;
using GymSystem.Repositories.Classes;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Classes;
using GymSystem.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            //Add Dbcontext to application Container
            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(config =>
            {
                config.User.RequireUniqueEmail = true;
                config.Password.RequiredLength = 6;
                config.Lockout.MaxFailedAccessAttempts = 5;
            }).AddEntityFrameworkStores<GymDbContext>().AddDefaultTokenProviders();

            //Add Service IPlanRepository to container[DI]
            builder.Services.AddScoped<IPlanRepository, PlanRepository>();

            //Add Service IMemberShipRepository to container[DI]
            builder.Services.AddScoped<IMemberShipRepository, MemberShipRepository>();

            //Add Service IMemberRepository to container[DI]
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();

            //Add Service ITrainerRepository to container[DI]
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();

            //Add Service ISessionRepository to container[DI]
            builder.Services.AddScoped<ISessionRepository, SessionRepository>();


            //Add Service ISessionRepository to container[DI]
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));





            //Add Service IPlanService to container[DI]
            builder.Services.AddScoped<IPlanService,PlanService>();

            //Add Service IMemberService to container[DI]
            builder.Services.AddScoped<IMemberServices, MemberServices>();

            //Add Service ITrainerService to container[DI]
            builder.Services.AddScoped<ITrainerService, TrainerService>();

            //Add Service IMemberShipService to container[DI]
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();

            //Add Service ISessionShipService to container[DI]
            builder.Services.AddScoped<ISessionSercvice, SessionService>();
            builder.Services.AddScoped<IAttachmentService, AttachmentService>();
            builder.Services.AddScoped<IAnalyticalService, AnalyticalService>();
            builder.Services.AddScoped<IMailService, MailService>();




            //Add Service AutoMaper to container[DI]
            builder.Services.AddAutoMapper(o =>
            {
                o.AddProfile(new MappingProfile());
            });





            var app = builder.Build();

            await app.MigrateAndSeed();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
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
