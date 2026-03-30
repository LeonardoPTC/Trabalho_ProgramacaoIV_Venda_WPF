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
using umfg.venda.app.Commands;
using umfg.venda.app.Interfaces;
using umfg.venda.app.Models;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.UserControls
{
    /// <summary>
    /// Interação lógica para ucReceberPedido.xaml
    /// </summary>
    public partial class ucReceberPedido : UserControl
    {
        private ucReceberPedido(IObserver observer, PedidoModel pedido)
        {
            InitializeComponent();
            var comando = new ProcessarRecebimento();
            DataContext = new ReceberPedidoViewModel(this, observer, pedido, comando);
        }

        private void BorderValidade_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            PopupCalendario.IsOpen = !PopupCalendario.IsOpen;
        }

        private void CalendarioValidade_DisplayModeChanged(object sender, CalendarModeChangedEventArgs e)
        {
            if (sender is Calendar cal && cal.DisplayMode == CalendarMode.Month)
            {
                cal.SelectedDate = cal.DisplayDate;
                cal.DisplayMode = CalendarMode.Year;

                PopupCalendario.IsOpen = false;

                Keyboard.ClearFocus();
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        internal static void Exibir(IObserver observer, PedidoModel pedido)
        {
            (new ucReceberPedido(observer, pedido).DataContext as ReceberPedidoViewModel).Notify();
        }
    }
}
