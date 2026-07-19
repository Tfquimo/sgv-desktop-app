using System;
using System.Collections.Generic;

namespace SuperMarketManager.Domain.Entities
{
    public class Compra
    {
        public int Id { get; set; }
        public int? FornecedorId { get; set; }
        public int UsuarioId { get; set; }
        public DateTime DataHora { get; set; }
        public string? NumeroNotaFiscal { get; set; }
        public decimal TotalCompra { get; set; }
        public string? Observacoes { get; set; }
        
        public List<ItemCompra> Itens { get; set; } = new List<ItemCompra>();
    }

    public class ItemCompra
    {
        public int Id { get; set; }
        public int CompraId { get; set; }
        public int ProdutoId { get; set; }
        public string? ProdutoNome { get; set; } // Opcional para facilitar UI
        public decimal Quantidade { get; set; }
        public decimal CustoUnitario { get; set; }
        public decimal CustoTotal { get; set; }
    }
}
