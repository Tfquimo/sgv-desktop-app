using System;
using System.Collections.Generic;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;

namespace SuperMarketManager.Application.Services
{
    public class EstoqueService
    {
        private readonly ICompraRepository _compraRepository;
        private readonly IProdutoRepository _produtoRepository;

        public EstoqueService(ICompraRepository compraRepository, IProdutoRepository produtoRepository)
        {
            _compraRepository = compraRepository;
            _produtoRepository = produtoRepository;
        }

        public void RegistrarEntrada(Compra compra)
        {
            if (compra.Itens == null || compra.Itens.Count == 0) return;

            _compraRepository.RegistrarCompra(compra);
            
            foreach (var item in compra.Itens)
            {
                var p = _produtoRepository.ObterPorId(item.ProdutoId);
                if (p != null)
                {
                    p.QuantidadeEstoque += item.Quantidade;
                    p.PrecoCompra = item.CustoUnitario;
                    _produtoRepository.Atualizar(p);
                }
            }
        }

        public IEnumerable<Produto> ObterProdutosEmAlerta()
        {
            var todos = _produtoRepository.ObterTodosAtivos();
            List<Produto> alerta = new List<Produto>();
            foreach (var p in todos)
            {
                if (p.QuantidadeEstoque <= p.EstoqueMinimo) alerta.Add(p);
            }
            return alerta;
        }
    }
}
