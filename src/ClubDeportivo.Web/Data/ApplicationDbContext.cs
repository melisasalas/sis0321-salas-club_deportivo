using ClubDeportivo.Web.Models;
using ClubDeportivo.Web.Models.Entities;
using ClubDeportivo.Web.Models.ReadModels;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClubDeportivo.Web.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Socio> Socios => Set<Socio>();
    public DbSet<Cuota> Cuotas => Set<Cuota>();
    public DbSet<Pago> Pagos => Set<Pago>();

    public DbSet<SaldoSocioView> SaldosSocios =>
        Set<SaldoSocioView>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Socio>()
            .HasIndex(s => s.Documento)
            .IsUnique();

        builder.Entity<Cuota>()
            .HasIndex(c => new { c.SocioId, c.Periodo })
            .IsUnique();

        builder.Entity<Cuota>()
            .HasOne(c => c.Socio)
            .WithMany(s => s.Cuotas)
            .HasForeignKey(c => c.SocioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Pago>()
            .HasIndex(p => p.CuotaId)
            .IsUnique();

        builder.Entity<Pago>()
            .HasOne(p => p.Cuota)
            .WithOne(c => c.Pago)
            .HasForeignKey<Pago>(p => p.CuotaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ApplicationUser>()
            .HasOne(u => u.Socio)
            .WithOne()
            .HasForeignKey<ApplicationUser>(u => u.SocioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ApplicationUser>()
            .HasIndex(u => u.SocioId)
            .IsUnique()
            .HasFilter("\"SocioId\" IS NOT NULL");

        // Vista SQL de consulta: no genera una tabla.
        builder.Entity<SaldoSocioView>()
            .HasNoKey()
            .ToView("vw_saldos_socios");
    }
}