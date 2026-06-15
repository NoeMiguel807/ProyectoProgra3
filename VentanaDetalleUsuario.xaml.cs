using System;
using System.Data;
using System.Linq;
using System.Windows;

namespace ProyectoProgra3A
{
    public partial class VentanaDetalleUsuario : Window
    {
        private int idUsuario;
        private BarberiaDataSetTableAdapters.UsuariosTableAdapter usuariosAdapter =
            new BarberiaDataSetTableAdapters.UsuariosTableAdapter();

        private BarberiaDataSetTableAdapters.RolesTableAdapter rolesAdapter =
            new BarberiaDataSetTableAdapters.RolesTableAdapter();

        public VentanaDetalleUsuario(int id)
        {
            InitializeComponent();
            idUsuario = id;
            CargarDatos();
        }

        private void CargarDatos()
        {
            var ds = new BarberiaDataSet();

            usuariosAdapter.Fill(ds.Usuarios);
            rolesAdapter.Fill(ds.Roles);

            var user = ds.Usuarios.FirstOrDefault(u => u.IdUsuario == idUsuario);

            if (user == null)
            {
                MessageBox.Show("Usuario no encontrado");
                Close();
                return;
            }

            var rol = ds.Roles.FirstOrDefault(r => r.IdRol == user.IdRol);

            txtUsuario.Text = user.NombreUsuario;
            txtNombre.Text = user.NombreCompleto;
            txtEmail.Text = user.IsEmailNull() ? "Sin correo" : user.Email;
            txtTelefono.Text = user.IsTelefonoNull() ? "Sin teléfono" : user.Telefono;
            txtRol.Text = rol != null ? rol.NombreRol : "Sin rol";
            txtEstado.Text = user.Activo ? "Activo" : "Desactivado";
        }

        private void btnEditar_Click(object sender, RoutedEventArgs e)
        {
            VentanaEditarUsuario ventana = new VentanaEditarUsuario(idUsuario);
            ventana.ShowDialog();

            // recargar datos después de editar
            CargarDatos();
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}