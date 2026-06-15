using System;
using System.Data;
using System.Linq;
using System.Windows;

namespace ProyectoProgra3A
{
    public partial class VentanaEditarCita : Window
    {
        private BarberiaDataSetTableAdapters.CitasTableAdapter citasAdapter =
            new BarberiaDataSetTableAdapters.CitasTableAdapter();
        private BarberiaDataSetTableAdapters.UsuariosTableAdapter usuariosAdapter =
            new BarberiaDataSetTableAdapters.UsuariosTableAdapter();
        private BarberiaDataSetTableAdapters.ServiciosTableAdapter serviciosAdapter =
            new BarberiaDataSetTableAdapters.ServiciosTableAdapter();

        private BarberiaDataSet ds = new BarberiaDataSet();
        private int idCita;

        public VentanaEditarCita(int id, bool esAdmin = false)
        {
            InitializeComponent();
            idCita = id;

            CargarCita();

            if (!esAdmin)
            {
                cmbEstado.IsEnabled = false;
                txtNota.IsReadOnly = true;
                btnGuardar.Visibility = Visibility.Collapsed;
            }
        }

        //  CARGAR UNA SOLA CITA
        private void CargarCita()
        {
            citasAdapter.Fill(ds.Citas);
            usuariosAdapter.Fill(ds.Usuarios);
            serviciosAdapter.Fill(ds.Servicios);

            var cita = ds.Citas.FirstOrDefault(c => c.IdCita == idCita);

            if (cita == null)
            {
                MessageBox.Show("Cita no encontrada");
                Close();
                return;
            }

            txtFecha.Text = cita.FechaHora.ToString("dd/MM/yyyy HH:mm");
            cmbEstado.Text = cita.Estado;
            txtNota.Text = cita.IsNotaNull() ? "Sin notas" : cita.Nota;


            var cliente = ds.Usuarios.FirstOrDefault(u => u.IdUsuario == cita.IdCliente);
            var barbero = ds.Usuarios.FirstOrDefault(u => u.IdUsuario == cita.IdBarbero);
            var servicio = ds.Servicios.FirstOrDefault(s => s.IdServicio == cita.IdServicio);

            txtCliente.Text = cliente != null ? cliente.NombreCompleto : "Desconocido";
            txtBarbero.Text = barbero != null ? barbero.NombreCompleto : "Desconocido";
            txtServicio.Text = servicio != null ? servicio.NombreServicio : "Desconocido"; ;
        }

        // GUARDAR 
        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            var cita = ds.Citas.FirstOrDefault(c => c.IdCita == idCita);

            if (cita == null)
            {
                MessageBox.Show("Error: cita no encontrada");
                return;
            }

            if (cita.Estado == "Cancelado")
            {
                MessageBox.Show("No se puede modificar una cita cancelada");
                return;
            }

            cita.Estado = cmbEstado.Text;

            citasAdapter.Update(ds.Citas);

            MessageBox.Show("Cita actualizada correctamente");
            Close();
        }

        private void btnCerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}