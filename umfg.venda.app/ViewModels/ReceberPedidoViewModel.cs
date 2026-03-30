using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using umfg.venda.app.Abstracts;
using umfg.venda.app.Commands;
using umfg.venda.app.Interfaces;
using umfg.venda.app.Models;

namespace umfg.venda.app.ViewModels
{
    internal sealed class ReceberPedidoViewModel : AbstractViewModel
    {
        private PedidoModel _pedido = new();
        private long? _numeroCartao = null;
        private int? _cvv = null;
        private DateTime? _dataValidade = null;
        private string _nomeCartao = string.Empty;
        public ProcessarRecebimento Recebimento { get; private set; }
        private string _tipoCartao;

        public string TipoCartao
        {
            get => _tipoCartao;
            set => SetField(ref _tipoCartao, value);
        }

        public long? NumeroCartao 
        {
            get => _numeroCartao;
            set => SetField(ref _numeroCartao, value);
        }

        public int? CVV
        {
            get => _cvv;
            set => SetField(ref _cvv, value);
        }

        public DateTime? DataValidade
        {
            get => _dataValidade;
            set => SetField(ref _dataValidade, value);
        }

        public string NomeCartao
        {
            get => _nomeCartao;
            set => SetField(ref _nomeCartao, value);
        }

        public PedidoModel Pedido
        {
            get => _pedido;
            set => SetField(ref _pedido, value);
        }

        public ReceberPedidoViewModel(UserControl userControl, IObserver observer, PedidoModel pedido, ProcessarRecebimento recebimento) 
            : base("Receber Pedido")
        {
            UserControl = userControl ?? throw new ArgumentNullException(nameof(userControl));
            MainWindow = observer ?? throw new ArgumentNullException(nameof(observer));
            Pedido = pedido ?? throw new ArgumentNullException(nameof(pedido));
            Recebimento = recebimento ?? throw new ArgumentNullException(nameof(recebimento));
            Add(observer);
        }
    }
}
