using SimuladorConsumo.Datos;
using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore; // Necesario para .ToList() y .Where()

namespace SimuladorConsumo
{
    public partial class MainForm : Form
    {
        // --- Campos Privados ---

        // El usuario que inició sesión
        private readonly Usuario _usuarioLogueado;

        // El contexto de la base de datos
        private readonly AppDbContext _db;

        // Almacena el ítem seleccionado en la tabla para editarlo o eliminarlo
        private Electrodomestico _electrodomesticoSeleccionado;

        // Tarifa para calcular el costo. ¡Puedes cambiarla!
        private const double TARIFA_COSTO_POR_KWH = 0.10; // Ejemplo: 10 centavos por Kwh


        // --- Constructor y Eventos del Formulario ---

        /// <summary>
        /// Constructor modificado para "recibir" al usuario que inició sesión
        /// </summary>
        public MainForm(Usuario usuario)
        {
            InitializeComponent();

            _usuarioLogueado = usuario;
            _db = new AppDbContext(); // Creamos la instancia del DbContext
        }

        /// <summary>
        /// Se dispara cuando el formulario se carga por primera vez.
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Simulador de Consumo - Bienvenido, {_usuarioLogueado.NombreUsuario}";
            ConfigurarDataGridView();
            CargarElectrodomesticos();
        }

        /// <summary>
        /// Se dispara al cerrar el formulario. Es VITAL para liberar la conexión a la DB.
        /// </summary>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _db?.Dispose(); // Libera el DbContext

