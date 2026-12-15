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
        public formVentas()
        {
            InitializeComponent();
        }

        private void ventasBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.ventasBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.petSunriseDBDataSet);

        }

        private void ventasBindingNavigatorSaveItem_Click_1(object sender, EventArgs e)
        {
            this.Validate();
            this.ventasBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.petSunriseDBDataSet);

        }

        private void formVentas_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'petSunriseDBDataSet.DetalleVentas' Puede moverla o quitarla según sea necesario.
            this.detalleVentasTableAdapter.Fill(this.petSunriseDBDataSet.DetalleVentas);
            // TODO: esta línea de código carga datos en la tabla 'petSunriseDBDataSet.DetalleVentas' Puede moverla o quitarla según sea necesario.
            this.detalleVentasTableAdapter.Fill(this.petSunriseDBDataSet.DetalleVentas);
            // TODO: esta línea de código carga datos en la tabla 'petSunriseDBDataSet.Ventas' Puede moverla o quitarla según sea necesario.
            this.ventasTableAdapter.Fill(this.petSunriseDBDataSet.Ventas);

        }
    }
}
