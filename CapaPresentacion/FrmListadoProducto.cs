using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FrmListadoProducto : Form
    {
        public FrmListadoProducto()
        {
            InitializeComponent();
        }

        private bool IsNuevo = false;
        private bool IsEditar = false;

        private void Mostrar()
        {
            this.dlistado.DataSource = CNProducto.Listar();
            this.OcultarColumnas();
            lblTotal.Text = "Total de registros: " + Convert.ToString(dlistado.Rows.Count);
        }

        private void OcultarColumnas()
        {
            if (dlistado.Columns.Count > 0)
            {
                dlistado.Columns[0].Visible = false; // checkbox eliminar
            }
        }

        private void BuscarNombre()
        {
            this.dlistado.DataSource = CNProducto.BuscarNombre(this.txtbuscar.Text);
            this.OcultarColumnas();
            lblTotal.Text = "Total de registros: " + Convert.ToString(dlistado.Rows.Count);
        }


        private void rbtnnombre_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dlistado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FrmListadoProducto_Load(object sender, EventArgs e)
        {
          
            this.Top = 0;
            this.Left = 0;

            dlistado.AllowUserToAddRows = false;

            this.Mostrar();
        }
        

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (rbtnnombre.Checked)
            {
                BuscarNombre();
            }
            else if (rbtncodigo.Checked)
            {
                BuscarCodigo();
            }
            else
            {
                MessageBox.Show("Seleccione un criterio de busqueda.",
                    "Sistema de Ventas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }


        }

        private void btnnuevo_Click(object sender, EventArgs e)
        {  
            FrmRegistrarProducto frm = new FrmRegistrarProducto();
            frm.ShowDialog();
            this.Mostrar();
        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            if (dlistado.SelectedRows.Count > 0)
            {
                FrmRegistrarProducto frm = new FrmRegistrarProducto();

                frm.txtidproducto.Text = Convert.ToString(dlistado.CurrentRow.Cells["id_producto"].Value);
                frm.txtlote.Text = Convert.ToString(dlistado.CurrentRow.Cells["lote"].Value);
                frm.txtnombre.Text = Convert.ToString(dlistado.CurrentRow.Cells["nombre"].Value);
                frm.txtprincipio.Text = Convert.ToString(dlistado.CurrentRow.Cells["principio_activo"].Value);
                frm.txtPresentacion.Text = Convert.ToString(dlistado.CurrentRow.Cells["presentacion"].Value);
                frm.txtdescripcion.Text = Convert.ToString(dlistado.CurrentRow.Cells["descripcion"].Value);
                frm.txtstock.Text = Convert.ToString(dlistado.CurrentRow.Cells["stock"].Value);
                frm.txtid_proveedor.Text = Convert.ToString(dlistado.CurrentRow.Cells["id_proveedor"].Value);
                frm.cboidcategoria.SelectedValue = dlistado.CurrentRow.Cells["id_categoria"].Value;

                frm.Edit = true;
                frm.ShowDialog();

                this.Mostrar();
            }
            else
            {
                MessageBox.Show("Seleccione un registro para editar");
            }
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dlistado.SelectedRows.Count > 0)
                {
                    DialogResult opcion;
                    opcion = MessageBox.Show("Realmente desea eliminar el registro?",
                        "Sistema de Ventas",
                        MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Question);

                    if (opcion == DialogResult.OK)
                    {
                        int idproducto = Convert.ToInt32(dlistado.SelectedRows[0].Cells["id_producto"].Value);

                        CNProducto.Eliminar(idproducto);

                        MessageBox.Show("Registro eliminado",
                            "Sistema de Ventas",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        Mostrar();
                    }
                }
                else
                {
                    MessageBox.Show("Seleccione un registro para eliminar");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void rbtncodigo_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnbuscar_Click(object sender, EventArgs e)
        {
            if (rbtnnombre.Checked)
            {
                BuscarNombre();
            }
            else if (rbtncodigo.Checked)
            {
                BuscarCodigo();
            }
            else
            {
                MessageBox.Show("Seleccione un criterio de busqueda.",
                    "Sistema de Ventas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public void BuscarCodigo()
        {
            this.dlistado.DataSource = CNProducto.BuscarCodigo(txtbuscar.Text);
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {
            lblTotal.Text = "Total de registros: " + (dlistado.Rows.Count - 1);
        }
    }
    
}
