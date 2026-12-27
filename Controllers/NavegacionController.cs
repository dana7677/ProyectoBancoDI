using ProyectoBanco.Navigation;
using ProyectoBanco.Navigation;
using ProyectoBanco.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace ProyectoBanco.Controllers
{
    public class NavegacionController
    {
        public void Navegar(string ruta, Window ventanaActual)
        {
            Window nuevaVentana = null;

            switch (ruta)
            {
                case Rutas.Principal:
                    nuevaVentana = new VentanaPrincipal();
                    break;

                case Rutas.Transferencias:
                    nuevaVentana = new VentanaTransferencias();
                    break;

                case Rutas.Recibos:
                    nuevaVentana = new VentanaRecibos();
                    break;

                case Rutas.Prestamos:
                    nuevaVentana = new VentanaPrestamos();
                    break;

                case Rutas.Ayuda:
                    nuevaVentana = new VentanaAyuda();
                    break;
            }

            if (nuevaVentana != null)
            {
                nuevaVentana.Owner = ventanaActual;
                nuevaVentana.Show();

                ventanaActual.Hide();
            }
        }

        public void Volver(Window ventanaActual)
        {
            if (ventanaActual.Owner != null)
            {
                ventanaActual.Owner.Show();
                ventanaActual.Close();
            }
        }
    }
}
