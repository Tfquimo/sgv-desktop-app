using System;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;
using SuperMarketManager.Infrastructure.Data;

namespace SuperMarketManager.Infrastructure.Repositories
{
    public class CompraRepository : ICompraRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public CompraRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public int RegistrarCompra(Compra compra)
        {
            using (var db = _connectionFactory.CreateConnection())
            {
                var sql = @"INSERT INTO Compras (FornecedorId, UsuarioId, DataHora, NumeroNotaFiscal, TotalCompra, Observacoes) 
                            VALUES (@FornecedorId, @UsuarioId, @DataHora, @NumeroNotaFiscal, @TotalCompra, @Observacoes);
                            SELECT last_insert_rowid();";
                int id = db.ExecuteScalar<int>(sql, compra);
                
                foreach (var item in compra.Itens)
                {
                    item.CompraId = id;
                    db.Execute("INSERT INTO ItensCompra (CompraId, ProdutoId, Quantidade, CustoUnitario, CustoTotal) VALUES (@CompraId, @ProdutoId, @Quantidade, @CustoUnitario, @CustoTotal)", item);
                }
                return id;
            }
        }

        public IEnumerable<Compra> ObterTodas(int limite = 100)
        {
            using (var db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Compras ORDER BY DataHora DESC LIMIT @limite";
                return db.Query<Compra>(sql, new { limite });
            }
        }

        public Compra? ObterPorId(int id)
        {
            using (var db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Compras WHERE Id = @id";
                var compra = db.QueryFirstOrDefault<Compra>(sql, new { id });
                if (compra != null)
                {
                    compra.Itens = ObterItens(id).ToList();
                }
                return compra;
            }
        }

        public IEnumerable<ItemCompra> ObterItens(int compraId)
        {
            using (var db = _connectionFactory.CreateConnection())
            {
                var sql = @"SELECT ic.*, p.Nome as ProdutoNome 
                            FROM ItensCompra ic 
                            JOIN Produtos p ON p.Id = ic.ProdutoId 
                            WHERE ic.CompraId = @compraId";
                return db.Query<ItemCompra>(sql, new { compraId });
            }
        }
    }
}
