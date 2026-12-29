using System;
using System.Collections;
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
        public partial class SelectorCuenta : UserControl
        {
            public SelectorCuenta()
            {
                InitializeComponent();
            }

            // LISTA DE CUENTAS
            public static readonly DependencyProperty ItemsSourceProperty =
                DependencyProperty.Register(
                    nameof(ItemsSource),
                    typeof(IEnumerable),
                    typeof(SelectorCuenta),
                    new PropertyMetadata(null, OnItemsSourceChanged));

            public IEnumerable ItemsSource
            {
                get => (IEnumerable)GetValue(ItemsSourceProperty);
                set => SetValue(ItemsSourceProperty, value);
            }

            private static void OnItemsSourceChanged(
                DependencyObject d, DependencyPropertyChangedEventArgs e)
            {
                var control = (SelectorCuenta)d;
                control.CmbCuentas.ItemsSource = e.NewValue as IEnumerable;
            }

            // CUENTA SELECCIONADA
            public static readonly DependencyProperty SelectedItemProperty =
                DependencyProperty.Register(
                    nameof(SelectedItem),
                    typeof(object),
                    typeof(SelectorCuenta),
                    new FrameworkPropertyMetadata(
                        null,
                        FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                        OnSelectedItemChanged));

            public object SelectedItem
            {
                get => GetValue(SelectedItemProperty);
                set => SetValue(SelectedItemProperty, value);
            }

            private static void OnSelectedItemChanged(
                DependencyObject d, DependencyPropertyChangedEventArgs e)
            {
                var control = (SelectorCuenta)d;
                control.CmbCuentas.SelectedItem = e.NewValue;
            }

            // EVENTO DE CAMBIO DE CUENTA
            public event SelectionChangedEventHandler? SelectionChanged;

            private void CmbCuentas_SelectionChanged(
                object sender, SelectionChangedEventArgs e)
            {
                SetCurrentValue(SelectedItemProperty, CmbCuentas.SelectedItem);
                SelectionChanged?.Invoke(this, e);
            }
        }
    
}