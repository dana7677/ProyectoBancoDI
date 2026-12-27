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
    /// <summary>
    /// Interaction logic for BotonVolver.xaml
    /// </summary>
    public partial class BotonVolver : UserControl
    {
        public event RoutedEventHandler Click;

        public BotonVolver()
        {
            InitializeComponent();

            BtnVolver.Click += (sender, e) =>
            {
                Click?.Invoke(this, e);
            };
        }
    }
}
