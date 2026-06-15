using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Linq;

namespace ProyectoProgra3A
{
    public partial class WinSignUp : Window
    {
        private BarberiaDataSetTableAdapters.UsuariosTableAdapter usuariosAdapter = new BarberiaDataSetTableAdapters.UsuariosTableAdapter();

        public WinSignUp()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, RoutedEventArgs e)
        {
            string user = txtUsuario.Text.Trim();
            string pass = txtPassword.Password;
            string confirm = txtConfirmPassword.Password;
            string nombre = txtNombreCompleto.Text.Trim();
            string email = txtEmail.Text.Trim();
            string telefono = txtTelefono.Text.Trim();

            // usuario
            if (string.IsNullOrWhiteSpace(user))
            {
                lblMensaje.Text = "Usuario obligatorio";
                return;
            }

            if (!Regex.IsMatch(user, @"^[a-zA-Z0-9_@]+$"))
            {
                lblMensaje.Text = "Usuario inválido";
                return;
            }

            // contraseña
            if (string.IsNullOrWhiteSpace(pass))
            {
                lblMensaje.Text = "Contraseña obligatoria";
                return;
            }

            if (pass.Length < 6)
            {
                lblMensaje.Text = "Mínimo 6 caracteres";
                return;
            }

            if (!Regex.IsMatch(pass, @"[A-Z]"))
            {
                lblMensaje.Text = "Debe tener al menos 1 mayúscula";
                return;
            }

            if (pass != confirm)
            {
                lblMensaje.Text = "Contraseñas no coinciden";
                return;
            }

            // Nombre
            if (string.IsNullOrWhiteSpace(nombre))
            {
                lblMensaje.Text = "Nombre obligatorio";
                return;
            }

            if (!Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ ]+$"))
            {
                lblMensaje.Text = "Nombre inválido";
                return;
            }

            // Validar telefono
            if (string.IsNullOrWhiteSpace(telefono))
            {
                lblMensaje.Text = "Teléfono obligatorio";
                return;
            }

            if (!Regex.IsMatch(telefono, @"^[67]\d{7}$"))
            {
                lblMensaje.Text = "Teléfono inválido ";
                return;
            }

            // email
            if (!string.IsNullOrWhiteSpace(email) &&
                !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                lblMensaje.Text = "Email inválido";
                return;
            }

            var ds = new BarberiaDataSet();
            usuariosAdapter.Fill(ds.Usuarios);

            if (ds.Usuarios.Any(u => u.NombreUsuario == user))
            {
                lblMensaje.Text = "El usuario ya existe";
                return;
            }

            var newRow = ds.Usuarios.NewUsuariosRow();

            newRow.NombreUsuario = user;
            newRow.Contrasena = pass;
            newRow.NombreCompleto = nombre;
            newRow.Email = string.IsNullOrWhiteSpace(email) ? null : email;
            newRow.Telefono = telefono;
            newRow.IdRol = 3;
            newRow.FechaRegistro = DateTime.Now;
            newRow.Activo = true;

            ds.Usuarios.AddUsuariosRow(newRow);
            usuariosAdapter.Update(ds.Usuarios);

            MessageBox.Show("Registro exitoso", "Éxito",
                MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}