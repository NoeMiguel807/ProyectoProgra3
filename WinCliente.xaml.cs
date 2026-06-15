using System;
using System.Data;
using System.Linq;
using System.Windows;

namespace ProyectoProgra3A
{
    public partial class WinCliente : Window
    {
        private BarberiaDataSetTableAdapters.CitasTableAdapter citasAdapter = new BarberiaDataSetTableAdapters.CitasTableAdapter();
        private BarberiaDataSetTableAdapters.UsuariosTableAdapter usuariosAdapter = new BarberiaDataSetTableAdapters.UsuariosTableAdapter();
        private BarberiaDataSetTableAdapters.ServiciosTableAdapter serviciosAdapter = new BarberiaDataSetTableAdapters.ServiciosTableAdapter();
        private BarberiaDataSet ds = new BarberiaDataSet();
        private int idCliente;

        public WinCliente(int id)
        {
            InitializeComponent();
            idCliente = id;
            CargarServicios();
            CargarBarberos();
            CargarMisCitas();
            CargarHorasIniciales();
            CargarDatosPersonales();
        }

        private void CargarServicios()
        {
            serviciosAdapter.Fill(ds.Servicios);
            var servicios = ds.Servicios.Where(s => s.Activo == true).CopyToDataTable();
            dgServicios.ItemsSource = servicios.DefaultView;
            cmbServicios.ItemsSource = servicios.DefaultView;
            cmbServicios.DisplayMemberPath = "NombreServicio";
            cmbServicios.SelectedValuePath = "IdServicio";
        }

        private void CargarBarberos()
        {
            usuariosAdapter.Fill(ds.Usuarios);
            var barberos = ds.Usuarios.Where(u => u.IdRol == 2 && u.Activo == true).CopyToDataTable();
            cmbBarberos.ItemsSource = barberos.DefaultView;
            cmbBarberos.DisplayMemberPath = "NombreCompleto";
            cmbBarberos.SelectedValuePath = "IdUsuario";
        }

        private void CargarMisCitas()
        {
            citasAdapter.Fill(ds.Citas);
            usuariosAdapter.Fill(ds.Usuarios);
            serviciosAdapter.Fill(ds.Servicios);

            var query = from c in ds.Citas
                        where c.IdCliente == idCliente
                        join b in ds.Usuarios on c.IdBarbero equals b.IdUsuario
                        join s in ds.Servicios on c.IdServicio equals s.IdServicio
                        select new
                        {
                            c.IdCita,
                            Barbero = b.NombreCompleto,
                            Servicio = s.NombreServicio,
                            Fecha = c.FechaHora,
                            c.Estado,
                            Nota = c.IsNotaNull() ? "Sin notas" : c.Nota
                        };

            dgMisCitas.ItemsSource = query.ToList();
        }

        private void CargarHorasIniciales()
        {
            cmbHora.Items.Clear();
            for (int i = 9; i <= 19; i++)
            {
                cmbHora.Items.Add($"{i:00}:00");
                if (i < 19) cmbHora.Items.Add($"{i:00}:30");
            }
            if (cmbHora.Items.Count > 0) cmbHora.SelectedIndex = 0;
        }

        private void CargarDatosPersonales()
        {
            usuariosAdapter.Fill(ds.Usuarios);

            var cliente = ds.Usuarios.FirstOrDefault(u => u.IdUsuario == idCliente);

            if (cliente != null)
            {
                txtUsuario.Text = cliente.NombreUsuario;
                txtNombre.Text = cliente.NombreCompleto;
                txtEmail.Text = cliente.IsEmailNull() ? "Sin correo" : cliente.Email;
                lblTitulo.Text = $"PANEL DEL CLIENTE - {cliente.NombreCompleto}";
            }
        }

        // consultar baberos disponibles uen una hora esopécifica
        private void cmbBarberos_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            FiltrarHorasDisponibles();
        }

