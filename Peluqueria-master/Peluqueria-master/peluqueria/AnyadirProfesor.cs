using System;
using System.Windows.Forms;

namespace peluqueria
{
    public partial class AnyadirProfesor : Form
    {
        public AnyadirProfesor()
        {
            InitializeComponent();
            AsignarEventos();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void AsignarEventos()
        {
            this.btnGuardarProfesor.Click += new EventHandler(btnGuardarProfesor_Click);

            // Menú
            this.btnInicio.Click += (s, e) => { new Inicio().Show(); this.Hide(); };
            this.btnClientes.Click += (s, e) => { new Clientes().Show(); this.Hide(); };
            this.btnServicios.Click += (s, e) => { new AnyadirServicios().Show(); this.Hide(); }; // O GestiónServicios
            this.btnEmpleados.Click += (s, e) => { 
                 // Probablemente quieras ir al listado, no a "Añadir Administradores"
                 // new Usuarios().Show(); 
                 MessageBox.Show("Ya estás en la sección de empleados.");
            };
            this.logOutButton.Click += (s, e) => { new Login().Show(); this.Hide(); };
        }

        private async void btnGuardarProfesor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBoxNombreProfesor.Text) || // Usaremos esto como Username
                string.IsNullOrWhiteSpace(txtBoxEmailProfesor.Text) ||
                string.IsNullOrWhiteSpace(txtBoxContraseñaContrasenyaProfesor.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Error");
                return;
            }

            // CONEXIÓN CON JAVA
            // Registramos al profesor como 'admin' en Java para que tenga permisos,
            // o como 'user' si prefieres que no toque nada crítico.
            bool exito = await ApiClient.RegistrarUsuarioAsync(
                txtBoxNombreProfesor.Text, // Username
                txtBoxEmailProfesor.Text,
                txtBoxContraseñaContrasenyaProfesor.Text,
                "admin" // Rol en Java
            );

            if (exito)
            {
                MessageBox.Show($"Profesor {txtBoxNombreProfesor.Text} registrado en el sistema.", "Éxito");
                txtBoxNombreProfesor.Clear();
                txtBoxEmailProfesor.Clear();
                txtBoxContraseñaContrasenyaProfesor.Clear();
                if(txtBoxUsernameProfesor != null) txtBoxUsernameProfesor.Clear();
            }
            else
            {
                MessageBox.Show("Error al registrar. Puede que el usuario o email ya existan.", "Error API");
            }
        }
    }
}