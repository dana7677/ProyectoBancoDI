using ProyectoBanco.Controllers;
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
        private NavegacionController _controlador;

        public VentanaRecibos()
        {
            InitializeComponent();

            _controlador = new NavegacionController();
        }

        private void Volver_Click(object sender, RoutedEventArgs e)
        {
            _controlador.Volver(this);
        }

        private void CrearInforme_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Aquí generaremos el informe PDF de recibos.",
                "Informe de recibos",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

}
