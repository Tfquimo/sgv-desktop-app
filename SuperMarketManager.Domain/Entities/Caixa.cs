using System;

namespace SuperMarketManager.Domain.Entities
{
    public class Caixa
    {
        public int Id { get; set; }
        public int UsuarioId { get; set; }
        public string StatusFluxo { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime? DataFechamento { get; set; }
        public double ValorInicial { get; set; }
        public double ValorFinalInformado { get; set; }
        public double ValorFinalCalculado { get; set; }
        public double Diferenca { get; set; }
        public string Observacoes { get; set; }

        public Caixa()
        {
            StatusFluxo = "ABERTO";
            DataAbertura = DateTime.Now;
            Observacoes = "";
        }
    }
}
