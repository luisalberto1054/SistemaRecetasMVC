using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SistemaRecetasMVC.Models;

public class Receta
{
    public int RecetaId { get; set; }

    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(500)]
    public string Descripcion { get; set; } = string.Empty;

    public int TiempoPreparacion { get; set; } // minutos

    [StringLength(50)]
    public string Dificultad { get; set; } = string.Empty;

    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public ICollection<RecetaIngrediente>? RecetaIngredientes { get; set; }
}
