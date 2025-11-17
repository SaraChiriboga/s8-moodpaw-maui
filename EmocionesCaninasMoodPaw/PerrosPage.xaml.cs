using EmocionesCaninasMoodPaw.Models;
using System.Collections.Generic;
using System.Linq;

namespace EmocionesCaninasMoodPaw
{
    public partial class PerrosPage : ContentPage
    {
        public PerrosPage()
        {
            InitializeComponent();
            CargarPerros();
        }

        private void CargarPerros()
        {
            var perros = App.Database.Table<Perro>()
                .Where(p => p.UsuarioId == App.UsuarioActual.Id)
                .ToList();

            collectionPerros.ItemsSource = perros;
        }

        private async void OnAgregarClicked(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text?.Trim();
            string raza = txtRaza.Text?.Trim();
            string edadTexto = txtEdad.Text?.Trim();
            string descripcion = txtDescripcion.Text?.Trim();

            // Validaciones
            if (string.IsNullOrEmpty(nombre))
            {
                await DisplayAlert("Error", "El nombre es requerido", "OK");
                return;
            }

            if (!int.TryParse(edadTexto, out int edad) || edad < 0)
            {
                await DisplayAlert("Error", "La edad debe ser un número válido", "OK");
                return;
            }

            // Crear nuevo perro
            var nuevoPerro = new Perro
            {
                Nombre = nombre,
                Raza = raza ?? "Sin especificar",
                Edad = edad,
                Descripcion = descripcion ?? "",
                UsuarioId = App.UsuarioActual.Id
            };

            App.Database.Insert(nuevoPerro);

            // Limpiar campos
            txtNombre.Text = string.Empty;
            txtRaza.Text = string.Empty;
            txtEdad.Text = string.Empty;
            txtDescripcion.Text = string.Empty;

            // Recargar lista
            CargarPerros();

            await DisplayAlert("Éxito", "Perro agregado correctamente", "OK");
        }

        private async void OnEliminarClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            int perroId = (int)button.CommandParameter;

            bool confirmacion = await DisplayAlert(
                "Confirmar",
                "¿Está seguro de eliminar este perro?",
                "Sí",
                "No"
            );

            if (confirmacion)
            {
                App.Database.Delete<Perro>(perroId);
                CargarPerros();
                await DisplayAlert("Éxito", "Perro eliminado correctamente", "OK");
            }
        }
    }
}