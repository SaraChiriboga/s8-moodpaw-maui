using SQLite;

namespace EmocionesCaninasMoodPaw.Models
{
    [Table("Usuarios")]
    public class Usuario
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(50), Unique]
        public string NombreUsuario { get; set; }

        [MaxLength(100)]
        public string Contraseña { get; set; }

        [MaxLength(100)]
        public string NombreCompleto { get; set; }
    }
}