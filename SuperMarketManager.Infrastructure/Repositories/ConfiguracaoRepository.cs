using Dapper;
using SuperMarketManager.Domain.Interfaces;
using SuperMarketManager.Infrastructure.Data;

namespace SuperMarketManager.Infrastructure.Repositories
{
    public class ConfiguracaoRepository : IConfiguracaoRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ConfiguracaoRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public string? ObterValor(string chave)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "SELECT Valor FROM Configuracoes WHERE Chave = @Chave LIMIT 1";
            return connection.QueryFirstOrDefault<string>(sql, new { Chave = chave });
        }

        public void SalvarValor(string chave, string valor)
        {
            using var connection = _connectionFactory.CreateConnection();
            string updateSql = "UPDATE Configuracoes SET Valor = @Valor WHERE Chave = @Chave";
            int rowsAffected = connection.Execute(updateSql, new { Valor = valor, Chave = chave });

            if (rowsAffected == 0)
            {
                string insertSql = "INSERT INTO Configuracoes (Chave, Valor) VALUES (@Chave, @Valor)";
                connection.Execute(insertSql, new { Chave = chave, Valor = valor });
            }
        }
    }
}
