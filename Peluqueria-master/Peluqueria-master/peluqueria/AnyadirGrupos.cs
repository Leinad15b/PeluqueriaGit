using System;
using System.Windows.Forms;

namespace peluqueria
{
    public partial class AnyadirGrupos : Form
    {
        public AnyadirGrupos()
        {
            InitializeComponent();
            AsignarEventos();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void AsignarEventos()
        {
            this.btnGuardarGrupo.Click += new EventHandler(btnGuardarGrupo_Click);

            // Navegación
            this.btnInicio.Click += (s, e) => { new Inicio().Show(); this.Hide(); };
            this.btnClientes.Click += (s, e) => { new Clientes().Show(); this.Hide(); };
            this.btnEmpleados.Click += (s, e) => { new Usuarios().Show(); this.Hide(); }; 
            this.btnServicios.Click += (s, e) => { new GestionServicios().Show(); this.Hide(); };
            this.logOutButton.Click += (s, e) => { new Login().Show(); this.Hide(); };
        }

        private async void btnGuardarGrupo_Click(object sender, EventArgs e)
        {
            // Nota: Usamos los nombres de tus TextBoxes del archivo .Designer.cs
            // txtBoxNombreGrupo parece ser el Username en tu diseño visual
            
            if (string.IsNullOrWhiteSpace(txtBoxNombreGrupo.Text) ||
                string.IsNullOrWhiteSpace(txtBoxEmailGrupo.Text) ||
                string.IsNullOrWhiteSpace(txtBoxContraseñaContrasenyaGrupo.Text))
            {
                MessageBox.Show("Nombre, Email y Contraseña son obligatorios.", "Aviso");
                return;
            }

            // IMPORTANTE: Java no tiene "case: grupo" en el registro.
            // Lo registramos como usuario normal (rol vacío o user) para que al menos pueda entrar.
            bool exito = await ApiClient.RegistrarUsuarioAsync(
                txtBoxNombreGrupo.Text, // Usamos Nombre como Username
                txtBoxEmailGrupo.Text,
                txtBoxContraseñaContrasenyaGrupo.Text,
                "user" // Rol genérico
            );

            if (exito)
            {
                MessageBox.Show($"Grupo registrado (como Usuario Estándar).", "Info");
                txtBoxNombreGrupo.Clear();
                txtBoxEmailGrupo.Clear();
                txtBoxContraseñaContrasenyaGrupo.Clear();
            }
        }
    }
}