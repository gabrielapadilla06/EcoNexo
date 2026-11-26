namespace EcoNexoMobile.Models;

public class Especie
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Habitat { get; set; } = string.Empty;
    public string EstadoConservacion { get; set; } = string.Empty;
    public string FotoUrl { get; set; } = "dotnet_bot.png";
}