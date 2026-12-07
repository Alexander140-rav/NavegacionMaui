using NavegacionMaui.Services;

namespace NavegacionMaui.Views;

public partial class LoginPage : ContentPage
{
    private bool _esModoRegistro = false;

    public LoginPage()
    {
        InitializeComponent();
        RolPicker.SelectedIndex = 0; // "Usuario" por defecto
    }

    private void OnCambiarModoClicked(object sender, EventArgs e)
    {
        _esModoRegistro = !_esModoRegistro;

        RegistroCamposLayout.IsVisible = _esModoRegistro;
        TituloLabel.Text = _esModoRegistro ? "Crear Cuenta" : "Iniciar Sesión";
        SubtituloLabel.Text = _esModoRegistro
            ? "Registra un nuevo usuario o administrador en la base de datos SQLite."
            : "Ingresa con tu cuenta de administrador o aspirante, o crea una cuenta nueva.";
        AccionPrincipalBtn.Text = _esModoRegistro ? "Registrar cuenta" : "Iniciar sesión";
        CambiarModoBtn.Text = _esModoRegistro
            ? "¿Ya tienes cuenta? Iniciar sesión"
            : "¿No tienes cuenta? Crear cuenta nueva";
    }

    private async void OnAccionPrincipalClicked(object sender, EventArgs e)
    {
        string correo = CorreoEntry.Text ?? string.Empty;
        string pass = ContrasenaEntry.Text ?? string.Empty;

        if (_esModoRegistro)
        {
            string nombre = NombreEntry.Text ?? string.Empty;
            string rol = RolPicker.SelectedItem?.ToString() ?? "Usuario";

            var resultado = BecaService.Instancia.RegistrarUsuario(nombre, correo, pass, rol);
            if (resultado.Exito)
            {
                await DisplayAlert("Cuenta creada", $"{resultado.Mensaje}\nYa puedes iniciar sesión como {rol}.", "Continuar");
                NombreEntry.Text = string.Empty;
                ContrasenaEntry.Text = string.Empty;
                OnCambiarModoClicked(sender, e); // Regresa a modo Iniciar Sesión
            }
            else
            {
                await DisplayAlert("No se pudo registrar", resultado.Mensaje, "Corregir");
            }
            return;
        }

        var usuario = BecaService.Instancia.IniciarSesion(correo, pass);
        if (usuario is null)
        {
            await DisplayAlert("Acceso denegado", "Correo o contraseña incorrectos.", "Reintentar");
            return;
        }

        if (usuario.Rol == "Admin")
        {
            await Navigation.PushAsync(new AdminPanelPage());
        }
        else
        {
            await Navigation.PushAsync(new InicioPage());
        }
    }
}