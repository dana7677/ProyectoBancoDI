using ProyectoBanco.Controllers;
using ProyectoBanco.Models;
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

            CargarCuentas();
            }
            private void CargarCuentas()
            {
                var cuentas = new List<Cuenta>
                {
                   new Cuenta(1, "Cuenta Nómina", "ES12 **** **** **** 3456", 2500, "Nómina"),
                   new Cuenta(2, "Cuenta Ahorro", "ES65 **** **** **** 7890", 5000, "Ahorro"),
                   new Cuenta(3, "Cuenta Gastos", "ES98 **** **** **** 1234", 850, "Corriente")
                };

                  SelectorCuentas.ItemsSource = cuentas;
                  SelectorCuentas.SelectedItem = cuentas[0];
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
            private void SelectorCuentas_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
            {
                if (SelectorCuentas.SelectedItem is Cuenta cuenta)
                {
                // Aquí guardaremos la cuenta seleccionada
                // para las operaciones iniciadas desde la ventana principal.
                    TxtSaldoCuenta.Text = $"Saldo: {cuenta.Saldo:N2} €";
                }
            }
        }
    
}
