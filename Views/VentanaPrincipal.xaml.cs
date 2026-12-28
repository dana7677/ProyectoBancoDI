using ProyectoBanco.Controllers;
using ProyectoBanco.Navigation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ProyectoBanco.Views
{
    /// <summary>
    /// Lógica de interacción para VentanaPrincipal.xaml
    /// </summary>
        public partial class VentanaPrincipal : Window
        {
            private NavegacionController _controlador;

            public VentanaPrincipal()
            {
                InitializeComponent();

                _controlador = new NavegacionController();
            }

            private void Recibos_Click(object sender, RoutedEventArgs e)
            {
                _controlador.Navegar(Rutas.Recibos, this);
            }

            private void Transferencias_Click(object sender, RoutedEventArgs e)
            {
                _controlador.Navegar(Rutas.Transferencias, this);
            }

            private void Prestamos_Click(object sender, RoutedEventArgs e)
            {
                _controlador.Navegar(Rutas.Prestamos, this);
            }

            private void Ayuda_Click(object sender, RoutedEventArgs e)
            {
                _controlador.Navegar(Rutas.Ayuda, this);
            }
        private void Salir_Click(object sender, RoutedEventArgs e)
            {
                //Cerrar la aplicación
                Application.Current.Shutdown();
                //Cerrar Actual
                //this.Close();
            }
    }
    
}
