namespace SuperMarketManager.Domain.Entities
{
    public class Produto
    {
        public int Id { get; set; }
        public string CodigoInterno { get; set; }
        public string CodigoBarras { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public int? CategoriaId { get; set; }
        public string UnidadeMedida { get; set; }
        public decimal PrecoCompra { get; set; }
        public decimal PrecoVenda { get; set; }
        public decimal QuantidadeEstoque { get; set; }
        public decimal EstoqueMinimo { get; set; }
        public bool Ativo { get; set; }
        public byte[]? ImagemData { get; set; }

        public Produto() 
        { 
            Nome = string.Empty; 
            CodigoInterno = string.Empty;
            CodigoBarras = string.Empty;
            Descricao = string.Empty;
            UnidadeMedida = "UN"; 
            Ativo = true; 
        }
    }
}
