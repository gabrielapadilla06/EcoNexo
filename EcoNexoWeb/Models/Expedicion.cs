using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EcoNexoWeb.Models;

public class Expedicion
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    public string Region { get; set; } = string.Empty;

    [Precision(9, 6)] public decimal Latitud { get; set; }
    [Precision(9, 6)] public decimal Longitud { get; set; }

    [Range(1, 5)]
    public int Dificultad { get; set; } = 1;

    public int Orden { get; set; }
    public bool Activo { get; set; } = true;
}