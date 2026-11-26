using System.ComponentModel.DataAnnotations;

namespace EcoNexoWeb.Models;

public class PreguntaTrivia
{
    public int Id { get; set; }
    public int ExpedicionId { get; set; }
    public Expedicion? Expedicion { get; set; }

    [Required] public string Enunciado { get; set; } = string.Empty;
    [Required] public string OpcionA { get; set; } = string.Empty;
    [Required] public string OpcionB { get; set; } = string.Empty;
    [Required] public string OpcionC { get; set; } = string.Empty;
    [Required] public string OpcionD { get; set; } = string.Empty;

    [Required, RegularExpression("[ABCD]")]
    public string RespuestaCorrecta { get; set; } = "A";

    [Required] public string Explicacion { get; set; } = string.Empty;
}