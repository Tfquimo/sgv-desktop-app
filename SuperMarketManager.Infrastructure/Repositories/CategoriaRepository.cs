using Dapper;
using System.Collections.Generic;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;
using SuperMarketManager.Infrastructure.Data;

namespace SuperMarketManager.Infrastructure.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public CategoriaRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public IEnumerable<Categoria> ObterTodasAtivas()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT * FROM Categorias WHERE Ativo = 1 ORDER BY Nome";
                return connection.Query<Categoria>(sql);
            }
        }

        public Categoria? ObterPorId(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT * FROM Categorias WHERE Id = @Id AND Ativo = 1 LIMIT 1";
                return connection.QueryFirstOrDefault<Categoria>(sql, new { Id = id });
            }
        }

        public void Adicionar(Categoria categoria)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "INSERT INTO Categorias (Nome, Ativo) VALUES (@Nome, @Ativo)";
                connection.Execute(sql, categoria);
            }
        }

        public void Atualizar(Categoria categoria)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "UPDATE Categorias SET Nome = @Nome, Ativo = @Ativo WHERE Id = @Id";
                connection.Execute(sql, categoria);
            }
        }

        public void Remover(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // Soft delete: desativar em vez de apagar
                connection.Execute("UPDATE Categorias SET Ativo = 0 WHERE Id = @Id", new { Id = id });
            }
        }
    }
}
