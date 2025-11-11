using SimuladorConsumo.Datos;
using System;
using System.Linq;
using System.Windows.Forms;

namespace SimuladorConsumo
{
    public partial class HistorialForm : Form
    {
        private readonly Usuario _usuarioLogueado;
        private readonly AppDbContext _db;

        public HistorialForm(Usuario usuario)
        {
            InitializeComponent();
            _usuarioLogueado = usuario;
            _db = new AppDbContext();
        }

        private void HistorialForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Historial de Cálculos de {_usuarioLogueado.NombreUsuario}";
            ConfigurarDataGridView();
            CargarHistorial();
        }

        private void ConfigurarDataGridView()
        {
            dgvHistorial.AutoGenerateColumns = false;
            dgvHistorial.Columns.Clear();

            // Configurar columnas manualmente
            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FechaCalculo",
                HeaderText = "Fecha del Cálculo",
                DefaultCellStyle = { Format = "g" } // Formato de fecha y hora corta
            });
            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ConsumoTotalCalculadoKwh",
                HeaderText = "Consumo Total (Kwh)",
                DefaultCellStyle = { Format = "N2" }
            });
            dgvHistorial.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CostoTotalEstimado",
                HeaderText = "Costo Estimado ($)",
                DefaultCellStyle = { Format = "C2" } // Formato de Moneda
            });

            // Ajustar columnas
            dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CargarHistorial()
        {
            try
            {
                // Cargar el historial SÓLO de este usuario y ordenarlo
                var historial = _db.HistorialConsumos
                                   .Where(h => h.UsuarioId == _usuarioLogueado.Id)
                                   .OrderByDescending(h => h.FechaCalculo) // Mostrar el más reciente primero
                                   .ToList();

                dgvHistorial.DataSource = historial;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el historial: {ex.Message}", "Error de Base de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close(); // Simplemente cierra este formulario
        }

        private void HistorialForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _db?.Dispose(); // Liberar el DbContext al cerrar
        }
    }
}