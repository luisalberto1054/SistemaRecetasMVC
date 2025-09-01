using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SistemaRecetasMVC.Models;

public class Usuario
{
    public int UsuarioId { get; set; }

    [Required, StringLength(50)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Apellido { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [StringLength(30)]
    public string Rol { get; set; } = string.Empty;

    public ICollection<Receta>? Recetas { get; set; }
}
