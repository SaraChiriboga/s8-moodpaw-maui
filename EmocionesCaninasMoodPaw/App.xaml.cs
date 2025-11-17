using SQLite;
using EmocionesCaninasMoodPaw.Models;
using System.IO;

namespace EmocionesCaninasMoodPaw
{
    public partial class App : Application
    {
        public static SQLiteConnection Database;
        public static Usuario UsuarioActual;

        public App()
        {
            InitializeComponent();

            // Inicializar base de datos
            InicializarBaseDatos();

            // Navegar a LoginPage
            MainPage = new NavigationPage(new LoginPage());
        }

        private void InicializarBaseDatos()
        {
            string dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "emociones_caninas.db3"
            );

            Database = new SQLiteConnection(dbPath);

            // Crear tablas
            Database.CreateTable<Usuario>();
            Database.CreateTable<Perro>();
            Database.CreateTable<Emocion>();
            Database.CreateTable<Recomendacion>();

            // Crear usuario de prueba si no existe
            var usuarioExistente = Database.Table<Usuario>()
                .FirstOrDefault(u => u.NombreUsuario == "admin");

            if (usuarioExistente == null)
            {
                var usuarioPrueba = new Usuario
                {
                    NombreUsuario = "admin",
                    Contraseña = "1234",
                    NombreCompleto = "Administrador"
                };
                Database.Insert(usuarioPrueba);
            }
        }
    }
}