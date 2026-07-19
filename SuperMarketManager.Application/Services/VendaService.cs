using System;
using System.Linq;
using System.Collections.Generic;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;

namespace SuperMarketManager.Application.Services
{
    public class VendaResult
    {
        public bool Sucesso { get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public int VendaId { get; set; }
    }

    public class VendaService
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IVendaRepository _vendaRepository;

        public VendaService(IProdutoRepository produtoRepository, IVendaRepository vendaRepository)
        {
            _produtoRepository = produtoRepository;
            _vendaRepository = vendaRepository;
        }

        public VendaResult FinalizarVenda(int usuarioId, int caixaId, Dictionary<int, decimal> carrinho, string formaPagamento, decimal valorRecebido, decimal troco)
        {
            VendaResult res = new VendaResult();
            if (carrinho == null || carrinho.Count == 0) {
                res.Sucesso = false; res.Mensagem = "Carrinho vazio."; return res;
            }

            decimal totalLiquido = 0m;
            List<ItemVenda> itensParaVenda = new List<ItemVenda>();

            foreach (KeyValuePair<int, decimal> item in carrinho)
            {
                int produtoId = item.Key;
                decimal quantidadeDesejada = item.Value;
                Produto? produto = _produtoRepository.ObterPorId(produtoId);
                
                if (produto == null) {
                    res.Sucesso = false; res.Mensagem = "Produto " + produtoId + " nao encontrado."; return res;
                }
                if (produto.QuantidadeEstoque < quantidadeDesejada) {
                    res.Sucesso = false; res.Mensagem = "Estoque insuficiente para " + produto.Nome; return res;
                }

                decimal subtotal = produto.PrecoVenda * quantidadeDesejada;
                totalLiquido += subtotal;

                ItemVenda iv = new ItemVenda();
                iv.ProdutoId = produtoId;
                iv.ProdutoNome = produto.Nome;
                iv.Quantidade = quantidadeDesejada;
                iv.PrecoUnitario = produto.PrecoVenda;
                iv.Subtotal = subtotal;
                itensParaVenda.Add(iv);
            }

            Venda venda = new Venda();
            venda.CaixaId = caixaId;
            venda.UsuarioId = usuarioId;
            venda.TotalLiquido = totalLiquido;
            venda.ValorRecebido = valorRecebido;
            venda.Troco = troco;
            venda.FormaPagamento = formaPagamento;
            venda.DataHora = DateTime.Now;

            int vendaId = _vendaRepository.SalvarVenda(venda);

            foreach (ItemVenda item in itensParaVenda)
            {
                item.VendaId = vendaId;
                _vendaRepository.AdicionarItemVenda(item);
                Produto? p = _produtoRepository.ObterPorId(item.ProdutoId);
                if (p != null) {
                    _produtoRepository.AtualizarEstoque(item.ProdutoId, p.QuantidadeEstoque - item.Quantidade);
                }
            }

            res.Sucesso = true;
            res.VendaId = vendaId;
            res.Mensagem = "Venda " + vendaId + " finalizada! Total: " + totalLiquido.ToString("N2") + " MT";
            return res;
        }

        public void PausarVenda(int usuarioId, int caixaId, Dictionary<int, decimal> carrinho)
        {
            if (carrinho == null || carrinho.Count == 0) return;

            decimal total = 0m;
            List<ItemVenda> itens = new List<ItemVenda>();
            foreach(var kvp in carrinho)
            {
                var p = _produtoRepository.ObterPorId(kvp.Key);
                if (p != null)
                {
                    decimal sub = p.PrecoVenda * kvp.Value;
                    total += sub;
                    itens.Add(new ItemVenda { ProdutoId = p.Id, ProdutoNome = p.Nome, Quantidade = kvp.Value, PrecoUnitario = p.PrecoVenda, Subtotal = sub });
                }
            }

            Venda venda = new Venda {
                CaixaId = caixaId,
                UsuarioId = usuarioId,
                DataHora = DateTime.Now,
                TotalLiquido = total,
                Status = "SUSPENSA",
                Itens = itens
            };
            _vendaRepository.SalvarVendaSuspensa(venda);
        }

        public IEnumerable<Venda> ObterVendasPausadas()
        {
            return _vendaRepository.ObterVendasSuspensas();
        }

        public void ExcluirVendaPausada(int vendaId)
        {
            _vendaRepository.RemoverVenda(vendaId);
        }
    }
}
