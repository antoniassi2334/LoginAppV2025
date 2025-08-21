using LoginAppV2025.Model;

namespace LoginAppV2025.Pages
{
    public partial class Perfil : ContentPage
    {

        public Perfil(Usuario usuario)
        {
            InitializeComponent();
            string email = lblEmail.Text;
            string Nome = lblNome.Text;
            // Preenche os labels com os dados recebidos
        }

        private async void btnVoltar_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync(); // Volta para a página anterior
        }
    }
}