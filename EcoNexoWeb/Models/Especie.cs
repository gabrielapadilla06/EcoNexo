using System.ComponentModel.DataAnnotations;

namespace EcoNexoWeb.Models;

public class Especie
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    public string? NombreCientifico { get; set; }
    public string? FotoUrl { get; set; }

    [Required]
    public string Habitat { get; set; } = string.Empty;

    [Required]
    public string EstadoConservacion { get; set; } = string.Empty;
}