using ProyectoBanco.Views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ProyectoBanco
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool condAbrirregistro=true;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnInicio_Click(object sender, RoutedEventArgs e)
        {

            if (condAbrirregistro == true) 
            {
                VentanaPrincipal ventana = new VentanaPrincipal();

                ventana.Show();

                this.Close();
            }
            else 
            {
                MessageBox.Show("Error al entrar", "error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}