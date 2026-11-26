using System.Collections.ObjectModel;
using EcoNexoMobile.Models;

namespace EcoNexoMobile.ViewModels;

public class GuardianpediaViewModel
{
    public ObservableCollection<Especie> Especies { get; } = new()
    {
        new Especie { Id = 1, Nombre = "Oso de anteojos", Habitat = "Páramos y bosques andinos", EstadoConservacion = "Vulnerable" },
        new Especie { Id = 2, Nombre = "Cóndor andino", Habitat = "Cordillera de los Andes", EstadoConservacion = "Vulnerable" },
        new Especie { Id = 3, Nombre = "Jaguar", Habitat = "Selva amazónica", EstadoConservacion = "Casi amenazado" },
        new Especie { Id = 4, Nombre = "Delfín rosado", Habitat = "Ríos de la Amazonía", EstadoConservacion = "En peligro" }
    };
}