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
    public partial class formMenu : Form
    {
        public static formMenu fMenu;
        public formMenu()
        {
            InitializeComponent();
            
        }

    

        private void formMenu_Load(object sender, EventArgs e)
        {

            //Segun el rol que se inice, le damos la bienvenida persoanlizada al usuario y le mostramos su rol       
            if (Properties.Settings.Default.Rol == "Administrador")
            { lblUsuario.Text += "Administrador"; }
            else if (Properties.Settings.Default.Rol == "Vendedor")
            { lblUsuario.Text += "Dependiente"; }
            else
            { lblUsuario.Text += "Personal de Almacén"; }

            // Debajo pongo el nombre de usuario que ha entrado
            lblRol.Text += Properties.Settings.Default.Usuario;

            //creamos un metodo que se muestren los botones segun el rol del usuario que ha iniciado sesion
            Mostrar();
            fMenu = this;
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            // Cuando se cierre el menu vuelve a aparecer el formulario de login
            formLogin.fLog.Visible = true;
            // Cerramos el menu
            this.Close();
            
        }

        private void Mostrar()
        {
            //El único botoón que solo puede ver el admin es el de empleados, asi que si es quien inicia sesion, se le muestra
            if (Properties.Settings.Default.Rol == "Administrador")
            {
                btnEmpleados.Visible = true;   // el administrador ve Empleados
            }
            else
            {
                btnEmpleados.Visible = false;  // Vendedor y Almacén no lo ven
            }
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            //Abrir el maestro detalle de ventas
            formVentas fVentas = new formVentas();
            fVentas.ShowDialog();
        }
    }
}
