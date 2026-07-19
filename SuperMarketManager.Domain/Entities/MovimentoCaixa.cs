using System;

namespace SuperMarketManager.Domain.Entities
{
    public class MovimentoCaixa
    {
        public int Id { get; set; }
        public int CaixaId { get; set; }
        public DateTime DataHora { get; set; }
        public string TipoMovimento { get; set; } = string.Empty; // 'SANGRIA', 'SUPRIMENTO'
        public string Descricao { get; set; } = string.Empty;
        public double Valor { get; set; }
        public int? VendaId { get; set; }
    }
}
