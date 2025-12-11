using System;
using System.Windows.Forms;

namespace peluqueria
{
    public partial class AnyadirAdministradores : Form
    {
        public AnyadirAdministradores()
        {
            InitializeComponent();
            AsignarEventos();
            this.StartPosition = FormStartPosition.CenterScreen;
            // Ajuste visual para que coincida con tu menú
            this.btnEmpleados.Text = "Usuarios"; 
        }

        private void AsignarEventos()
        {
            this.btnGuardarAdmin.Click += new EventHandler(btnGuardarAdmin_Click);

            // Navegación
            this.btnInicio.Click += (s, e) => { new Inicio().Show(); this.Hide(); };
            this.btnClientes.Click += (s, e) => { new Clientes().Show(); this.Hide(); };
            this.btnEmpleados.Click += (s, e) => { new Usuarios().Show(); this.Hide(); };
            this.btnServicios.Click += (s, e) => { new GestionServicios().Show(); this.Hide(); };
            this.logOutButton.Click += (s, e) => { new Login().Show(); this.Hide(); };
        }

        private async void btnGuardarAdmin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBoxUserNameAdmin.Text) ||
                string.IsNullOrWhiteSpace(txtBoxEmailAdmin.Text) || 
                string.IsNullOrWhiteSpace(txtBoxContraseñaAdmin.Text))
            {
                MessageBox.Show("Rellena todos los campos obligatorios.", "Atención");
                return;
            }

            // Enviamos el rol "admin" explícitamente
            bool exito = await ApiClient.RegistrarUsuarioAsync(
                txtBoxUserNameAdmin.Text,
                txtBoxEmailAdmin.Text,
                txtBoxContraseñaAdmin.Text,
                "admin" 
            );

            if (exito)
            {
                MessageBox.Show($"Administrador {txtBoxUserNameAdmin.Text} registrado con código de empleado automático.", "Éxito");
                new Usuarios().Show(); 
                this.Hide();
            }
        }
    }
}