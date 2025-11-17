using SQLite;
using System;

namespace EmocionesCaninasMoodPaw.Models
{
    [Table("Emociones")]
    public class Emocion
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int PerroId { get; set; }

        [MaxLength(50)]
        public string EstadoEmocional { get; set; }

        [MaxLength(500)]
        public string Observaciones { get; set; }

        public DateTime Fecha { get; set; }

        public int Intensidad { get; set; }
    }
}