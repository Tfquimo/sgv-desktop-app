using System;
using System.Collections.Generic;

namespace SuperMarketManager.Domain.Entities
{
    public class DashboardDTO
    {
        public double VendasHoje { get; set; }
        public double VendasMes { get; set; }
        public double LucroHoje { get; set; }
        public double LucroMes { get; set; }
        public int TotalProdutos { get; set; }
        public int ProdutosStockBaixo { get; set; }
        
        public List<Venda> UltimasVendas { get; set; }
        public List<dynamic> TopProdutos { get; set; }
        public List<dynamic> VendasSemanais { get; set; }

        public DashboardDTO()
        {
            UltimasVendas = new List<Venda>();
            TopProdutos = new List<dynamic>();
            VendasSemanais = new List<dynamic>();
        }
    }
}
