using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;
using SuperMarketManager.Infrastructure.Data;

namespace SuperMarketManager.Infrastructure.Repositories
{
    public class VendaRepository : IVendaRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public VendaRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public int SalvarVenda(Venda venda)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"INSERT INTO Vendas (CaixaId, UsuarioId, TotalLiquido, ValorRecebido, Troco, FormaPagamento, Status) 
                           VALUES (@CaixaId, @UsuarioId, @TotalLiquido, @ValorRecebido, @Troco, @FormaPagamento, @Status);
                           SELECT last_insert_rowid();";
            return connection.ExecuteScalar<int>(sql, venda);
        }

        public void AdicionarItemVenda(ItemVenda item)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"INSERT INTO ItensVenda (VendaId, ProdutoId, ProdutoNome, Quantidade, PrecoUnitario, Subtotal) 
                           VALUES (@VendaId, @ProdutoId, @ProdutoNome, @Quantidade, @PrecoUnitario, @Subtotal)";
            connection.Execute(sql, item);
        }

        public IEnumerable<Venda> ObterVendasPorCaixa(int caixaId)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "SELECT * FROM Vendas WHERE CaixaId = @CaixaId ORDER BY DataHora DESC";
            return connection.Query<Venda>(sql, new { CaixaId = caixaId });
        }

        public IEnumerable<Venda> ObterTodasVendas(int limite = 100)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "SELECT * FROM Vendas ORDER BY DataHora DESC LIMIT @Limite";
            return connection.Query<Venda>(sql, new { Limite = limite });
        }

        public double ObterTotalVendasPeriodo(DateTime inicio, DateTime fim)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "SELECT SUM(TotalLiquido) FROM Vendas WHERE DataHora BETWEEN @Inicio AND @Fim";
            return connection.ExecuteScalar<double>(sql, new { Inicio = inicio, Fim = fim });
        }

        public IEnumerable<Venda> ObterVendasPeriodo(DateTime inicio, DateTime fim)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "SELECT * FROM Vendas WHERE DataHora BETWEEN @Inicio AND @Fim ORDER BY DataHora DESC";
            return connection.Query<Venda>(sql, new { Inicio = inicio, Fim = fim });
        }

        public IEnumerable<dynamic> ObterTopProdutos(int topCount = 5)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"SELECT p.Nome, SUM(iv.Quantidade) as Qtde 
                           FROM ItensVenda iv 
                           JOIN Produtos p ON p.Id = iv.ProdutoId 
                           GROUP BY p.Nome 
                           ORDER BY Qtde DESC LIMIT @Top";
            return connection.Query(sql, new { Top = topCount });
        }

        public IEnumerable<dynamic> ObterVendasUltimos7Dias()
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"SELECT strftime('%Y-%m-%d', DataHora) as Data, SUM(TotalLiquido) as Total 
                           FROM Vendas 
                           WHERE DataHora >= date('now', '-7 days')
                           GROUP BY Data ORDER BY Data";
            return connection.Query(sql);
        }

        public Venda? ObterVendaPorId(int id)
        {
            using (var db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Vendas WHERE Id = @id";
                var venda = db.QueryFirstOrDefault<Venda>(sql, new { id });
                if (venda != null)
                {
                    var sqlItens = @"SELECT iv.*, COALESCE(iv.ProdutoNome, p.Nome) AS ProdutoNome 
                                     FROM ItensVenda iv 
                                     LEFT JOIN Produtos p ON iv.ProdutoId = p.Id 
                                     WHERE iv.VendaId = @id";
                    venda.Itens = db.Query<ItemVenda>(sqlItens, new { id }).ToList();
                }
                return venda;
            }
        }

        public Venda? ObterUltimaVenda(int? usuarioId = null)
        {
            using (var db = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT * FROM Vendas WHERE Status = 'FINALIZADA'";
                if (usuarioId.HasValue) sql += " AND UsuarioId = @usuarioId";
                sql += " ORDER BY DataHora DESC LIMIT 1";

                var venda = db.QueryFirstOrDefault<Venda>(sql, new { usuarioId });
                if (venda != null)
                {
                    var sqlItens = @"SELECT iv.*, COALESCE(iv.ProdutoNome, p.Nome) AS ProdutoNome 
                                     FROM ItensVenda iv 
                                     LEFT JOIN Produtos p ON iv.ProdutoId = p.Id 
                                     WHERE iv.VendaId = @id";
                    venda.Itens = db.Query<ItemVenda>(sqlItens, new { id = venda.Id }).ToList();
                }
                return venda;
            }
        }

        public int SalvarVendaSuspensa(Venda venda)
        {
            using (var db = _connectionFactory.CreateConnection())
            {
                venda.Status = "SUSPENSA";
                var sql = @"INSERT INTO Vendas (CaixaId, UsuarioId, DataHora, TotalBruto, Desconto, TotalLiquido, ValorRecebido, Troco, FormaPagamento, Status) 
                            VALUES (@CaixaId, @UsuarioId, @DataHora, @TotalBruto, @Desconto, @TotalLiquido, 0, 0, 'SUSPENSA', 'SUSPENSA');
                            SELECT last_insert_rowid();";
                int id = db.ExecuteScalar<int>(sql, venda);
                
                foreach (var item in venda.Itens)
                {
                    item.VendaId = id;
                    db.Execute("INSERT INTO ItensVenda (VendaId, ProdutoId, ProdutoNome, Quantidade, PrecoUnitario, Subtotal) VALUES (@VendaId, @ProdutoId, @ProdutoNome, @Quantidade, @PrecoUnitario, @Subtotal)", item);
                }
                return id;
            }
        }

        public IEnumerable<Venda> ObterVendasSuspensas()
        {
            using (var db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Vendas WHERE Status = 'SUSPENSA' ORDER BY DataHora DESC";
                var vendas = db.Query<Venda>(sql).ToList();
                foreach (var v in vendas)
                {
                    v.Itens = db.Query<ItemVenda>(@"SELECT iv.*, COALESCE(iv.ProdutoNome, p.Nome) AS ProdutoNome
                                                  FROM ItensVenda iv
                                                  LEFT JOIN Produtos p ON iv.ProdutoId = p.Id
                                                  WHERE iv.VendaId = @id", new { id = v.Id }).ToList();
                }
                return vendas;
            }
        }

        public double ObterLucroPeriodo(DateTime inicio, DateTime fim)
        {
            using (var db = _connectionFactory.CreateConnection())
            {
                var sql = @"SELECT SUM(iv.Subtotal - (p.PrecoCompra * iv.Quantidade)) 
                            FROM ItensVenda iv 
                            JOIN Vendas v ON v.Id = iv.VendaId 
                            JOIN Produtos p ON p.Id = iv.ProdutoId 
                            WHERE v.DataHora >= @inicio AND v.DataHora <= @fim AND v.Status = 'FINALIZADA'";
                var res = db.ExecuteScalar(sql, new { inicio, fim });
                return res != null && res != DBNull.Value ? Convert.ToDouble(res) : 0;
            }
        }

        public void RemoverVenda(int vendaId)
        {
            using (var db = _connectionFactory.CreateConnection())
            {
                db.Execute("DELETE FROM ItensVenda WHERE VendaId = @vendaId", new { vendaId });
                db.Execute("DELETE FROM Vendas WHERE Id = @vendaId", new { vendaId });
            }
        }
    }

    public class CaixaRepository : ICaixaRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public CaixaRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public int AbrirCaixa(int usuarioId, double valorInicial)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"INSERT INTO Caixas (UsuarioId, StatusFluxo, ValorInicial, DataAbertura, IsSynced) 
                           VALUES (@UsuarioId, 'ABERTO', @ValorInicial, CURRENT_TIMESTAMP, 0);
                           SELECT last_insert_rowid();";
            return connection.ExecuteScalar<int>(sql, new { UsuarioId = usuarioId, ValorInicial = valorInicial });
        }

        public void FecharCaixa(int caixaId, double valorFinalInformado, double valorFinalCalculado, string? observacoes)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"UPDATE Caixas SET 
                           StatusFluxo = 'FECHADO', 
                           DataFechamento = CURRENT_TIMESTAMP, 
                           ValorFinalInformado = @ValorFinalInformado, 
                           ValorFinalCalculado = @ValorFinalCalculado, 
                           Diferenca = @Diferenca,
                           Observacoes = @Observacoes,
                           IsSynced = 0
                           WHERE Id = @Id";
            connection.Execute(sql, new { 
                Id = caixaId, 
                ValorFinalInformado = valorFinalInformado, 
                ValorFinalCalculado = valorFinalCalculado, 
                Diferenca = valorFinalInformado - valorFinalCalculado,
                Observacoes = observacoes 
            });
        }

        public Caixa? ObterCaixaAberto(int usuarioId)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "SELECT * FROM Caixas WHERE UsuarioId = @UsuarioId AND StatusFluxo = 'ABERTO' ORDER BY DataAbertura DESC LIMIT 1";
            return connection.QueryFirstOrDefault<Caixa>(sql, new { UsuarioId = usuarioId });
        }

        public Caixa? ObterCaixaPorId(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "SELECT * FROM Caixas WHERE Id = @Id";
            return connection.QueryFirstOrDefault<Caixa>(sql, new { Id = id });
        }

        public IEnumerable<MovimentoResumo> ObterResumoPorCaixa(int caixaId)
        {
            using (var db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT FormaPagamento, SUM(TotalLiquido) as Total FROM Vendas WHERE CaixaId = @caixaId AND Status = 'FINALIZADA' GROUP BY FormaPagamento";
                return db.Query<MovimentoResumo>(sql, new { caixaId });
            }
        }

        public void RegistrarMovimento(MovimentoCaixa movimento)
        {
            using (var db = _connectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO MovimentosCaixa (CaixaId, DataHora, TipoMovimento, Descricao, Valor, VendaId) VALUES (@CaixaId, @DataHora, @TipoMovimento, @Descricao, @Valor, @VendaId)";
                db.Execute(sql, movimento);
            }
        }

        public IEnumerable<MovimentoCaixa> ObterMovimentos(int caixaId)
        {
            using (var db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM MovimentosCaixa WHERE CaixaId = @caixaId ORDER BY DataHora DESC";
                return db.Query<MovimentoCaixa>(sql, new { caixaId });
            }
        }
    }
}
