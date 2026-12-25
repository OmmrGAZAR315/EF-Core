using GymManagement.Contexts;
using GymManagement.Profiles;
using GymManagement.Repositories.Classes;
using GymManagement.Repositories.Interfaces;
using GymManagement.Services.Classes;
using GymManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagement;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllersWithViews();
        #region Services
        builder.Services.AddDbContext<GymDbContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
        });
        builder.Services.AddScoped<IPlanRepository, PlanRepository>();
        builder.Services.AddScoped<IMembershipRepository,MembershipRepository>();
        builder.Services.AddScoped<IPlanService, PlanService>();
        builder.Services.AddScoped<IMemberRepository, MemberRepository>();
        builder.Services.AddScoped<IMemberService, MemberService>();
        builder.Services.AddAutoMapper(config =>
        {
            config.AddProfile(new MappingProfile());
        });
        #endregion

        var app = builder.Build();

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
            pattern: "{controller=Home}/{action=Index}/{id?}");

        app.Run();
    }
}
