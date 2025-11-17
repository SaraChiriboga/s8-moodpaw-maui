using SQLite;

namespace EmocionesCaninasMoodPaw.Models
{
    [Table("Perros")]
    public class Perro
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Nombre { get; set; }

        [MaxLength(50)]
        public string Raza { get; set; }

        public int Edad { get; set; }

        [MaxLength(200)]
        public string Descripcion { get; set; }

        public int UsuarioId { get; set; }
    }
}