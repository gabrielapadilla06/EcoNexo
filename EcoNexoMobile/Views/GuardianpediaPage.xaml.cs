using EcoNexoMobile.ViewModels;

namespace EcoNexoMobile.Views;

public partial class GuardianpediaPage : ContentPage
{
    public GuardianpediaPage(GuardianpediaViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}