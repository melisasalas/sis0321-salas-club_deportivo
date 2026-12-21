namespace ClubDeportivo.Web.Constants;

public static class Roles
{
    public const string Administrador = "Administrador";
    public const string Secretaria = "Secretaria";
    public const string Socio = "Socio";

    public static readonly string[] Todos =
    {
        Administrador,
        Secretaria,
        Socio
    };
}