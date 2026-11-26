using System.ComponentModel.DataAnnotations;

namespace EcoNexoWeb.Models;

public class Desafio
{
    public int Id { get; set; }
    public int ExpedicionId { get; set; }
    public Expedicion? Expedicion { get; set; }

    [Required]
    public string Escenario { get; set; } = string.Empty;

    [Required]
    public string Explicacion { get; set; } = string.Empty;

    public bool EsRetoDiario { get; set; }
    public List<OpcionDesafio> Opciones { get; set; } = new();
}