using System;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

namespace ProyectoProgra3A
{
    public partial class VentanaEditarUsuario : Window
    {
        private BarberiaDataSetTableAdapters.UsuariosTableAdapter usuariosAdapter = new BarberiaDataSetTableAdapters.UsuariosTableAdapter();
        private BarberiaDataSet ds = new BarberiaDataSet();
        private int idUsuario;

        public VentanaEditarUsuario(int id)
        {
            InitializeComponent();
            idUsuario = id;
            CargarRoles();
            CargarDatos();
        }

        private void CargarRoles()
        {
            var rolesAdapter = new BarberiaDataSetTableAdapters.RolesTableAdapter();
            rolesAdapter.Fill(ds.Roles);
            cmbRol.ItemsSource = ds.Roles.DefaultView;
            cmbRol.DisplayMemberPath = "NombreRol";
            cmbRol.SelectedValuePath = "IdRol";
        }

        private void CargarDatos()
        {
            var dsTemp = new BarberiaDataSet();
            var user = ds.Usuarios.FindByIdUsuario(idUsuario);
            if (user != null)
            {
                txtUsuario.Text = user.NombreUsuario;
                txtNombre.Text = user.NombreCompleto;
                txtEmail.Text = user.Email;
                txtTelefono.Text = user.Telefono;
                cmbRol.SelectedValue = user.IdRol;
                chkActivo.IsChecked = user.Activo;
            }
        }

        private void btnAceptar_Click(object sender, RoutedEventArgs e)
        {
            string user = txtUsuario.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string email = txtEmail.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            int rol = Convert.ToInt32(cmbRol.SelectedValue);
            bool activo = chkActivo.IsChecked ?? true;

            //validaciones  

            if (string.IsNullOrWhiteSpace(user))
            {
                MessageBox.Show("Usuario obligatorio");
                return;
            }

            if (!Regex.IsMatch(user, @"^[a-zA-Z0-9_@]+$"))
            {
                MessageBox.Show("Usuario inválido");
                return;
            }

            if (string.IsNullOrWhiteSpace(nombre) ||
                !Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ ]+$"))
            {
                MessageBox.Show("Nombre inválido");
                return;
            }

            if (string.IsNullOrWhiteSpace(telefono) ||
                !Regex.IsMatch(telefono, @"^[67]\d{7}$"))
            {
                MessageBox.Show("Teléfono inválido");
                return;
            }

            if (!string.IsNullOrWhiteSpace(email) &&
                !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Email inválido");
                return;
            }

            // bd
            var ds = new BarberiaDataSet();
            usuariosAdapter.Fill(ds.Usuarios);

            var userRow = ds.Usuarios.FirstOrDefault(u => u.IdUsuario == idUsuario);

            if (userRow == null)
            {
                MessageBox.Show("Usuario no encontrado");
                return;
            }

            //cambio
            userRow.NombreUsuario = user;
            userRow.NombreCompleto = nombre;
            userRow.Email = string.IsNullOrWhiteSpace(email) ? null : email;
            userRow.Telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono;
            userRow.IdRol = rol;
            userRow.Activo = activo;

            usuariosAdapter.Update(ds.Usuarios);

            MessageBox.Show("Usuario actualizado correctamente");

            DialogResult = true;
            Close();
        }
        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}