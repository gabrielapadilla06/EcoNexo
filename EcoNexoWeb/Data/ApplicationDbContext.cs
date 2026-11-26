using EcoNexoWeb.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EcoNexoWeb.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Guardian> Guardianes { get; set; } = null!;
    public DbSet<Expedicion> Expediciones { get; set; } = null!;
    public DbSet<Especie> Especies { get; set; } = null!;

    public DbSet<Desafio> Desafios { get; set; } = null!;
    public DbSet<OpcionDesafio> OpcionesDesafio { get; set; } = null!;
    public DbSet<PreguntaTrivia> PreguntasTrivia { get; set; } = null!;
    public DbSet<Logro> Logros { get; set; } = null!;
}