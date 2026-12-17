using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DAM2_DI_PetSunrise_DeLuca_Tatiana
{
    public partial class formVentas : Form
    {
        public static formVentas fVentas;

        // simplificamos todas las acciones a un solo modo, si esta en edicion true y sino false
        private bool enEdicion = false;

        public formVentas()
        {
            InitializeComponent();
        }

        private void formVentas_Load(object sender, EventArgs e)
        {
            // cargo primero las tablas padre y luego las hijas, por las relaciones del DataSet
            this.categoriasTableAdapter.Fill(this.petSunriseDBDataSet.Categorias);
            this.proveedoresTableAdapter.Fill(this.petSunriseDBDataSet.Proveedores);
            this.productosTableAdapter.Fill(this.petSunriseDBDataSet.Productos);
            this.clientesTableAdapter.Fill(this.petSunriseDBDataSet.Clientes);
            this.empleadosTableAdapter.Fill(this.petSunriseDBDataSet.Empleados);
            this.ventasTableAdapter.Fill(this.petSunriseDBDataSet.Ventas);
            this.detalleVentasTableAdapter.Fill(this.petSunriseDBDataSet.DetalleVentas);

            // las ventas nuevas empiezan con la fecha de hoy
            petSunriseDBDataSet.Ventas.fechaVentaColumn.DefaultValue = DateTime.Today;
            cboBuscarPor.SelectedIndex = 0;
            fVentas = this;
            ponerModo(false);
        }

        private void ponerModo(bool edicion)
        {
            enEdicion = edicion;

            // consulta solo se usa la barra de arriba
            // edicion solo lo de dentro
            pnlSuperior.Enabled = !edicion;

            pnlCamposMaestro.Enabled = edicion;
            btnVentaOk.Enabled = edicion;
            btnVentaCancel.Enabled = edicion;
            tsDetalle.Enabled = edicion;
            btnTerminar.Enabled = edicion;
            ponerLinea(false);

            btnVolver.Enabled = !edicion; // solo se puede volver si no se esta añadiendo o editando
        }

        // la linea solo se puede tocar despues de darle a añadir o editar linea
        private void ponerLinea(bool activa)
        {
            pnlLinea.Enabled = activa;
            btnLineaOk.Enabled = activa;
            btnLineaCancel.Enabled = activa;
        }

        private void guardar()
        {
            try
            {
                this.Validate();
                this.ventasBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.petSunriseDBDataSet);
                ventasBindingSource.ResetCurrentItem();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido guardar: " + ex.Message);
            }
        }

        private void tsbGuardar_Click(object sender, EventArgs e)
        {
            guardar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // el combo lleva el nombre de la columna, quitando los espacios coincide con la bd
            ventasBindingSource.Filter = cboBuscarPor.Text.Replace(" ", "") + " LIKE '%" + txtBuscar.Text + "%'";
            if (ventasBindingSource.Count == 0)
            {
                MessageBox.Show("Sin resultados.");
                ventasBindingSource.RemoveFilter();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            cboBuscarPor.SelectedIndex = 0;
            ventasBindingSource.RemoveFilter();
        }

        private void tsbNuevo_Click(object sender, EventArgs e)
        {
            // antes de empezar se guarda lo pendiente, asi cancelar no pierde nada
            guardar();
            if (petSunriseDBDataSet.HasChanges()) return;
            ventasBindingSource.RemoveFilter();
            ventasBindingSource.AddNew();
            ponerModo(true);
        }

        private void tsbEditar_Click(object sender, EventArgs e)
        {
            // si ya se estaba editando (venta aceptada) no se guarda a medias, solo se reabre
            if (!enEdicion)
            {
                guardar();
                if (petSunriseDBDataSet.HasChanges()) return;
            }
            ponerModo(true);
        }

        private void tsbEliminar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Eliminar la venta con todas sus líneas?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ventasBindingSource.RemoveCurrent();
                ponerModo(false);
            }
        }

        // al elegir el cliente se rellenan sus datos y su forma de pago habitual, que se puede cambiar
        private void idClienteComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DataRowView cliente = (DataRowView)idClienteComboBox.SelectedItem;
            dniClienteTextBox.Text = cliente["dni"].ToString();
            direccionVentaTextBox.Text = cliente["direccion"].ToString();
            metodoPagoComboBox.Text = cliente["metodoPagoHabitual"].ToString();
        }

        private void btnVentaOk_Click(object sender, EventArgs e)
        {
            if (idClienteComboBox.SelectedIndex == -1 || metodoPagoComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Escoja un cliente y su método de pago");
                return;
            }
            ventasBindingSource.EndEdit();
            ventasBindingSource.ResetCurrentItem();
            // una vez confirmada la venta se desactivan sus botones
            btnVentaOk.Enabled = false;
            btnVentaCancel.Enabled = false;
            pnlCamposMaestro.Enabled = false; // al aceptar, los datos de la venta ya no se pueden tocar
            pnlSuperior.Enabled = true; // la barra de arriba vuelve a estar activa por si hay que corregir la venta
        }

        // cancelar sirve para descartar los datos de venta y todos sus detalles
        private void btnVentaCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Se perderán todos los datos, ¿Está segur@ de cancelar?", "Cancelar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                ventasBindingSource.CancelEdit();
                petSunriseDBDataSet.RejectChanges();
                ponerModo(false);
            }
        }

        private void tsbDNuevo_Click(object sender, EventArgs e)
        {
            // para colgarle lineas a la venta nueva, primero tiene que estar ya en la tabla, y para eso hace falta el cliente
            if (idClienteComboBox.SelectedIndex == -1 || metodoPagoComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Elija primero el cliente y su método de pago");
                return;
            }
            ventasBindingSource.EndEdit();                          // mete la venta en la tabla
            detalleVentasBindingSource.AddNew();
            cboCategoria.SelectedIndex = 0;
            cboCategoria_SelectionChangeCommitted(sender, e);       // pone el primer producto de la primera categoría
            ponerLinea(true);
        }

        private void tsbDEditar_Click(object sender, EventArgs e)
        {
            ponerLinea(true);
        }

        private void tsbDEliminar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Eliminar línea?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                detalleVentasBindingSource.RemoveCurrent();
                ventasBindingSource.ResetCurrentItem();
            }
        }

        // al cambiar de categoria se filtran los productos y sale el primero
        private void cboCategoria_SelectionChangeCommitted(object sender, EventArgs e)
        {
            categoriasBindingSource.Position = cboCategoria.SelectedIndex;
            cboProducto.SelectedIndex = 0;
            cboProducto_SelectionChangeCommitted(sender, e);
        }

        // al cambiar de producto la linea se queda con su codigo y su precio
        // lo demas se rellena con el precio unitario y la cantidad, que por defecto es 1
        private void cboProducto_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DataRowView linea = (DataRowView)detalleVentasBindingSource.Current;
            linea["idProducto"] = cboProducto.SelectedValue;
            linea["precioUnitario"] = ((DataRowView)cboProducto.SelectedItem)["precio"];
        }

        // total de la linea se muestra al cambiar la cantidad, si no hay precio no hace nada
        private void numCantidad_ValueChanged(object sender, EventArgs e)
        {
            if (txtPrecioUnitario.Text != "")
                txtTotalLinea.Text = (numCantidad.Value * decimal.Parse(txtPrecioUnitario.Text)).ToString("N2");
        }

        private void btnLineaOk_Click(object sender, EventArgs e)
        {
            if (numCantidad.Value < 1)
            {
                MessageBox.Show("Debe haber al menos 1 producto en la venta.");
                return;
            }
            detalleVentasBindingSource.EndEdit();
            ventasBindingSource.ResetCurrentItem();
            ponerLinea(false);
        }

        private void btnLineaCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea descartar la línea?", "Cancelar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                detalleVentasBindingSource.CancelEdit();
                ponerLinea(false);
            }
        }

        // terminar la venta debe cumplir un minimo de datos
        private void btnTerminar_Click(object sender, EventArgs e)
        {
            if (pnlLinea.Enabled || idClienteComboBox.SelectedIndex == -1 || detalleVentasBindingSource.Count == 0)
            {
                MessageBox.Show("Es obligatorio seleccionar un cliente y agregar al menos un producto.");
                return;
            }
            // el total base es la suma de las lineas, y el neto lleva el descuento y los impuestos
          //  importeBaseTextBox.Text = petSunriseDBDataSet.DetalleVentas.Compute("SUM(totalLinea)", "idVenta = " + idVentaLabel1.Text).ToString();
           // importeTotalTextBox.Text = (decimal.Parse(importeBaseTextBox.Text) * (100 - descuentoNumericUpDown.Value) / 100 * (100 + taxNumericUpDown.Value) / 100).ToString("N2");
            ponerModo(false); // vuelve a consulta y se reactivan todos los botones
            guardar();        // se guarda en la base de datos, para salir esta el boton volver
        }

        // doble confirmación de cerrar para que no se pierdan datos
        private void formVentas_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (enEdicion || petSunriseDBDataSet.HasChanges())
            {
                if (MessageBox.Show("Hay cambios sin guardar, ¿desea salir?", "Salir", MessageBoxButtons.YesNo) == DialogResult.No)
                    e.Cancel = true;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            //si solo esta en consulta y quiree volver al menu principal, se cierra el formulario
            //el resto de los casos ya se ha controlado en el evento FormClosing
            this.Close();
        }
    }
}
