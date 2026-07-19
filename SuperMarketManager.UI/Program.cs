using System;
using System.Windows.Forms;
using System.Linq;
using SuperMarketManager.UI.Forms;
using SuperMarketManager.Infrastructure.Data;
using SuperMarketManager.Infrastructure.Repositories;
using SuperMarketManager.Application.Services;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Infrastructure.Sync;
using System.Threading;
using System.Threading.Tasks;

namespace SuperMarketManager.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            
            // "Poor Man's DI" - Inicializando as fundações do Banco
            DbConnectionFactory dbFactory;
            try
            {
                dbFactory = new DbConnectionFactory();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro crítico ao inicializar a base de dados. Por favor verifique as permissões de acesso.\n\nDetalhes:\n{ex.Message}", "Erro Fatal - ECVendas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(1);
                return;
            }
            
            var authRepository = new UsuarioRepository(dbFactory);
            var authService = new AuthService(authRepository);

            var produtoRepository = new ProdutoRepository(dbFactory);
            var vendaRepository = new VendaRepository(dbFactory);
            var vendaService = new VendaService(produtoRepository, vendaRepository);

            var caixaRepository = new CaixaRepository(dbFactory);
            var caixaService = new CaixaService(caixaRepository, vendaRepository);

            var configRepository = new ConfiguracaoRepository(dbFactory);
            var configService = new ConfiguracaoService(configRepository);

            var empresaRepository = new EmpresaRepository(dbFactory);
            var empresaService = new EmpresaService(empresaRepository);

            var compraRepository = new CompraRepository(dbFactory);
            var estoqueService = new EstoqueService(compraRepository, produtoRepository);

            var categoriaRepository = new CategoriaRepository(dbFactory);

            // --- SEED DE PRODUTOS DE TESTE ---
            if (produtoRepository.ObterTodosAtivos().Count() == 0)
            {
                // ... (existing seed)
            }

            // Inicia o SyncService em Segundo Plano
            string dbPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ECVendas", "ecv.db");
            string connectionString = $"Data Source={dbPath};Version=3;";
            
            // GARANTE que o SQLite tem o TenantId certo para os testes
            using (var conn = new System.Data.SQLite.SQLiteConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new System.Data.SQLite.SQLiteCommand("UPDATE Configuracoes SET Valor='ELITE_COMPANY_01' WHERE Chave='TenantId'; UPDATE Configuracoes SET Valor='1' WHERE Chave='IsServer';", conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            
            // As credenciais da sua Cloud Supabase (A mesma para todas as lojas, pois o TenantId as separa)
            string supabaseUrl = "https://pivztghgpuqjydrgpogj.supabase.co";
            string supabaseKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InBpdnp0Z2hncHVxanlkcmdwb2dqIiwicm9sZSI6ImFub24iLCJpYXQiOjE3ODQyMjIzMTUsImV4cCI6MjA5OTc5ODMxNX0.x0pcZ4ohQ7-p4azIlAU58MQ1_eHCNxWRVY1BHRPnbqU";

            var syncService = new SyncService(connectionString, supabaseUrl, supabaseKey);
            var cts = new CancellationTokenSource();
            _ = Task.Run(() => syncService.StartSyncLoopAsync(cts.Token));

            // Abre a Tela de Login
            var loginForm = new FormLogin(authService, empresaService);
            var dialogResult = loginForm.ShowDialog();

            if (dialogResult == DialogResult.OK && loginForm.UsuarioAutenticado != null)
            {
                var user = loginForm.UsuarioAutenticado;
                System.Windows.Forms.Application.Run(new FormPrincipal(vendaService, vendaRepository, produtoRepository, configService, empresaService, caixaService, user, authService, estoqueService, categoriaRepository));
            }
        }
    }
}
