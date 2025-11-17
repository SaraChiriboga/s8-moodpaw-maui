using SQLite;
using System;

namespace EmocionesCaninasMoodPaw.Models
{
    [Table("Recomendaciones")]
    public class Recomendacion
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int PerroId { get; set; }

        [MaxLength(50)]
        public string TipoRecomendacion { get; set; }

        [MaxLength(200)]
        public string Titulo { get; set; }

        [MaxLength(1000)]
        public string Descripcion { get; set; }

        public DateTime FechaCreacion { get; set; }

        public bool Aplicada { get; set; }
    }
}
