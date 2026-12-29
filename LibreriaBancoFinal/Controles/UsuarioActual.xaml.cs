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

namespace LibreriaBancoFinal.Controles
{
    /// <summary>
    /// Interaction logic for UsuarioActual.xaml
    /// </summary>
    public partial class UsuarioActual : UserControl
    {
        public UsuarioActual()
        {
            InitializeComponent();
        }
        // NOMBRE DEL USUARIO
        public string NombreUsuario
        {
            get { return (string)GetValue(NombreUsuarioProperty); }
            set { SetValue(NombreUsuarioProperty, value); }
        }

        public static readonly DependencyProperty NombreUsuarioProperty =
            DependencyProperty.Register(
                "NombreUsuario",
                typeof(string),
                typeof(UsuarioActual),
                new PropertyMetadata("Usuario"));
    }
}