        // actualizar precio/duración y filtrar horas
        private void cmbServicios_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbServicios.SelectedItem is DataRowView row)
            {
                lblPrecio.Text = $"${row["Precio"]:F2}";
                lblDuracion.Text = $"{row["DuracionMinutos"]} min";
                FiltrarHorasDisponibles();
            }
        }

        // Evento: cambiar fecha -> filtrar horas
        private void dpFecha_SelectedDateChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            FiltrarHorasDisponibles();
        }

        private void FiltrarHorasDisponibles()
        {
            if (cmbBarberos.SelectedValue == null || cmbServicios.SelectedValue == null || dpFecha.SelectedDate == null)
                return;

            int idBarbero = Convert.ToInt32(cmbBarberos.SelectedValue);
            DateTime fecha = dpFecha.SelectedDate.Value;
            int duracion = Convert.ToInt32(((DataRowView)cmbServicios.SelectedItem)["DuracionMinutos"]);

            citasAdapter.Fill(ds.Citas);
            var citasOcupadas = ds.Citas.Where(c => c.IdBarbero == idBarbero &&
                                                    c.Estado != "Cancelada" &&
                                                    c.FechaHora.Date == fecha.Date);

            cmbHora.Items.Clear();
            for (int h = 9; h <= 19; h++)
            {
                for (int m = 0; m < 60; m += 30)
                {
                    DateTime inicio = new DateTime(fecha.Year, fecha.Month, fecha.Day, h, m, 0);
                    DateTime fin = inicio.AddMinutes(duracion);
                    if (fin.Hour > 20 || (fin.Hour == 20 && fin.Minute > 0)) continue;
                    if (inicio < DateTime.Now) continue;

                    bool disponible = true;
                    foreach (var cita in citasOcupadas)
                    {
                        var servicioCita = ds.Servicios.FirstOrDefault(s => s.IdServicio == cita.IdServicio);
                        int duracionCita = servicioCita != null ? servicioCita.DuracionMinutos : 30;
                        DateTime finCita = cita.FechaHora.AddMinutes(duracionCita);
                        if (inicio < finCita && fin > cita.FechaHora) { disponible = false; break; }
                    }
                    if (disponible) cmbHora.Items.Add($"{h:00}:{m:00}");
                }
            }
            if (cmbHora.Items.Count == 0) cmbHora.Items.Add("No hay horas");
            else cmbHora.SelectedIndex = 0;
        }

        private void btnGuardarCita_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbBarberos.SelectedValue == null || cmbServicios.SelectedValue == null ||
                    dpFecha.SelectedDate == null || cmbHora.SelectedItem == null ||
                    cmbHora.SelectedItem.ToString() == "No hay horas")
                {
                    MessageBox.Show("Complete todos los datos correctamente");
                    return;
                }

                int idBarbero = Convert.ToInt32(cmbBarberos.SelectedValue);
                int idServicio = Convert.ToInt32(cmbServicios.SelectedValue);
                DateTime fecha = dpFecha.SelectedDate.Value;
                string hora = cmbHora.SelectedItem.ToString();
                DateTime fechaHora = DateTime.Parse($"{fecha:yyyy-MM-dd} {hora}:00");
                int duracion = Convert.ToInt32(((DataRowView)cmbServicios.SelectedItem)["DuracionMinutos"]);
                if (fechaHora.AddMinutes(duracion).Hour > 20)
                {
                    MessageBox.Show("El servicio termina después de las 8:00 PM");
                    return;
                }

                // Insertar cita
                citasAdapter.Insert(idCliente, idBarbero, idServicio, fechaHora, "Pendiente", DateTime.Now, null);
                MessageBox.Show("Cita agendada exitosamente");
                CargarMisCitas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgMisCitas_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgMisCitas.SelectedItem is DataRowView row)
            {
                int idCita = Convert.ToInt32(row["IdCita"]);
                VentanaEditarCita ventana = new VentanaEditarCita(idCita, false);
                ventana.Owner = this;
                ventana.ShowDialog();
                CargarMisCitas();
            }
        }

        private void btnCancelarCita_Click(object sender, RoutedEventArgs e)
        {
            if (dgMisCitas.SelectedItem is DataRowView row)
            {
                int idCita = Convert.ToInt32(row["IdCita"]);

                if (MessageBox.Show("¿Cancelar esta cita?", "Confirmar",
                    MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                    return;

                var dsTemp = new BarberiaDataSet();
                citasAdapter.Fill(dsTemp.Citas);

                var cita = dsTemp.Citas.FirstOrDefault(c => c.IdCita == idCita);

                if (cita == null)
                {
                    MessageBox.Show("Cita no encontrada");
                    return;
                }

                if (cita.Estado != "Pendiente")
                {
                    MessageBox.Show("Solo se pueden cancelar citas en estado PENDIENTE");
                    return;
                }

                cita.Estado = "Cancelada";
                citasAdapter.Update(dsTemp.Citas);

                MessageBox.Show("Cita cancelada correctamente");

                CargarMisCitas();
            }
            else
            {
                MessageBox.Show("Seleccione una cita");
            }
        }

        private void btnRefrescar_Click(object sender, RoutedEventArgs e)
        {
            CargarMisCitas();
        }

        private void btnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }

        private void btnCambiarPass_Click(object sender, RoutedEventArgs e)
        {
            string nueva = Microsoft.VisualBasic.Interaction.InputBox("Nueva contraseña:", "Cambiar contraseña", "");
            if (!string.IsNullOrEmpty(nueva) && nueva.Length >= 6)
            {
                var usuario = ds.Usuarios.FirstOrDefault(u => u.IdUsuario == idCliente);
                if (usuario != null)
                {
                    usuario.Contrasena = nueva;
                    usuariosAdapter.Update(usuario);
                    MessageBox.Show("Contraseña actualizada");
                }
            }
            else if (!string.IsNullOrEmpty(nueva)) MessageBox.Show("Mínimo 6 caracteres");
        }
    }
}