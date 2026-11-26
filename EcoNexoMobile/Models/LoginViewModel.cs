using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace EcoNexoMobile.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    [ObservableProperty] private string correo = string.Empty;
    [ObservableProperty] private string contrasena = string.Empty;

    [RelayCommand]
    private async Task IngresarAsync()
    {
        try
        {
            await Shell.Current.GoToAsync("//main");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.ToString(), "OK");
        }
    }
}