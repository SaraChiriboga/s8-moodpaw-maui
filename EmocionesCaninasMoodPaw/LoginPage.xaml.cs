using EmocionesCaninasMoodPaw.Models;

namespace EmocionesCaninasMoodPaw
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text?.Trim();
            string contraseña = txtContraseña.Text?.Trim();

            // Validar campos vacíos
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contraseña))
            {
                lblMensaje.Text = "Por favor complete todos los campos";
                lblMensaje.IsVisible = true;
                return;
            }

            // Buscar usuario en la base de datos
            var usuarioEncontrado = App.Database.Table<Usuario>()
                .FirstOrDefault(u => u.NombreUsuario == usuario && u.Contraseña == contraseña);

            if (usuarioEncontrado != null)
            {
                // Login exitoso
                App.UsuarioActual = usuarioEncontrado;
                lblMensaje.IsVisible = false;

                // Navegar a MainPage
                await Navigation.PushAsync(new MainPage());
            }
            else
            {
                // Login fallido
                lblMensaje.Text = "Usuario o contraseña incorrectos";
                lblMensaje.IsVisible = true;
                txtContraseña.Text = string.Empty;
            }
        }
    }
}