            // Cierra la aplicación completamente cuando se cierra el formulario principal
            Application.Exit();
        }

        // --- Métodos de Carga y Cálculo ---

        /// <summary>
        /// Configura las columnas del DataGridView
        /// </summary>
        private void ConfigurarDataGridView()
        {
            dgvElectrodomesticos.AutoGenerateColumns = false;
            dgvElectrodomesticos.Columns.Clear();

            // Añadir columnas manualmente
            dgvElectrodomesticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Nombre",
                HeaderText = "Electrodoméstico"
            });
            dgvElectrodomesticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PotenciaWatts",
                HeaderText = "Potencia (W)"
            });
            dgvElectrodomesticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "HorasUsoDiario",
                HeaderText = "Horas/Día"
            });
            dgvElectrodomesticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DiasUsoMensual",
                HeaderText = "Días/Mes"
            });
            dgvElectrodomesticos.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ConsumoMensualKwh", // La propiedad calculada
                HeaderText = "Consumo (Kwh)",
                DefaultCellStyle = { Format = "N2" } // Formato numérico con 2 decimales
            });

            // Propiedades que preguntaste antes
            dgvElectrodomesticos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvElectrodomesticos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvElectrodomesticos.ReadOnly = true; // Para que no se edite directo en la tabla
        }


        /// <summary>
        /// Carga todos los electrodomésticos del usuario logueado desde la DB
        /// </summary>
        private void CargarElectrodomesticos()
        {
            // Obtener la lista de electrodomésticos SÓLO de este usuario
            var lista = _db.Electrodomesticos
                           .Where(e => e.UsuarioId == _usuarioLogueado.Id)
                           .ToList();

            // Asignar la lista al DataGridView
            dgvElectrodomesticos.DataSource = lista;

            // Recalcular los totales
            CalcularTotales();
            LimpiarFormulario();
        }

        /// <summary>
        /// Calcula y muestra los totales de consumo y costo
        /// </summary>
        private void CalcularTotales()
        {
            var lista = (System.Collections.Generic.List<Electrodomestico>)dgvElectrodomesticos.DataSource;

            if (lista == null) return;

            // Sumar el consumo de todos los ítems usando LINQ
            double consumoTotal = lista.Sum(e => e.ConsumoMensualKwh);
            double costoTotal = consumoTotal * TARIFA_COSTO_POR_KWH;

            // Actualizar las etiquetas
            lblTotalKwh.Text = $"Consumo Total: {consumoTotal:N2} Kwh";
            lblTotalCosto.Text = $"Costo Estimado: ${costoTotal:N2}";
        }

        /// <summary>
        /// Limpia los campos del formulario y resetea la selección
        /// </summary>
        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtPotencia.Clear();
            txtHorasUso.Clear();
            txtDiasUso.Clear();

            _electrodomesticoSeleccionado = null; // Importantísimo
            dgvElectrodomesticos.ClearSelection();
            errorProvider1.Clear(); // Limpia todos los íconos de error
        }


        // --- Eventos de Botones (CRUD) ---

        /// <summary>
        /// Prepara el formulario para un nuevo registro
        /// </summary>
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            txtNombre.Focus();
        }

        /// <summary>
        /// Guarda un registro (Nuevo o Actualizado)
        /// </summary>
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Dispara todas las validaciones. Si alguna falla, no continúa.
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Por favor, corrija los errores marcados.", "Datos Inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_electrodomesticoSeleccionado == null) // ---- CREAR (NUEVO) ----
                {
                    var nuevo = new Electrodomestico
                    {
                        Nombre = txtNombre.Text,
                        PotenciaWatts = double.Parse(txtPotencia.Text),
                        HorasUsoDiario = double.Parse(txtHorasUso.Text),
                        DiasUsoMensual = int.Parse(txtDiasUso.Text),
                        UsuarioId = _usuarioLogueado.Id // Asignar al usuario actual
                    };
                    _db.Electrodomesticos.Add(nuevo);
                }
                else // ---- ACTUALIZAR (EDITAR) ----
                {
                    // Actualizar el objeto que ya tenemos en memoria
                    _electrodomesticoSeleccionado.Nombre = txtNombre.Text;
                    _electrodomesticoSeleccionado.PotenciaWatts = double.Parse(txtPotencia.Text);
                    _electrodomesticoSeleccionado.HorasUsoDiario = double.Parse(txtHorasUso.Text);
                    _electrodomesticoSeleccionado.DiasUsoMensual = int.Parse(txtDiasUso.Text);

                    _db.Electrodomesticos.Update(_electrodomesticoSeleccionado);
                }

                _db.SaveChanges(); // Guardar cambios en la Base de Datos
                CargarElectrodomesticos(); // Recargar la tabla
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Elimina el registro seleccionado
        /// </summary>
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_electrodomesticoSeleccionado == null)
            {
                MessageBox.Show("Debe seleccionar un electrodoméstico de la lista para eliminar.", "No hay selección", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Está seguro de que desea eliminar '{_electrodomesticoSeleccionado.Nombre}'?",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                try
                {
                    _db.Electrodomesticos.Remove(_electrodomesticoSeleccionado);
                    _db.SaveChanges();
                    CargarElectrodomesticos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Se dispara cuando el usuario cambia la selección en la tabla
        /// </summary>
        private void dgvElectrodomesticos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvElectrodomesticos.SelectedRows.Count > 0)
            {
                var fila = dgvElectrodomesticos.SelectedRows[0];
                _electrodomesticoSeleccionado = (Electrodomestico)fila.DataBoundItem;

                // Llenar el formulario con los datos
                txtNombre.Text = _electrodomesticoSeleccionado.Nombre;
                txtPotencia.Text = _electrodomesticoSeleccionado.PotenciaWatts.ToString();
                txtHorasUso.Text = _electrodomesticoSeleccionado.HorasUsoDiario.ToString();
                txtDiasUso.Text = _electrodomesticoSeleccionado.DiasUsoMensual.ToString();
            }
        }


        // --- Eventos de Botones de Historial ---

        private void btnGuardarHistorial_Click(object sender, EventArgs e)
        {
            var lista = (System.Collections.Generic.List<Electrodomestico>)dgvElectrodomesticos.DataSource;
            if (lista == null || !lista.Any())
            {
                MessageBox.Show("No hay datos que guardar en el historial.", "Vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener los totales actuales
            double consumoTotal = lista.Sum(e => e.ConsumoMensualKwh);
            double costoTotal = consumoTotal * TARIFA_COSTO_POR_KWH;

            // Crear el nuevo registro de historial
            var registro = new HistorialConsumo
            {
                FechaCalculo = DateTime.Now,
                ConsumoTotalCalculadoKwh = consumoTotal,
                CostoTotalEstimado = costoTotal,
                UsuarioId = _usuarioLogueado.Id
            };

            try
            {
                _db.HistorialConsumos.Add(registro);
                _db.SaveChanges();
                MessageBox.Show("Cálculo actual guardado en su historial.", "Historial Guardado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar historial: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerHistorial_Click(object sender, EventArgs e)
        {
            // Este es el siguiente paso
            HistorialForm frmHistorial = new HistorialForm(_usuarioLogueado);
            frmHistorial.ShowDialog();
        }


        // --- LÓGICA DE VALIDACIÓN (ErrorProvider) ---

        // Nota: Asegúrate de que los TextBoxes estén enlazados a estos eventos.
        // En el Diseñador:
        // 1. Selecciona el TextBox (ej: txtNombre)
        // 2. Ve a Propiedades > Eventos (el rayo ⚡)
        // 3. Busca el evento "Validating" y hazle doble clic.
        // 4. Repite para los otros 3 TextBoxes.

        private void txtNombre_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                e.Cancel = true; // Cancela el evento, no se puede salir del control
                errorProvider1.SetError(txtNombre, "El nombre es obligatorio."); // Muestra el ícono de error
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtNombre, null); // Limpia el error
            }
        }

        private void txtPotencia_Validating(object sender, CancelEventArgs e)
        {
            if (!double.TryParse(txtPotencia.Text, out double potencia) || potencia <= 0 || potencia > 10000)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPotencia, "Debe ser un número positivo (ej: 100). Límite 10,000W.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtPotencia, null);
            }
        }

        private void txtHorasUso_Validating(object sender, CancelEventArgs e)
        {
            if (!double.TryParse(txtHorasUso.Text, out double horas) || horas <= 0 || horas > 24)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtHorasUso, "Debe ser un número entre 0.1 y 24.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtHorasUso, null);
            }
        }

        private void txtDiasUso_Validating(object sender, CancelEventArgs e)
        {
            if (!int.TryParse(txtDiasUso.Text, out int dias) || dias <= 0 || dias > 31)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDiasUso, "Debe ser un número entero entre 1 y 31.");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtDiasUso, null);
            }
        }
    }
}