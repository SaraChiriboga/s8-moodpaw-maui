using EmocionesCaninasMoodPaw.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EmocionesCaninasMoodPaw
{
    public partial class AnalisisPage : ContentPage
    {
        private List<Perro> perrosUsuario;

        public AnalisisPage()
        {
            InitializeComponent();
            CargarPerros();
        }

        private void CargarPerros()
        {
            perrosUsuario = App.Database.Table<Perro>()
                .Where(p => p.UsuarioId == App.UsuarioActual.Id)
                .ToList();

            pickerPerrosAnalisis.ItemsSource = perrosUsuario.Select(p => p.Nombre).ToList();
        }

        private void OnPerroSeleccionado(object sender, EventArgs e)
        {
            OcultarTodosLosFrames();
        }

        private async void OnAnalizarClicked(object sender, EventArgs e)
        {
            if (pickerPerrosAnalisis.SelectedIndex == -1)
            {
                await DisplayAlert("Error", "Debe seleccionar un perro", "OK");
                return;
            }

            var perroSeleccionado = perrosUsuario[pickerPerrosAnalisis.SelectedIndex];
            RealizarAnalisis(perroSeleccionado);
        }

        private void RealizarAnalisis(Perro perro)
        {
            var emociones = App.Database.Table<Emocion>()
                .Where(e => e.PerroId == perro.Id)
                .ToList();

            if (emociones.Count == 0)
            {
                MostrarSinDatos();
                return;
            }

            OcultarTodosLosFrames();

            // Resumen general
            frameResumen.IsVisible = true;
            lblTotalRegistros.Text = $"Total de registros: {emociones.Count}";
            lblPromedioIntensidad.Text = $"Intensidad promedio: {emociones.Average(e => e.Intensidad):F1}/10";
            var fechaMasAntigua = emociones.Min(e => e.Fecha);
            var fechaMasReciente = emociones.Max(e => e.Fecha);
            lblPeriodoAnalisis.Text = $"Período: {fechaMasAntigua:dd/MM/yyyy} - {fechaMasReciente:dd/MM/yyyy}";

            // Estado predominante
            var estadoPredominante = emociones
                .GroupBy(e => e.EstadoEmocional)
                .OrderByDescending(g => g.Count())
                .First();

            framePredominante.IsVisible = true;
            lblEstadoPredominante.Text = estadoPredominante.Key;
            double porcentaje = (estadoPredominante.Count() * 100.0) / emociones.Count;
            lblPorcentajePredominante.Text = $"{porcentaje:F1}% de los registros ({estadoPredominante.Count()} de {emociones.Count})";

            // Distribución de emociones
            var distribucion = emociones
                .GroupBy(e => e.EstadoEmocional)
                .Select(g => new
                {
                    Estado = g.Key,
                    Cantidad = g.Count(),
                    Porcentaje = (g.Count() * 100.0) / emociones.Count
                })
                .OrderByDescending(x => x.Cantidad)
                .ToList();

            frameDistribucion.IsVisible = true;
            collectionDistribucion.ItemsSource = distribucion;

            // Tendencias recientes (últimos 7 días)
            var emocionesRecientes = emociones
                .Where(e => e.Fecha >= DateTime.Now.AddDays(-7))
                .OrderByDescending(e => e.Fecha)
                .ToList();

            if (emocionesRecientes.Count > 0)
            {
                frameTendencias.IsVisible = true;
                double intensidadReciente = emocionesRecientes.Average(e => e.Intensidad);
                lblTendenciaIntensidad.Text = $"Intensidad promedio (últimos 7 días): {intensidadReciente:F1}/10";

                var ultimasEmociones = string.Join(", ", emocionesRecientes.Take(5).Select(e => e.EstadoEmocional));
                lblUltimasEmociones.Text = $"Últimas emociones registradas: {ultimasEmociones}";
            }

            // Generar recomendación
            GenerarRecomendacion(emociones, estadoPredominante.Key);
        }

        private void GenerarRecomendacion(List<Emocion> emociones, string estadoPredominante)
        {
            frameRecomendacion.IsVisible = true;
            string recomendacion = "";

            double intensidadPromedio = emociones.Average(e => e.Intensidad);

            if (estadoPredominante.Contains("Feliz") || estadoPredominante.Contains("Juguetón"))
            {
                recomendacion = "¡Excelente! Tu perro muestra un estado emocional positivo. Continúa con las actividades actuales y mantén la rutina de ejercicio y juego.";
            }
            else if (estadoPredominante.Contains("Triste") || estadoPredominante.Contains("Ansioso"))
            {
                recomendacion = "Tu perro muestra signos de ansiedad o tristeza. Considera aumentar el tiempo de juego, paseos más largos y consulta con un veterinario si persiste.";
            }
            else if (estadoPredominante.Contains("Estresado"))
            {
                recomendacion = "Se detectan niveles de estrés. Revisa posibles cambios en el entorno, asegura un espacio tranquilo y considera técnicas de relajación canina.";
            }
            else if (estadoPredominante.Contains("Calmado"))
            {
                recomendacion = "Tu perro está en un estado equilibrado. Mantén la rutina actual y asegúrate de proporcionar estimulación mental adecuada.";
            }
            else
            {
                recomendacion = "Continúa monitoreando el comportamiento de tu perro. Una rutina consistente de ejercicio, alimentación y cariño es clave para su bienestar emocional.";
            }

            if (intensidadPromedio > 7)
            {
                recomendacion += " Las emociones son muy intensas. Considera consultar con un especialista en comportamiento canino.";
            }

            lblRecomendacionAnalisis.Text = recomendacion;
        }

        private void OcultarTodosLosFrames()
        {
            frameResumen.IsVisible = false;
            framePredominante.IsVisible = false;
            frameDistribucion.IsVisible = false;
            frameTendencias.IsVisible = false;
            frameRecomendacion.IsVisible = false;
            frameSinDatos.IsVisible = false;
        }

        private void MostrarSinDatos()
        {
            OcultarTodosLosFrames();
            frameSinDatos.IsVisible = true;
        }
    }
}