using System.ComponentModel.DataAnnotations;

namespace EcoNexoWeb.Models;

public class Logro
{
    public int Id { get; set; }

    [Required] public string Nombre { get; set; } = string.Empty;
    public string? Icono { get; set; }
    [Required] public string Condicion { get; set; } = string.Empty;
    public int Valor { get; set; }
}