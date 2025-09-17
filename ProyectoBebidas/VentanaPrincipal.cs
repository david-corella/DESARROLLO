using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoBebidas
{
    public partial class VentanaPrincipal : Form
    {
        // Lista estática para simular datos (como si fuera una base de datos)
        public static List<Bebida> listaBebidas = new List<Bebida>();
        private int nextID = 1;
        public VentanaPrincipal()
        {
            InitializeComponent();
            CargarDatosIniciales();
        }

        private void CargarDatosIniciales()
        {
            listaBebidas.Add(new Bebida(nextID++, "Coca-Cola", "Azucarada", 0, 2.50m));
            listaBebidas.Add(new Bebida(nextID++, "Cerveza Corona", "Alcohólica", 4.5, 3.00m));
            listaBebidas.Add(new Bebida(nextID++, "Monster Energy", "Energética", 0, 4.00m));
        }

        // Método para llenar el DataGridView
        private void LlenarDataGridView()
        {
            dataGridViewBebidas.DataSource = null; // Limpiar el origen de datos
            dataGridViewBebidas.DataSource = listaBebidas;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnObtener_Click(object sender, EventArgs e)
        {
            LlenarDataGridView();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            AgregarEditar frm = new AgregarEditar(this, nextID);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // El formulario secundario ya agregó la bebida a la lista
                nextID++;
                LlenarDataGridView();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dataGridViewBebidas.SelectedRows.Count > 0)
            {
                // Obtener el ID de la fila seleccionada
                int idSeleccionado = Convert.ToInt32(dataGridViewBebidas.SelectedRows[0].Cells["ID"].Value);
                Bebida bebidaAEditar = listaBebidas.FirstOrDefault(b => b.ID == idSeleccionado);

                if (bebidaAEditar != null)
                {
                    AgregarEditar frm = new AgregarEditar(this, bebidaAEditar);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        LlenarDataGridView();
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila para editar.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridViewBebidas.SelectedRows.Count > 0)
            {
                int idSeleccionado = Convert.ToInt32(dataGridViewBebidas.SelectedRows[0].Cells["ID"].Value);
                Bebida bebidaAEliminar = listaBebidas.FirstOrDefault(b => b.ID == idSeleccionado);

                if (bebidaAEliminar != null)
                {
                    listaBebidas.Remove(bebidaAEliminar);
                    LlenarDataGridView();
                }
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar.");
            }
        }
    }
}
