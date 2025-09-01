using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SistemaRecetasMVC.Models;

public class Categoria
{
    public int CategoriaId { get; set; }

    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300)]
    public string Descripcion { get; set; } = string.Empty;

    public bool EsActiva { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public ICollection<Receta>? Recetas { get; set; }
}
