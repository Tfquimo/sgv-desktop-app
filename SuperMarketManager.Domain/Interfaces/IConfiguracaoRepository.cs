namespace SuperMarketManager.Domain.Interfaces
{
    public interface IConfiguracaoRepository
    {
        string? ObterValor(string chave);
        void SalvarValor(string chave, string valor);
    }
}
