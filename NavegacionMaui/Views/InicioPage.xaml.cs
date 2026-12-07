using NavegacionMaui.Models;
using NavegacionMaui.Services;

namespace NavegacionMaui.Views;

public partial class InicioPage : ContentPage
{
    public InicioPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarConvocatoriasPublicas();
    }

    private void CargarConvocatoriasPublicas()
    {
        ConvocatoriasContainer.Children.Clear();

        var hoy = DateTime.Now;
        var publicadas = BecaService.Instancia.Convocatorias
            .Where(c => c.Estado == EstadoConvocatoria.Publicada && hoy <= c.FechaCierre)
            .ToList();

        if (publicadas.Count == 0)
        {
            ConvocatoriasContainer.Children.Add(new Label
            {
                Text = "No hay convocatorias abiertas en este momento.",
                FontSize = 14,
                TextColor = (Color)Application.Current!.Resources["BrandMuted"]
            });
            return;
        }

        foreach (var conv in publicadas)
        {
            var stack = new VerticalStackLayout { Spacing = 8 };

            stack.Children.Add(new Label
            {
                Text = conv.Folio,
                FontSize = 12,
                FontAttributes = FontAttributes.Bold,
                TextColor = (Color)Application.Current!.Resources["PrimaryDark"]
            });

            stack.Children.Add(new Label
            {
                Text = conv.Titulo,
                FontSize = 18,
                FontAttributes = FontAttributes.Bold,
                TextColor = (Color)Application.Current!.Resources["BrandInk"]
            });

            stack.Children.Add(new Label
            {
                Text = $"Área: {conv.Area}",
                FontSize = 14,
                TextColor = (Color)Application.Current!.Resources["BrandInk"]
            });

            stack.Children.Add(new Label
            {
                Text = $"Monto: {conv.Monto}",
                FontSize = 14,
                TextColor = (Color)Application.Current!.Resources["BrandInk"]
            });

            stack.Children.Add(new Label
            {
                Text = $"Cierre: {conv.FechaCierre:dd/MM/yyyy}",
                FontSize = 13,
                TextColor = (Color)Application.Current!.Resources["BrandMuted"]
            });

            var gridBotones = new Grid
            {
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Star }
                },
                ColumnSpacing = 10,
                Margin = new Thickness(0, 6, 0, 0)
            };

            var btnDetalles = new Button
            {
                Text = "Detalles y avisos",
                BackgroundColor = (Color)Application.Current!.Resources["Secondary"],
                TextColor = (Color)Application.Current!.Resources["SecondaryDarkText"],
                CornerRadius = 4
            };
            btnDetalles.Clicked += async (s, e) => await MostrarDetallesConvocatoriaAsync(conv);

            var btnUnirse = new Button
            {
                Text = "Unirse",
                BackgroundColor = (Color)Application.Current!.Resources["Primary"],
                TextColor = (Color)Application.Current!.Resources["PrimaryDarkText"],
                CornerRadius = 4
            };
            btnUnirse.Clicked += async (s, e) => await Navigation.PushAsync(new InscripcionPage(conv));

            gridBotones.Add(btnDetalles, 0, 0);
            gridBotones.Add(btnUnirse, 1, 0);
            stack.Children.Add(gridBotones);

            var frame = new Frame
            {
                Padding = 14,
                BackgroundColor = (Color)Application.Current!.Resources["BrandSurface"],
                BorderColor = (Color)Application.Current!.Resources["BrandBorder"],
                CornerRadius = 4,
                HasShadow = false,
                Content = stack
            };

            ConvocatoriasContainer.Children.Add(frame);
        }
    }

    private async Task MostrarDetallesConvocatoriaAsync(Convocatoria conv)
    {
        string avisosTexto = conv.Avisos.Count > 0
            ? string.Join("\n", conv.Avisos.Select(a => $"• {a.Titulo}: {a.Contenido}"))
            : "Sin avisos publicados.";

        string detalle = $"{conv.Descripcion}\n\n" +
                         $"Objetivos: {conv.Objetivos}\n" +
                         $"Requisitos: {conv.Requisitos}\n" +
                         $"Documentación: {conv.Documentacion}\n\n" +
                         $"Avisos:\n{avisosTexto}";

        await DisplayAlert($"{conv.Folio} - {conv.Titulo}", detalle, "Cerrar");
    }

    private async void OnExplorarClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Oportunidades", "Selecciona cualquier convocatoria disponible abajo para ver sus detalles o inscribirte.", "OK");
    }

    private async void OnAdminLoginClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new LoginPage());
    }
}