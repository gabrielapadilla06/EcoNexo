using System.ComponentModel.DataAnnotations;

namespace EcoNexoWeb.Models;

public class OpcionDesafio
{
    public int Id { get; set; }
    public int DesafioId { get; set; }
    public Desafio? Desafio { get; set; }

    [Required]
    public string Texto { get; set; } = string.Empty;

    [Range(-50, 50)]
    public int ImpactoSalud { get; set; }

    public bool EsCorrecta { get; set; }
}