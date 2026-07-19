using Dapper;
using System.Collections.Generic;
using System.Linq;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;
using SuperMarketManager.Infrastructure.Data;

namespace SuperMarketManager.Infrastructure.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ProdutoRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public Produto? ObterPorCodigoBarras(string codigoBarras)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT * FROM Produtos WHERE CodigoBarras = @CodigoBarras AND Ativo = 1 LIMIT 1";
                return connection.QueryFirstOrDefault<Produto>(sql, new { CodigoBarras = codigoBarras });
            }
        }

        public Produto? ObterPorId(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT * FROM Produtos WHERE Id = @Id AND Ativo = 1 LIMIT 1";
                return connection.QueryFirstOrDefault<Produto>(sql, new { Id = id });
            }
        }

        public IEnumerable<Produto> ObterTodosAtivos()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT * FROM Produtos WHERE Ativo = 1 ORDER BY Nome";
                return connection.Query<Produto>(sql);
            }
        }

        public IEnumerable<Produto> BuscarPorNome(string termo)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT * FROM Produtos WHERE Nome LIKE @Termo AND Ativo = 1 ORDER BY Nome";
                return connection.Query<Produto>(sql, new { Termo = "%" + termo + "%" });
            }
        }

        public void Adicionar(Produto produto)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = @"INSERT INTO Produtos (CodigoInterno, CodigoBarras, Nome, Descricao, CategoriaId, UnidadeMedida, PrecoCompra, PrecoVenda, QuantidadeEstoque, EstoqueMinimo, Ativo, ImagemData, IsSynced) 
                               VALUES (@CodigoInterno, @CodigoBarras, @Nome, @Descricao, @CategoriaId, @UnidadeMedida, @PrecoCompra, @PrecoVenda, @QuantidadeEstoque, @EstoqueMinimo, @Ativo, @ImagemData, 0)";
                connection.Execute(sql, produto);
            }
        }

        public void Atualizar(Produto produto)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = @"UPDATE Produtos SET 
                                CodigoInterno = @CodigoInterno, 
                                CodigoBarras = @CodigoBarras, 
                                Nome = @Nome, 
                                Descricao = @Descricao, 
                                CategoriaId = @CategoriaId,
                                UnidadeMedida = @UnidadeMedida, 
                                PrecoCompra = @PrecoCompra, 
                                PrecoVenda = @PrecoVenda, 
                                QuantidadeEstoque = @QuantidadeEstoque, 
                                EstoqueMinimo = @EstoqueMinimo, 
                                Ativo = @Ativo,
                                ImagemData = @ImagemData,
                                IsSynced = 0
                               WHERE Id = @Id";
                connection.Execute(sql, produto);
            }
        }

        public void Remover(int id)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "UPDATE Produtos SET Ativo = 0 WHERE Id = @Id";
                connection.Execute(sql, new { Id = id });
            }
        }

        public void AtualizarEstoque(int produtoId, decimal novaQuantidade)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                // IsSynced = 0 garante que o SyncService irá enviar a nova quantidade para a nuvem
                string sql = "UPDATE Produtos SET QuantidadeEstoque = @NovaQuantidade, IsSynced = 0 WHERE Id = @Id";
                connection.Execute(sql, new { NovaQuantidade = novaQuantidade, Id = produtoId });
            }
        }

        public Produto GarantirProdutoPlastico(decimal precoVenda = 0.50m, decimal quantidadeEstoque = 1000m)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                const string nome = "Plástico";
                var existente = connection.QueryFirstOrDefault<Produto>(
                    "SELECT * FROM Produtos WHERE Nome = @Nome COLLATE NOCASE AND Ativo = 1 LIMIT 1",
                    new { Nome = nome });

                if (existente != null)
                {
                    return existente;
                }

                var produto = new Produto
                {
                    CodigoInterno = "PLASTICO",
                    CodigoBarras = "PLASTICO-001",
                    Nome = nome,
                    Descricao = "Taxa de plástico para sacos/embalagens",
                    CategoriaId = null,
                    UnidadeMedida = "UN",
                    PrecoCompra = precoVenda,
                    PrecoVenda = precoVenda,
                    QuantidadeEstoque = quantidadeEstoque,
                    EstoqueMinimo = 0,
                    Ativo = true
                };

                connection.Execute(@"INSERT INTO Produtos (CodigoInterno, CodigoBarras, Nome, Descricao, CategoriaId, UnidadeMedida, PrecoCompra, PrecoVenda, QuantidadeEstoque, EstoqueMinimo, Ativo)
                                     VALUES (@CodigoInterno, @CodigoBarras, @Nome, @Descricao, @CategoriaId, @UnidadeMedida, @PrecoCompra, @PrecoVenda, @QuantidadeEstoque, @EstoqueMinimo, @Ativo)", produto);

                return connection.QueryFirst<Produto>("SELECT * FROM Produtos WHERE CodigoBarras = @CodigoBarras AND Ativo = 1 LIMIT 1", new { CodigoBarras = produto.CodigoBarras });
            }
        }

        public int ObterContagemTotal()
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT COUNT(*) FROM Produtos WHERE Ativo = 1";
                return connection.ExecuteScalar<int>(sql);
            }
        }

        public int ObterContagemStockBaixo(double limite)
        {
            using (var connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT COUNT(*) FROM Produtos WHERE Ativo = 1 AND QuantidadeEstoque <= @Limite";
                return connection.ExecuteScalar<int>(sql, new { Limite = limite });
            }
        }
    }
}