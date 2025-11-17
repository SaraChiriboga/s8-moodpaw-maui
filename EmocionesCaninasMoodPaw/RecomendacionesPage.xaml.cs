using EmocionesCaninasMoodPaw.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EmocionesCaninasMoodPaw
{
    public partial class RecomendacionesPage : ContentPage
    {
        private List<Perro> perrosUsuario;

        public RecomendacionesPage()
        {
            InitializeComponent();
            CargarPerros();
            CargarRecomendaciones();
        }

        private void CargarPerros()
        {
            perrosUsuario = App.Database.Table<Perro>()
                .Where(p => p.UsuarioId == App.UsuarioActual.Id)
                .ToList();

            pickerPerros.ItemsSource = perrosUsuario.Select(p => p.Nombre).ToList();
        }

        private void CargarRecomendaciones()
        {
            var idsPerros = perrosUsuario.Select(p => p.Id).ToList();

            var recomendaciones = App.Database.Table<Recomendacion>()
                .Where(r => idsPerros.Contains(r.PerroId))
                .ToList()
                .OrderByDescending(r => r.FechaCreacion)
                .ToList();

            var recomendacionesConNombre = recomendaciones.Select(r => new
            {
                r.Id,
                r.PerroId,
                PerroNombre = perrosUsuario.FirstOrDefault(p => p.Id == r.PerroId)?.Nombre ?? "Desconocido",
                r.TipoRecomendacion,
                r.Titulo,
                r.Descripcion,
                r.FechaCreacion,
                r.Aplicada,
                AplicadaTexto = r.Aplicada ? "✓" : "○",
                AplicadaColor = r.Aplicada ? "#2ECC71" : "#95A5A6"
            }).ToList();

            collectionRecomendaciones.ItemsSource = recomendacionesConNombre;
        }

        private async void OnGenerarRecomendacionesClicked(object sender, EventArgs e)
        {
            if (perrosUsuario.Count == 0)
            {
                await DisplayAlert("Error", "Primero debe registrar al menos un perro", "OK");
                return;
            }

            int recomendacionesCreadas = 0;

            foreach (var perro in perrosUsuario)
            {
                var emociones = App.Database.Table<Emocion>()
                    .Where(em => em.PerroId == perro.Id)
                    .ToList();

                if (emociones.Count == 0)
                    continue;

                // Analizar emociones predominantes
                var estadoPredominante = emociones
                    .GroupBy(e => e.EstadoEmocional)
                    .OrderByDescending(g => g.Count())
                    .First()
                    .Key;

                double intensidadPromedio = emociones.Average(e => e.Intensidad);

                // Generar recomendaciones basadas en el estado
                List<(string tipo, string titulo, string descripcion)> nuevasRecomendaciones = new();

                if (estadoPredominante.Contains("Ansioso") || estadoPredominante.Contains("Estresado"))
                {
                    nuevasRecomendaciones.Add(("Actividad", "Aumentar ejercicio físico",
                        "Los paseos de 30-45 minutos dos veces al día pueden reducir la ansiedad. Considera parques donde pueda socializar."));
                    nuevasRecomendaciones.Add(("Entrenamiento", "Ejercicios de relajación",
                        "Practica comandos de 'quieto' y 'relax' con recompensas. Crea un espacio tranquilo en casa."));
                    nuevasRecomendaciones.Add(("Cuidado", "Juguetes interactivos",
                        "Utiliza juguetes dispensadores de comida para mantenerlo mentalmente estimulado y distraído."));
                }
                else if (estadoPredominante.Contains("Triste"))
                {
                    nuevasRecomendaciones.Add(("Actividad", "Tiempo de juego interactivo",
                        "Dedica al menos 20 minutos diarios a juegos como buscar la pelota o juguetes interactivos."));
                    nuevasRecomendaciones.Add(("Cuidado", "Mayor interacción social",
                        "Organiza encuentros con otros perros o visitas de amigos. La socialización mejora el ánimo."));
                    nuevasRecomendaciones.Add(("Salud", "Revisión veterinaria",
                        "La tristeza persistente puede indicar problemas de salud. Consulta con tu veterinario."));
                }
                else if (estadoPredominante.Contains("Feliz") || estadoPredominante.Contains("Juguetón"))
                {
                    nuevasRecomendaciones.Add(("Actividad", "Mantener rutina activa",
                        "Tu perro está feliz. Continúa con la rutina actual de ejercicio y juego."));
                    nuevasRecomendaciones.Add(("Entrenamiento", "Nuevos trucos y desafíos",
                        "Aprovecha su estado positivo para enseñar nuevos comandos o trucos más complejos."));
                }
                else if (estadoPredominante.Contains("Calmado"))
                {
                    nuevasRecomendaciones.Add(("Actividad", "Estimulación mental",
                        "Introduce juegos de olfateo o rompecabezas para perros para mantenerlo mentalmente activo."));
                    nuevasRecomendaciones.Add(("Alimentación", "Dieta balanceada",
                        "Mantén la dieta actual que parece funcionar bien. Considera premios saludables para entrenamiento."));
                }

                // Alta intensidad emocional
                if (intensidadPromedio > 7)
                {
                    nuevasRecomendaciones.Add(("Salud", "Consulta con especialista",
                        $"Las emociones de {perro.Nombre} son muy intensas (promedio {intensidadPromedio:F1}/10). Considera consultar con un etólogo canino."));
                }

                // Guardar recomendaciones
                foreach (var rec in nuevasRecomendaciones)
                {
                    var recomendacion = new Recomendacion
                    {
                        PerroId = perro.Id,
                        TipoRecomendacion = rec.tipo,
                        Titulo = rec.titulo,
                        Descripcion = rec.descripcion,
                        FechaCreacion = DateTime.Now,
                        Aplicada = false
                    };

                    App.Database.Insert(recomendacion);
                    recomendacionesCreadas++;
                }
            }

            CargarRecomendaciones();
            await DisplayAlert("Éxito", $"Se generaron {recomendacionesCreadas} recomendaciones personalizadas", "OK");
        }

        private async void OnAgregarManualClicked(object sender, EventArgs e)
        {
            if (pickerPerros.SelectedIndex == -1)
            {
                await DisplayAlert("Error", "Debe seleccionar un perro", "OK");
                return;
            }

            if (pickerTipo.SelectedIndex == -1)
            {
                await DisplayAlert("Error", "Debe seleccionar un tipo de recomendación", "OK");
                return;
            }

            string titulo = txtTitulo.Text?.Trim();
            string descripcion = txtDescripcion.Text?.Trim();

            if (string.IsNullOrEmpty(titulo))
            {
                await DisplayAlert("Error", "El título es requerido", "OK");
                return;
            }

            var perroSeleccionado = perrosUsuario[pickerPerros.SelectedIndex];

            var nuevaRecomendacion = new Recomendacion
            {
                PerroId = perroSeleccionado.Id,
                TipoRecomendacion = pickerTipo.SelectedItem.ToString(),
                Titulo = titulo,
                Descripcion = descripcion ?? "",
                FechaCreacion = DateTime.Now,
                Aplicada = false
            };

            App.Database.Insert(nuevaRecomendacion);

            // Limpiar formulario
            pickerPerros.SelectedIndex = -1;
            pickerTipo.SelectedIndex = -1;
            txtTitulo.Text = string.Empty;
            txtDescripcion.Text = string.Empty;

            CargarRecomendaciones();
            await DisplayAlert("Éxito", "Recomendación agregada correctamente", "OK");
        }

        private void OnMarcarAplicadaClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            int recomendacionId = (int)button.CommandParameter;

            var recomendacion = App.Database.Get<Recomendacion>(recomendacionId);
            recomendacion.Aplicada = !recomendacion.Aplicada;
            App.Database.Update(recomendacion);

            CargarRecomendaciones();
        }

        private async void OnEliminarClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            int recomendacionId = (int)button.CommandParameter;

            bool confirmacion = await DisplayAlert(
                "Confirmar",
                "¿Está seguro de eliminar esta recomendación?",
                "Sí",
                "No"
            );

            if (confirmacion)
            {
                App.Database.Delete<Recomendacion>(recomendacionId);
                CargarRecomendaciones();
                await DisplayAlert("Éxito", "Recomendación eliminada correctamente", "OK");
            }
        }
    }
}