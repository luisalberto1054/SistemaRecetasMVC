using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SistemaRecetasMVC.Models;

public class Ingrediente
{
    public int IngredienteId { get; set; }

    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public double Cantidad { get; set; }

    [StringLength(20)]
    public string Unidad { get; set; } = string.Empty;

    public int Calorias { get; set; }

    public ICollection<RecetaIngrediente>? RecetaIngredientes { get; set; }
}
