using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DAM2_DI_PetSunrise_DeLuca_Tatiana
{
    public partial class formLogin : Form
    {
        public static formLogin fLog;
        public formLogin()
        {
            InitializeComponent();
        }

        private void formLogin_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'petSunriseDBDataSet.Empleados' Puede moverla o quitarla según sea necesario.
            this.empleadosTableAdapter.Fill(this.petSunriseDBDataSet.Empleados);
            fLog = this;
        }
        private void btnVer_Click(object sender, EventArgs e)
        {
            // Cambio entre ver la contraseña y ocultarla cada vez que se pulsa el ojo
            passTextBox.UseSystemPasswordChar = !passTextBox.UseSystemPasswordChar;
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            PetSunriseDBDataSet.EmpleadosRow fila;
            if (empleadosBindingSource1.Find("usuario", usuarioTextBox.Text) != -1)
            {
                fila = (PetSunriseDBDataSet.EmpleadosRow)petSunriseDBDataSet.Empleados.Rows[empleadosBindingSource1.Find("usuario", usuarioTextBox.Text)];
                if (fila.pass == passTextBox.Text)
                {
                    Properties.Settings.Default.Rol = fila.rol;
                    Properties.Settings.Default.Usuario = fila.usuario;
                    formMenu inicio = new formMenu();
                    this.Visible = false;
                    inicio.Show();
                    //reseteamos los valores, despues de uinicio, del usuario que entro antes para que cuando se cierre sesion no se guarden
                    passTextBox.Text = "";
                    usuarioTextBox.Text = "";
                   
                }
                else
                { MessageBox.Show("Contraseña inválida."); }
            }

            else { MessageBox.Show("Usuario inválido."); }
        }
    }
}