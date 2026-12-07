using NavegacionMaui.Services;

namespace NavegacionMaui.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string correo = CorreoEntry.Text ?? string.Empty;
        string pass = ContrasenaEntry.Text ?? string.Empty;

        if (BecaService.Instancia.ValidarLogin(correo, pass))
        {
            await Navigation.PushAsync(new AdminPanelPage());
        }
        else
        {
            await DisplayAlert("Acceso denegado", "Correo o contraseña incorrectos.", "Reintentar");
        }
    }
}