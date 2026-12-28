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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LibreriaBancoFinal
{
    public partial class BotonVentanasSalir : UserControl
    {
        public BotonVentanasSalir()
        {
            InitializeComponent();
        }

        // PROPIEDAD TEXTO
        public string Texto
        {
            get { return (string)GetValue(TextoProperty); }
            set { SetValue(TextoProperty, value); }
        }

        public static readonly DependencyProperty TextoProperty =
            DependencyProperty.Register(
                "Texto",
                typeof(string),
                typeof(BotonVentanasSalir),
                new PropertyMetadata("Prueba"));

        // EVENTO CLICK
        public event RoutedEventHandler Click;

        private void BotonInterno_Click(object sender, RoutedEventArgs e)
        {
            Click?.Invoke(this, e);
        }
    }
}
