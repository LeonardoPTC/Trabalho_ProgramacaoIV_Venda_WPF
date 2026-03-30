using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using umfg.venda.app.Abstracts;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.Commands
{
    internal sealed class ProcessarRecebimento : AbstractCommand
    {
        public override void Execute(object? parameter)
        {
            var vm = parameter as ReceberPedidoViewModel;
            if (vm == null) return;

            var erros = new List<string>();

            if (string.IsNullOrWhiteSpace(vm.TipoCartao) || vm.TipoCartao == "Selecione um Cartão")
                erros.Add("Selecione o tipo de cartão!");

            if (string.IsNullOrWhiteSpace(vm.NomeCartao))
                erros.Add("Nome do cartão não pode ser vazio!");

            if (vm.NumeroCartao <= 0)
                erros.Add("Número do cartão é obrigatório!");
            else if (!validarCartao(vm.NumeroCartao.ToString()))
                erros.Add("Número de cartão inválido!");

            if (!validarDataValidadeCartao(vm.DataValidade))
                erros.Add("Data de validade do cartão é inválida ou está vencida!");

            if (vm.CVV < 100 || vm.CVV > 999 || vm.CVV == null)
                erros.Add("Número CVV Inválido!");

            if (erros.Any())
            {
                MessageBox.Show(string.Join("\n", erros), "Erros de validação", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show("Pagamento recebido com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
            vm.MainWindow.Update(null);
        }

        private bool validarCartao(string cartao)
        {
            if (string.IsNullOrWhiteSpace(cartao)) return false;
            int soma = 0;
            bool alternar = false;
            for (int i = cartao.Length - 1; i >= 0; i--)
            {
                if (!char.IsDigit(cartao[i])) return false;
                int n = int.Parse(cartao[i].ToString());
                if (alternar)
                {
                    n *= 2;
                    if (n > 9) n -= 9;
                }
                soma += n;
                alternar = !alternar;
            }
            return (soma % 10 == 0);
        }

        private bool validarDataValidadeCartao(DateTime? dataValidade)
        {
            if (!dataValidade.HasValue) return false;
            var hoje = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var validade = new DateTime(dataValidade.Value.Year, dataValidade.Value.Month, 1);
            return validade >= hoje;
        }
    }
}