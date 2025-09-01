using System.ComponentModel.DataAnnotations;

namespace SistemaRecetasMVC.Models;

public class RecetaIngrediente
{
    public int RecetaIngredienteId { get; set; }

    public int RecetaId { get; set; }
    public int IngredienteId { get; set; }

    public double Cantidad { get; set; }

    [StringLength(20)]
    public string Unidad { get; set; } = string.Empty;

    public Receta? Receta { get; set; }
    public Ingrediente? Ingrediente { get; set; }
}
