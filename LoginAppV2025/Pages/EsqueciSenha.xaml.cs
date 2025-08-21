namespace LoginAppV2025.Pages;

public partial class EsqueciSenha : ContentPage
{
    public EsqueciSenha()
    {
        InitializeComponent();
    }

    private async void OnEnviarClicked(object sender, EventArgs e)
    {
        string email = txtEmail.Text?.Trim();

        if (string.IsNullOrWhiteSpace(email))
        {
            await DisplayAlert("Erro", "Por favor, informe o e-mail.", "OK");
            return;
        }

        // Aqui você pode implementar o envio do e-mail de recuperação.
        // Exemplo: await App.BancoDados.UsuarioDataTable.EnviaRecuperacaoSenha(email);

        await DisplayAlert("Sucesso", "Se o e-mail estiver cadastrado, você receberá instruções para recuperar sua senha.", "OK");
        await Navigation.PopAsync();
    }
}