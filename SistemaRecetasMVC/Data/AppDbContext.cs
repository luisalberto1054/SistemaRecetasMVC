using Microsoft.EntityFrameworkCore;
using SistemaRecetasMVC.Models;

namespace SistemaRecetasMVC.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Receta> Recetas => Set<Receta>();
    public DbSet<Ingrediente> Ingredientes => Set<Ingrediente>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<RecetaIngrediente> RecetaIngredientes => Set<RecetaIngrediente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<RecetaIngrediente>()
            .HasOne(ri => ri.Receta)
            .WithMany(r => r.RecetaIngredientes)
            .HasForeignKey(ri => ri.RecetaId);

        modelBuilder.Entity<RecetaIngrediente>()
            .HasOne(ri => ri.Ingrediente)
            .WithMany(i => i.RecetaIngredientes)
            .HasForeignKey(ri => ri.IngredienteId);

        // Seed
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { CategoriaId = 1, Nombre = "Postres", Descripcion = "Dulces", EsActiva = true, FechaCreacion = System.DateTime.UtcNow },
            new Categoria { CategoriaId = 2, Nombre = "Entrada", Descripcion = "Aperitivos", EsActiva = true, FechaCreacion = System.DateTime.UtcNow }
        );
        modelBuilder.Entity<Usuario>().HasData(
            new Usuario { UsuarioId = 1, Nombre = "Admin", Apellido = "Sistema", Email = "admin@example.com", Rol = "Admin" },
            new Usuario { UsuarioId = 2, Nombre = "Chef", Apellido = "Usuario", Email = "chef@example.com", Rol = "Editor" }
        );
        modelBuilder.Entity<Ingrediente>().HasData(
            new Ingrediente { IngredienteId = 1, Nombre = "Harina", Cantidad = 1000, Unidad = "g", Calorias = 364 },
            new Ingrediente { IngredienteId = 2, Nombre = "Azúcar", Cantidad = 500, Unidad = "g", Calorias = 387 }
        );
        modelBuilder.Entity<Receta>().HasData(
            new Receta { RecetaId = 1, Nombre = "Panqueques", Descripcion = "Rápidos y esponjosos", TiempoPreparacion = 20, Dificultad = "Fácil", CategoriaId = 1, UsuarioId = 2 }
        );
        modelBuilder.Entity<RecetaIngrediente>().HasData(
            new RecetaIngrediente { RecetaIngredienteId = 1, RecetaId = 1, IngredienteId = 1, Cantidad = 200, Unidad = "g" },
            new RecetaIngrediente { RecetaIngredienteId = 2, RecetaId = 1, IngredienteId = 2, Cantidad = 50, Unidad = "g" }
        );
    }
}
