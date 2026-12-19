using ClubDeportivo.Web.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace ClubDeportivo.Web.Models;

public class ApplicationUser : IdentityUser
{
    public int? SocioId { get; set; }

    public Socio? Socio { get; set; }
}
