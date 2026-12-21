using ClubDeportivo.Web.Constants;
using ClubDeportivo.Web.Models;
using Microsoft.AspNetCore.Identity;

namespace ClubDeportivo.Web.Data;

public static class IdentitySeeder
{
    public static async Task InicializarAsync(
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        var roleManager = serviceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = serviceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        // Crear los tres roles si todavía no existen.
        foreach (var nombreRol in Roles.Todos)
        {
            if (!await roleManager.RoleExistsAsync(nombreRol))
            {
                var resultado = await roleManager.CreateAsync(
                    new IdentityRole(nombreRol));

                if (!resultado.Succeeded)
                {
                    throw new Exception(
                        $"No se pudo crear el rol {nombreRol}: " +
                        string.Join(", ", resultado.Errors.Select(e => e.Description)));
                }
            }
        }

        // Obtener las credenciales desde User Secrets.
        var email = configuration["AdminSeed:Email"];
        var password = configuration["AdminSeed:Password"];

        // No crear una cuenta si no se configuraron las credenciales.
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var administrador = await userManager.FindByEmailAsync(email);

        // Crear el administrador si todavía no existe.
        if (administrador is null)
        {
            administrador = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var resultado = await userManager.CreateAsync(
                administrador,
                password);

            if (!resultado.Succeeded)
            {
                throw new Exception(
                    "No se pudo crear el administrador: " +
                    string.Join(", ", resultado.Errors.Select(e => e.Description)));
            }
        }

        // Garantizar que tenga el rol Administrador.
        if (!await userManager.IsInRoleAsync(
            administrador, Roles.Administrador))
        {
            var resultado = await userManager.AddToRoleAsync(
                administrador, Roles.Administrador);

            if (!resultado.Succeeded)
            {
                throw new Exception(
                    "No se pudo asignar el rol Administrador: " +
                    string.Join(", ", resultado.Errors.Select(e => e.Description)));
            }
        }
    }
}