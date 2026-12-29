using ProyectoBanco.Controllers;
using ProyectoBanco.Models;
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
    /// Interaction logic for VentanaRecibos.xaml
    /// </summary>
    public partial class VentanaRecibos : Window
    {
        private NavegacionController _navegacionController;
        private RecibosController _recibosController;

        public VentanaRecibos()
        {
            InitializeComponent();

            _navegacionController = new NavegacionController();
            _recibosController = new RecibosController();

            // Cuentas de prueba
            var cuentas = new List<Cuenta>
            {
                new Cuenta(1, "Cuenta Nómina", "ES12 **** **** **** 3456", 2500, "Nómina"),
                new Cuenta(2, "Cuenta Ahorro", "ES65 **** **** **** 7890", 5000, "Ahorro"),
                new Cuenta(3, "Cuenta Gastos", "ES98 **** **** **** 1234", 850, "Corriente")
            };

            // Cargamos las cuentas en el selector
            SelectorCuentas.ItemsSource = cuentas;

            // Seleccionamos la primera cuenta
            SelectorCuentas.SelectedItem = cuentas[0];
        }

        private void Volver_Click(object sender, RoutedEventArgs e)
        {
            _navegacionController.Volver(this);
        }

        private void SelectorCuentas_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (SelectorCuentas.SelectedItem is Cuenta cuenta)
            {
                _recibosController.CambiarCuenta(cuenta);
            }
        }
    }
}
