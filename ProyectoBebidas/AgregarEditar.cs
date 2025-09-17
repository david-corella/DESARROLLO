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
    public partial class AgregarEditar : Form
    {
        private VentanaPrincipal principalForm;
        private Bebida bebidaActual; // Almacena la bebida si estamos editando
        private bool Edicion = false;
        public AgregarEditar(VentanaPrincipal principalForm, int nextID)
        {
            InitializeComponent();
            principalForm = principalForm;
            txtID.Text = nextID.ToString();
            txtID.ReadOnly = true; // El ID no debe ser editable
        }

        // Constructor para editar una bebida existente
        public AgregarEditar(VentanaPrincipal principalForm, Bebida bebida)
        {
            InitializeComponent();
            principalForm = principalForm;
            bebidaActual = bebida;
            Edicion = true;
            txtID.ReadOnly = true;

            // Llenar los campos con los datos de la bebida
            txtID.Text = bebida.ID.ToString();
            txtNombre.Text = bebida.NombreBebida;
            cbTipo.Text = bebida.TipoBebida;
            nPorcentaje.Text = bebida.PorcentajeAlcohol.ToString();
            txtPrecio.Text = bebida.Precio.ToString();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (Edicion)
            {
                // Actualizar los datos de la bebida existente
                bebidaActual.NombreBebida = txtNombre.Text;
                bebidaActual.TipoBebida = cbTipo.Text;
                bebidaActual.PorcentajeAlcohol = Convert.ToDouble(nPorcentaje.Text);
                bebidaActual.Precio = Convert.ToDecimal(txtPrecio.Text);
            }
            else
            {
                // Crear una nueva bebida y agregarla a la lista principal
                Bebida nuevaBebida = new Bebida(
                    Convert.ToInt32(txtID.Text),
                    txtNombre.Text,
                    cbTipo.Text,
                    Convert.ToDouble(nPorcentaje.Text),
                    Convert.ToDecimal(txtPrecio.Text)
                );
                VentanaPrincipal.listaBebidas.Add(nuevaBebida);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();  
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
