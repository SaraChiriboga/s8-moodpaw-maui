namespace EmocionesCaninasMoodPaw
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            // Mostrar saludo personalizado
            if (App.UsuarioActual != null)
            {
                lblBienvenida.Text = $"¡Bienvenido, {App.UsuarioActual.NombreCompleto}!";
            }
        }

        private async void OnPerrosClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PerrosPage());
        }

        private async void OnEmocionesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EmocionesPage());
        }

        private async void OnAnalisisClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AnalisisPage());
        }

        private async void OnRecomendacionesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RecomendacionesPage());
        }

        private async void OnCerrarSesionClicked(object sender, EventArgs e)
        {
            bool confirmacion = await DisplayAlert(
                "Cerrar Sesión",
                "¿Está seguro que desea cerrar sesión?",
                "Sí",
                "No"
            );

            if (confirmacion)
            {
                App.UsuarioActual = null;
                await Navigation.PopToRootAsync();
            }
        }
    }
}