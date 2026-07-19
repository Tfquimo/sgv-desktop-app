using Dapper;
using System.Collections.Generic;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;
using SuperMarketManager.Infrastructure.Data;

namespace SuperMarketManager.Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public UsuarioRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public Usuario? ObterPorUsername(string username)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT * FROM Usuarios WHERE Username = @Username AND Ativo = 1 LIMIT 1";
                return connection.QueryFirstOrDefault<Usuario>(sql, new { Username = username });
            }
        }

        public void AtualizarSenha(int usuarioId, string novaSenhaHash)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "UPDATE Usuarios SET SenhaHash = @NovaSenhaHash WHERE Id = @Id";
                connection.Execute(sql, new { NovaSenhaHash = novaSenhaHash, Id = usuarioId });
            }
        }

        public void Adicionar(Usuario usuario)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "INSERT INTO Usuarios (Username, SenhaHash, NomeCompleto, PerfilId, Ativo) VALUES (@Username, @SenhaHash, @NomeCompleto, @PerfilId, @Ativo)";
                connection.Execute(sql, usuario);
            }
        }

        public void Atualizar(Usuario usuario)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "UPDATE Usuarios SET Username = @Username, NomeCompleto = @NomeCompleto, PerfilId = @PerfilId, Ativo = @Ativo WHERE Id = @Id";
                connection.Execute(sql, usuario);
            }
        }

        public void Remover(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "UPDATE Usuarios SET Ativo = 0 WHERE Id = @Id";
                connection.Execute(sql, new { Id = id });
            }
        }

        public IEnumerable<Usuario> ObterPorPerfil(int perfilId)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT * FROM Usuarios WHERE PerfilId = @PerfilId AND Ativo = 1";
                return connection.Query<Usuario>(sql, new { PerfilId = perfilId });
            }
        }

        public IEnumerable<Usuario> ObterTodos()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT * FROM Usuarios WHERE Ativo = 1";
                return connection.Query<Usuario>(sql);
            }
        }
    }
}