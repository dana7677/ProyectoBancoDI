using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using ProyectoBanco.Controllers;
using ProyectoBanco.Models;

namespace ProyectoBanco.Views
{
    public partial class VentanaTransferencias : Window
    {
        private NavegacionController _navegacionController;
        private TransferenciasController _transferenciasController;

        public VentanaTransferencias()
        {
            InitializeComponent();

            _navegacionController = new NavegacionController();
            _transferenciasController = new TransferenciasController();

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

        private void Volver_Click(object sender, RoutedEventArgs e)
        {
            _navegacionController.Volver(this);
        }

        private void SelectorCuentas_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (SelectorCuentas.SelectedItem is Cuenta cuenta)
            {
                _transferenciasController.CambiarCuenta(cuenta);
            }
        }
    }
}

