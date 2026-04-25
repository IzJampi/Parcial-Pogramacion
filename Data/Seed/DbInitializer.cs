using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Parcial_Pogramacion.Models;

namespace Parcial_Pogramacion.Data.Seed
{
    public static class DbInitializer
    {
        public static async Task InicializarAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // 🔥 Aplicar migraciones automáticamente
            await context.Database.MigrateAsync();

            // 🔴 1. Crear Rol Coordinador
            string rol = "Coordinador";

            if (!await roleManager.RoleExistsAsync(rol))
            {
                await roleManager.CreateAsync(new IdentityRole(rol));
            }

            // 🔴 2. Crear usuario inicial
            string email = "coordinador@demo.com";
            string password = "Admin123!";

            var usuario = await userManager.FindByEmailAsync(email);

            if (usuario == null)
            {
                usuario = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(usuario, password);
                await userManager.AddToRoleAsync(usuario, rol);
            }

            // 🔴 3. Crear cursos iniciales
            if (!context.Cursos.Any())
            {
                var cursos = new List<Curso>
                {
                    new Curso
                    {
                        Codigo = "CS101",
                        Nombre = "Programación I",
                        Creditos = 3,
                        CupoMaximo = 30,
                        HorarioInicio = DateTime.Today.AddHours(8),
                        HorarioFin = DateTime.Today.AddHours(10),
                        Activo = true
                    },
                    new Curso
                    {
                        Codigo = "CS102",
                        Nombre = "Base de Datos",
                        Creditos = 4,
                        CupoMaximo = 25,
                        HorarioInicio = DateTime.Today.AddHours(10),
                        HorarioFin = DateTime.Today.AddHours(12),
                        Activo = true
                    },
                    new Curso
                    {
                        Codigo = "CS103",
                        Nombre = "Arquitectura de Software",
                        Creditos = 3,
                        CupoMaximo = 20,
                        HorarioInicio = DateTime.Today.AddHours(14),
                        HorarioFin = DateTime.Today.AddHours(16),
                        Activo = true
                    }
                };

                context.Cursos.AddRange(cursos);
                await context.SaveChangesAsync();
            }
        }
    }
}