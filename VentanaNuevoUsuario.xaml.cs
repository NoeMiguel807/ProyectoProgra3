using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

namespace ProyectoProgra3A
{
    public partial class VentanaNuevoUsuario : Window
    {
        private BarberiaDataSetTableAdapters.UsuariosTableAdapter usuariosAdapter = new BarberiaDataSetTableAdapters.UsuariosTableAdapter();
        private int idRol;
        private string nombreRol;

        public VentanaNuevoUsuario(int rolId, string rolNombre)
        {
            InitializeComponent();
            idRol = rolId;
            nombreRol = rolNombre;
            lblTitulo.Text = $"CREAR {nombreRol.ToUpper()}";
        }
        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            string user = txtUsuario.Text.Trim();
            string pass = txtPassword.Password;
            string nombre = txtNombre.Text.Trim();
            string email = txtEmail.Text.Trim();
            string telefono = txtTelefono.Text.Trim();

            //Validar usuario
            if (!Regex.IsMatch(user, @"^[a-zA-Z0-9_@]+$"))
            {
                MessageBox.Show("Usuario solo puede contener letras, números, _ o @");
                return;
            }

            // validar password
            if (pass.Length < 6 || !Regex.IsMatch(pass, @"[A-Z]"))
            {
                MessageBox.Show("Contraseña mínima 6 caracteres y al menos 1 mayúscula");
                return;
            }

            // Validar nombre
            if (!Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ ]+$"))
            {
                MessageBox.Show("Nombre solo debe contener letras");
                return;
            }

            // Validar telefono
            if (!Regex.IsMatch(telefono, @"^[67]\d{7}$"))
            {
                MessageBox.Show("Teléfono debe tener 8 dígitos y empezar con 6 o 7");
                return;
            }

            // validamos email si lo pone 
            if (!string.IsNullOrWhiteSpace(email) &&
                !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Email inválido");
                return;
            }

            var ds = new BarberiaDataSet();
            usuariosAdapter.Fill(ds.Usuarios);

            bool existe = ds.Usuarios.Any(u => u.NombreUsuario == user);

            if (existe)
            {
                MessageBox.Show("El usuario ya existe");
                return;
            }

            var newRow = ds.Usuarios.NewUsuariosRow();

            newRow.NombreUsuario = user;
            newRow.Contrasena = pass;
            newRow.NombreCompleto = nombre;
            newRow.Email = string.IsNullOrWhiteSpace(email) ? null : email;
            newRow.Telefono = telefono;
            newRow.IdRol = idRol;
            newRow.FechaRegistro = DateTime.Now;
            newRow.Activo = true;

            ds.Usuarios.AddUsuariosRow(newRow);
            usuariosAdapter.Update(ds.Usuarios);

            MessageBox.Show("Usuario creado correctamente");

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