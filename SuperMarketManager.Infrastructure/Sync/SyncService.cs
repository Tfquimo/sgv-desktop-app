using System;
using System.Data;
using System.Data.SQLite;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;
using Dapper;

namespace SuperMarketManager.Infrastructure.Sync
{
    public class SyncService
    {
        private readonly string _connectionString;
        private readonly HttpClient _httpClient;
        private readonly string _supabaseUrl;
        private readonly string _supabaseKey;
        private readonly string _logPath;
        
        public SyncService(string connectionString, string supabaseUrl, string supabaseKey)
        {
            _connectionString = connectionString;
            _supabaseUrl = supabaseUrl;
            _supabaseKey = supabaseKey;
            
            // Ficheiro de log para diagnóstico
            string logDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ECVendas");
            Directory.CreateDirectory(logDir);
            _logPath = Path.Combine(logDir, "sync.log");

            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("apikey", _supabaseKey);
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_supabaseKey}");
            _httpClient.DefaultRequestHeaders.Add("Prefer", "resolution=merge-duplicates");
        }

        private void LogSync(string message)
        {
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}";
            Console.WriteLine(line);
            try { File.AppendAllText(_logPath, line + Environment.NewLine); } catch { }
        }

        public async Task StartSyncLoopAsync(CancellationToken cancellationToken)
        {
            // Sincronização imediata ao arrancar
            try { await SyncAllAsync(); } catch (Exception ex) { LogSync($"[Sync] Falha na sincronização inicial: {ex.Message}"); }

            while (!cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
                try
                {
                    await SyncAllAsync();
                }
                catch (Exception ex)
                {
                    LogSync($"[Sync] Falha temporária (Nuvem inatingível?): {ex.Message}");
                }
            }
        }

        private async Task SyncAllAsync()
        {
            using var connection = new SQLiteConnection(_connectionString);
            await connection.OpenAsync();

            // Verifica se este computador é o servidor. Se não for, não sincroniza.
            var isServer = await connection.QueryFirstOrDefaultAsync<string>(
                "SELECT Valor FROM Configuracoes WHERE Chave = 'IsServer'");

            if (isServer != "1") return;

            var tenantId = await connection.QueryFirstOrDefaultAsync<string>(
                "SELECT Valor FROM Configuracoes WHERE Chave = 'TenantId'");

            if (string.IsNullOrEmpty(tenantId)) return;

            await SyncPendingVendasAsync(connection, tenantId);
            await SyncPendingProdutosAsync(connection, tenantId);
            await SyncPendingCaixasAsync(connection, tenantId);
        }

        // ----------------------------------------------------------------
        // SYNC: VENDAS
        // ----------------------------------------------------------------
        private async Task SyncPendingVendasAsync(SQLiteConnection connection, string tenantId)
        {
            var vendasPendentes = await connection.QueryAsync(
                "SELECT * FROM Vendas WHERE IsSynced = 0");

            foreach (var venda in vendasPendentes)
            {
                var payload = new
                {
                    tenant_id = tenantId,
                    venda_id_local = venda.Id,
                    caixa_id_local = venda.CaixaId,
                    data_hora = venda.DataHora,
                    total_liquido = venda.TotalLiquido,
                    forma_pagamento = venda.FormaPagamento,
                    status = venda.Status
                };

                var ok = await UpsertAsync("vendas_cloud", payload, "tenant_id,venda_id_local");
                if (ok)
                {
                    await connection.ExecuteAsync(
                        "UPDATE Vendas SET IsSynced = 1 WHERE Id = @Id", new { Id = venda.Id });
                    LogSync($"[Sync] Venda #{venda.Id} sincronizada.");
                }
            }
        }

        // ----------------------------------------------------------------
        // SYNC: PRODUTOS (Estoque)
        // ----------------------------------------------------------------
        private async Task SyncPendingProdutosAsync(SQLiteConnection connection, string tenantId)
        {
            // Busca todos os produtos activos para manter o estoque em dia na nuvem
            // (IsSynced = 0 significa que houve mudança desde o último sync)
            var produtosPendentes = await connection.QueryAsync(
                @"SELECT p.Id, p.Nome, p.QuantidadeEstoque, p.EstoqueMinimo, p.PrecoVenda, p.IsSynced,
                         c.Nome AS CategoriaNome
                  FROM Produtos p
                  LEFT JOIN Categorias c ON p.CategoriaId = c.Id
                  WHERE p.IsSynced = 0 AND p.Ativo = 1");

            foreach (var produto in produtosPendentes)
            {
                var payload = new
                {
                    tenant_id = tenantId,
                    produto_id_local = produto.Id,
                    nome = produto.Nome,
                    estoque_atual = produto.QuantidadeEstoque,
                    estoque_minimo = produto.EstoqueMinimo,
                    categoria = produto.CategoriaNome ?? "Sem Categoria",
                    preco_venda = produto.PrecoVenda
                };

                var ok = await UpsertAsync("produtos_cloud", payload, "tenant_id,produto_id_local");
                if (ok)
                {
                    await connection.ExecuteAsync(
                        "UPDATE Produtos SET IsSynced = 1 WHERE Id = @Id", new { Id = produto.Id });
                    LogSync($"[Sync] Produto '{produto.Nome}' sincronizado.");
                }
            }
        }

        // ----------------------------------------------------------------
        // SYNC: CAIXAS (Turnos)
        // ----------------------------------------------------------------
        private async Task SyncPendingCaixasAsync(SQLiteConnection connection, string tenantId)
        {
            var caixasPendentes = await connection.QueryAsync(
                @"SELECT c.Id, c.StatusFluxo, c.DataAbertura, c.DataFechamento,
                         c.ValorInicial, c.ValorFinalCalculado, c.IsSynced,
                         u.NomeCompleto AS UsuarioNome
                  FROM Caixas c
                  LEFT JOIN Usuarios u ON c.UsuarioId = u.Id
                  WHERE c.IsSynced = 0");

            foreach (var caixa in caixasPendentes)
            {
                var payload = new
                {
                    tenant_id = tenantId,
                    caixa_id_local = caixa.Id,
                    usuario_nome = caixa.UsuarioNome ?? "Desconhecido",
                    status_fluxo = caixa.StatusFluxo,
                    data_abertura = caixa.DataAbertura,
                    data_fechamento = caixa.DataFechamento,
                    valor_inicial = caixa.ValorInicial,
                    valor_final_calculado = caixa.ValorFinalCalculado
                };

                var ok = await UpsertAsync("caixas_cloud", payload, "tenant_id,caixa_id_local");
                if (ok)
                {
                    await connection.ExecuteAsync(
                        "UPDATE Caixas SET IsSynced = 1 WHERE Id = @Id", new { Id = caixa.Id });
                    LogSync($"[Sync] Caixa #{caixa.Id} ({caixa.StatusFluxo}) sincronizado.");
                }
            }
        }

        // ----------------------------------------------------------------
        // HELPER: Upsert genérico para o Supabase REST API
        // ----------------------------------------------------------------
        private async Task<bool> UpsertAsync(string tableName, object payload, string onConflictColumns)
        {
            try
            {
                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // POST com upsert — on_conflict diz ao Supabase quais colunas usar para detetar duplicados
                var url = $"{_supabaseUrl}/rest/v1/{tableName}?on_conflict={onConflictColumns}";
                var response = await _httpClient.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                    return true;

                var body = await response.Content.ReadAsStringAsync();
                LogSync($"[Sync] ERRO ao sincronizar '{tableName}': HTTP {(int)response.StatusCode} - {body}");
                return false;
            }
            catch (Exception ex)
            {
                LogSync($"[Sync] EXCEPÇÃO em UpsertAsync('{tableName}'): {ex.Message}");
                return false;
            }
        }
    }
}
