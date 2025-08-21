using LoginAppV2025.Model;

namespace LoginAppV2025.Pages;

public partial class HomePage : ContentPage
{
    public HomePage(Usuario usuario)
    {
        InitializeComponent();
        App.Usuario = usuario;
    }

    private async void OnPerfilButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Perfil(App.Usuario));
    }

}