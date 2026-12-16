using Microsoft.EntityFrameworkCore;
using Proyecto_Grupo1.Data;
using QuestPDF.Infrastructure;

namespace Proyecto_Grupo1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Licencia QuestPDF (Community) para generar los PDF de cotizaciones.
            QuestPDF.Settings.License = LicenseType.Community;

            var builder = WebApplication.CreateBuilder(args);

            // --- BLOQUE 1: REGISTRO DE SERVICIOS (ANTES DE builder.Build()) ---
            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add<Proyecto_Grupo1.Filters.AuditoriaActionFilter>();
            });
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Servicios de sesión y acceso a HttpContext en vistas
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });
            builder.Services.AddHttpContextAccessor();

            var app = builder.Build();

            // --- BLOQUE 2: PIPELINE HTTP (DESPUÉS DE builder.Build()) ---
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            // Activa la sesión antes de autorización y rutas
            app.UseSession();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Login}/{action=Index}/{id?}");

            app.Run();
        }
    }
}