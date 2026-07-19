using System;
using System.Collections.Generic;
using SuperMarketManager.Domain.Entities;

namespace SuperMarketManager.Domain.Interfaces
{
    public interface ICaixaRepository
    {
        int AbrirCaixa(int usuarioId, double valorInicial);
        void FecharCaixa(int caixaId, double valorFinalInformado, double valorFinalCalculado, string? observacoes);
        Caixa? ObterCaixaAberto(int usuarioId);
        Caixa? ObterCaixaPorId(int id);
        IEnumerable<MovimentoResumo> ObterResumoPorCaixa(int caixaId);
        void RegistrarMovimento(MovimentoCaixa movimento);
        IEnumerable<MovimentoCaixa> ObterMovimentos(int caixaId);
    }

    public interface IVendaRepository
    {
        int SalvarVenda(Venda venda);
        void AdicionarItemVenda(ItemVenda item);
        IEnumerable<Venda> ObterVendasPorCaixa(int caixaId);
        IEnumerable<Venda> ObterTodasVendas(int limite = 100);
        double ObterTotalVendasPeriodo(DateTime inicio, DateTime fim);
        IEnumerable<Venda> ObterVendasPeriodo(DateTime inicio, DateTime fim);
        IEnumerable<dynamic> ObterTopProdutos(int topCount = 5);
        IEnumerable<dynamic> ObterVendasUltimos7Dias();
        Venda? ObterVendaPorId(int id);
        Venda? ObterUltimaVenda(int? usuarioId = null);
        double ObterLucroPeriodo(DateTime inicio, DateTime fim);
        int SalvarVendaSuspensa(Venda venda);
        IEnumerable<Venda> ObterVendasSuspensas();
        void RemoverVenda(int vendaId);
    }

    public class MovimentoResumo
    {
        public string FormaPagamento { get; set; } = string.Empty;
        public double Total { get; set; }
    }
}
