using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Parcial_Pogramacion.Models; // 🔥 IMPORTANTE

namespace Parcial_Pogramacion.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Curso> Cursos { get; set; }
    public DbSet<Matricula> Matriculas { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Código único
        builder.Entity<Curso>()
            .HasIndex(c => c.Codigo)
            .IsUnique();

        // Creditos > 0
        builder.Entity<Curso>()
            .HasCheckConstraint("CK_Curso_Creditos", "Creditos > 0");

        // HorarioInicio < HorarioFin
        builder.Entity<Curso>()
            .HasCheckConstraint("CK_Curso_Horario", "HorarioInicio < HorarioFin");

        // Usuario no puede repetir curso
        builder.Entity<Matricula>()
            .HasIndex(m => new { m.CursoId, m.UsuarioId })
            .IsUnique();
    }
}