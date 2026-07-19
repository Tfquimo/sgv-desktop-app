using System;
using System.Linq;
using System.Collections.Generic;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;

namespace SuperMarketManager.Application.Services
{
    public class DashboardService
    {
        private readonly IVendaRepository _vendaRepository;
        private readonly IProdutoRepository _produtoRepository;

        public DashboardService(IVendaRepository vendaRepository, IProdutoRepository produtoRepository)
        {
            _vendaRepository = vendaRepository;
            _produtoRepository = produtoRepository;
        }

        public DashboardDTO ObterDadosDashboard()
        {
            var hoje = DateTime.Today;
            var amanha = hoje.AddDays(1);
            var primeiroDiaMes = new DateTime(hoje.Year, hoje.Month, 1);

            return new DashboardDTO
            {
                VendasHoje = _vendaRepository.ObterTotalVendasPeriodo(hoje, amanha),
                LucroHoje = _vendaRepository.ObterLucroPeriodo(hoje, amanha),
                VendasMes = _vendaRepository.ObterTotalVendasPeriodo(primeiroDiaMes, amanha),
                LucroMes = _vendaRepository.ObterLucroPeriodo(primeiroDiaMes, amanha),
                TotalProdutos = _produtoRepository.ObterContagemTotal(),
                ProdutosStockBaixo = _produtoRepository.ObterContagemStockBaixo(10), // Limite de 10 unidades
                UltimasVendas = _vendaRepository.ObterTodasVendas(10).ToList(),
                TopProdutos = _vendaRepository.ObterTopProdutos(5).ToList(),
                VendasSemanais = _vendaRepository.ObterVendasUltimos7Dias().ToList()
            };
        }
    }
}
