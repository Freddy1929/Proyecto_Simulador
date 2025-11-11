using SimuladorConsumo.Datos;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace SimuladorConsumo
{
    public partial class AdminForm : Form
    {
        private readonly Usuario _adminLogueado;
        private readonly AppDbContext _db;
        private Usuario _usuarioSeleccionado;

        public AdminForm(Usuario admin)
        {
            InitializeComponent();
            _adminLogueado = admin;
            _db = new AppDbContext();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Panel de Administrador - Hola, {_adminLogueado.NombreUsuario}";
            // Llenar el ComboBox de Roles
            cmbRol.Items.Add("Admin");
            cmbRol.Items.Add("Usuario");

            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            // Carga todos los usuarios de la base de datos
            var listaUsuarios = _db.Usuarios.ToList();
            dgvUsuarios.DataSource = listaUsuarios;

            // Configurar columnas (opcional pero recomendado)
            dgvUsuarios.Columns["Id"].HeaderText = "ID";
            dgvUsuarios.Columns["NombreUsuario"].HeaderText = "Nombre de Usuario";
            dgvUsuarios.Columns["Rol"].HeaderText = "Rol";

            // Ocultar columnas sensibles
            dgvUsuarios.Columns["Password"].Visible = false;
            dgvUsuarios.Columns["Electrodomesticos"].Visible = false;
            dgvUsuarios.Columns["HistorialConsumos"].Visible = false;

            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            _usuarioSeleccionado = null;
            txtNombreUsuario.Clear();
            txtPassword.Clear(); // Campo para resetear contraseña
            cmbRol.SelectedItem = null;
            dgvUsuarios.ClearSelection();
            btnEliminar.Enabled = false;
        }

        private void dgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count > 0)
            {
                // Obtener el objeto Usuario de la fila
                _usuarioSeleccionado = (Usuario)dgvUsuarios.SelectedRows[0].DataBoundItem;

                // Llenar los campos
                txtNombreUsuario.Text = _usuarioSeleccionado.NombreUsuario;
                cmbRol.SelectedItem = _usuarioSeleccionado.Rol;
                txtPassword.Clear(); // No mostrar la contraseña
                btnEliminar.Enabled = true;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_usuarioSeleccionado == null)
            {
                MessageBox.Show("Por favor, seleccione un usuario de la lista para editar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Actualizar los datos
                _usuarioSeleccionado.NombreUsuario = txtNombreUsuario.Text;
                _usuarioSeleccionado.Rol = cmbRol.SelectedItem.ToString();

                // Opcional: Resetear contraseña
                // Solo cambia la contraseña si el admin escribió algo en el campo
                if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    _usuarioSeleccionado.Password = txtPassword.Text; // (Debería ser un hash)
                }

                _db.Usuarios.Update(_usuarioSeleccionado);
                _db.SaveChanges();

                CargarUsuarios(); // Recargar la lista
                MessageBox.Show("Usuario actualizado exitosamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_usuarioSeleccionado == null) return;

            // Medida de seguridad: No permitir que un admin se borre a sí mismo
            if (_usuarioSeleccionado.Id == _adminLogueado.Id)
            {
                MessageBox.Show("No puede eliminar su propia cuenta de administrador.", "Acción Denegada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Está seguro de que desea eliminar al usuario '{_usuarioSeleccionado.NombreUsuario}'?\n\nESTA ACCIÓN ES PERMANENTE Y BORRARÁ TODOS SUS DATOS (electrodomésticos e historial).",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    _db.Usuarios.Remove(_usuarioSeleccionado);
                    _db.SaveChanges();
                    CargarUsuarios();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void AdminForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _db?.Dispose();
            // Cierra toda la aplicación al cerrar este formulario
            Application.Exit();
        }
    }
}