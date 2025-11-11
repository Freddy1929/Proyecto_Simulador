using SimuladorConsumo.Datos;
using System;
using System.Linq;
using System.Windows.Forms;

namespace SimuladorConsumo
{
    public partial class LoginForm : Form
    {
        // Instancia del DbContext para toda la vida del formulario
        private readonly AppDbContext _db;

        public LoginForm()
        {
            InitializeComponent();
            _db = new AppDbContext(); // Inicializar el contexto
        }

        /// <summary>
        /// Intenta iniciar sesión con el usuario y contraseña.
        /// </summary>
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string nombreUsuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Por favor, ingrese usuario y contraseña.", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Busca al usuario en la base de datos
                var usuario = _db.Usuarios.FirstOrDefault(u => u.NombreUsuario == nombreUsuario);

                // IMPORTANTE: En un proyecto real, las contraseñas NUNCA se guardan en texto plano.
                // Se debe guardar un "hash" y comparar el hash. Por simplicidad del proyecto, hacemos una comparación directa.
                if (usuario != null && usuario.Password == password)
                {
                    // Éxito: Abrir el formulario principal
                    MessageBox.Show($"¡Bienvenido, {usuario.NombreUsuario}!", "Inicio de Sesión Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Creamos una instancia del MainForm y le "pasamos" el usuario que inició sesión
                    MainForm mainForm = new MainForm(usuario);
                    mainForm.Show();

                    this.Hide(); // Ocultamos el formulario de login
                }
                else
                {
                    // Falla: Usuario o contraseña incorrectos
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Inicio de Sesión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al conectar con la base de datos: {ex.Message}", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        /// <summary>
        /// Registra un nuevo usuario en la base de datos.
        /// </summary>
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string nombreUsuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Para registrarse, ingrese un nuevo usuario y contraseña.", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 1. Verificar si el usuario ya existe
                var usuarioExistente = _db.Usuarios.FirstOrDefault(u => u.NombreUsuario == nombreUsuario);

                if (usuarioExistente != null)
                {
                    MessageBox.Show("Ese nombre de usuario ya está en uso. Por favor, elija otro.", "Usuario Existente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 2. Si no existe, crearlo
                var nuevoUsuario = new Usuario
                {
                    NombreUsuario = nombreUsuario,
                    Password = password, // De nuevo, esto debería ser un hash
                    Rol = "Usuario" // Rol por defecto
                };

                _db.Usuarios.Add(nuevoUsuario);
                _db.SaveChanges(); // Guardar el nuevo usuario en la DB

                MessageBox.Show("¡Usuario registrado exitosamente! Ahora puede iniciar sesión.", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpiar campos después de registrar
                txtUsuario.Clear();
                txtPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar usuario: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        /// <summary>
        /// Asegura que la conexión a la DB se libere al cerrar el formulario.
        /// </summary>
        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _db?.Dispose();
        }
    }
}