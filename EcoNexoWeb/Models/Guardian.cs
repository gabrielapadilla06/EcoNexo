using System.ComponentModel.DataAnnotations;

namespace EcoNexoWeb.Models;

public class Guardian
{
    public int Id { get; set; }

    [Required, StringLength(40)]
    public string Alias { get; set; } = string.Empty;

    public string? Avatar { get; set; }
    public int Semillas { get; set; }
    public int Nivel { get; set; } = 1;
    public bool Activo { get; set; } = true;

    public string? UsuarioId { get; set; } // Id del usuario de Identity
}