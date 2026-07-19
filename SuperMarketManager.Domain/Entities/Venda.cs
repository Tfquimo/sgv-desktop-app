using System;
using System.Collections.Generic;

namespace SuperMarketManager.Domain.Entities
{
    public class Venda
    {
        public int Id { get; set; }
        public int CaixaId { get; set; }
        public int UsuarioId { get; set; }
        public DateTime DataHora { get; set; }
        public decimal TotalBruto { get; set; }
        public decimal Desconto { get; set; }
        public decimal TotalLiquido { get; set; }
        public decimal ValorRecebido { get; set; }
        public decimal Troco { get; set; }
        public string FormaPagamento { get; set; }
        public string Status { get; set; }
        public List<ItemVenda> Itens { get; set; }

        public Venda()
        {
            DataHora = DateTime.Now;
            FormaPagamento = "";
            Status = "FINALIZADA";
            Itens = new List<ItemVenda>();
        }
    }

    public class ItemVenda
    {
        public int Id { get; set; }
        public int VendaId { get; set; }
        public int ProdutoId { get; set; }
        public string ProdutoNome { get; set; }
        public decimal Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal { get; set; }

        public ItemVenda()
        {
            ProdutoNome = "";
        }
    }
}
