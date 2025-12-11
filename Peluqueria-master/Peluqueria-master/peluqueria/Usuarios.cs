using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace peluqueria
{
    public partial class Usuarios : Form
    {
        public Usuarios()
        {
            InitializeComponent();
        }

        private async void Usuarios_Load(object sender, EventArgs e)
        {
            // Cargar usuarios al iniciar
            await CargarUsuarios();
        }

        private async Task CargarUsuarios()
        {
            try
            {
                var listaUsuarios = await ApiClient.GetUsuariosAsync();
                // Aquí iría el código para mostrar la lista en un DataGridView, por ejemplo:
                // dataGridViewUsuarios.DataSource = listaUsuarios;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar usuarios: " + ex.Message);
            }
        }

        private void btnAnyadirUsuario_Click(object sender, EventArgs e)
        {
            EleccionAnyadirTipoUsuarios eleccion = new EleccionAnyadirTipoUsuarios();
            eleccion.ShowDialog();
            // Recargar lista al volver
            _ = CargarUsuarios(); 
        }

        private void btnEditarUsuario_Click(object sender, EventArgs e)
        {
            // AHORA ESTO FUNCIONARÁ PORQUE LA CLASE SE LLAMA EditarUsuarios
            EditarUsuarios editar = new EditarUsuarios(); 
            editar.ShowDialog();
            _ = CargarUsuarios();
        }

        private void btnEliminarUsuario_Click(object sender, EventArgs e)
        {
            EliminarUsuario eliminar = new EliminarUsuario();
            eliminar.ShowDialog();
            _ = CargarUsuarios();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            mainMenu menu = new mainMenu();
            this.Hide();
            menu.Show();
        }
    }
}