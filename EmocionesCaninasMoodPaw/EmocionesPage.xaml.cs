using EmocionesCaninasMoodPaw.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EmocionesCaninasMoodPaw
{
    public partial class EmocionesPage : ContentPage
    {
        private List<Perro> perrosUsuario;

        public EmocionesPage()
        {
            InitializeComponent();
            CargarPerros();
            CargarEmociones();

            // Actualizar label de intensidad
            sliderIntensidad.ValueChanged += (s, e) =>
            {
                lblIntensidad.Text = ((int)e.NewValue).ToString();
            };
        }

        private void CargarPerros()
        {
            perrosUsuario = App.Database.Table<Perro>()
                .Where(p => p.UsuarioId == App.UsuarioActual.Id)
                .ToList();

            pickerPerros.ItemsSource = perrosUsuario.Select(p => p.Nombre).ToList();
        }

        private void CargarEmociones()
        {
            // Obtener IDs de perros del usuario
            var idsPerros = perrosUsuario.Select(p => p.Id).ToList();

            // Obtener emociones
            var emociones = App.Database.Table<Emocion>()
                .Where(e => idsPerros.Contains(e.PerroId))
                .ToList()
                .OrderByDescending(e => e.Fecha)
                .ToList();

            // Agregar nombre del perro a cada emoción
            var emocionesConNombre = emociones.Select(e => new
            {
                e.Id,
                e.PerroId,
                PerroNombre = perrosUsuario.FirstOrDefault(p => p.Id == e.PerroId)?.Nombre ?? "Desconocido",
                e.EstadoEmocional,
                e.Intensidad,
                e.Observaciones,
                e.Fecha
            }).ToList();

            collectionEmociones.ItemsSource = emocionesConNombre;
        }

        private async void OnRegistrarClicked(object sender, EventArgs e)
        {
            // Validar perro seleccionado
            if (pickerPerros.SelectedIndex == -1)
            {
                await DisplayAlert("Error", "Debe seleccionar un perro", "OK");
                return;
            }

            // Validar estado seleccionado
            if (pickerEstado.SelectedIndex == -1)
            {
                await DisplayAlert("Error", "Debe seleccionar un estado emocional", "OK");
                return;
            }

            var perroSeleccionado = perrosUsuario[pickerPerros.SelectedIndex];
            string estadoSeleccionado = pickerEstado.SelectedItem.ToString();

            var nuevaEmocion = new Emocion
            {
                PerroId = perroSeleccionado.Id,
                EstadoEmocional = estadoSeleccionado,
                Intensidad = (int)sliderIntensidad.Value,
                Observaciones = txtObservaciones.Text ?? "",
                Fecha = DateTime.Now
            };

            App.Database.Insert(nuevaEmocion);

            // Limpiar formulario
            pickerPerros.SelectedIndex = -1;
            pickerEstado.SelectedIndex = -1;
            sliderIntensidad.Value = 5;
            txtObservaciones.Text = string.Empty;

            // Recargar lista
            CargarEmociones();

            await DisplayAlert("Éxito", "Emoción registrada correctamente", "OK");
        }

        private async void OnEliminarClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            int emocionId = (int)button.CommandParameter;

            bool confirmacion = await DisplayAlert(
                "Confirmar",
                "¿Está seguro de eliminar este registro?",
                "Sí",
                "No"
            );

            if (confirmacion)
            {
                App.Database.Delete<Emocion>(emocionId);
                CargarEmociones();
                await DisplayAlert("Éxito", "Registro eliminado correctamente", "OK");
            }
        }
    }
}