using System.Data;
using System.Data.SQLite;
using System.IO;
using Dapper;

namespace SuperMarketManager.Infrastructure.Data
{
    /// <summary>
    /// Fábrica de conexões ao banco de dados.
    /// MODO ATUAL: SQLite local (modo desenvolvimento / loja sem servidor).
    /// MODO FUTURO: Quando o servidor PostgreSQL estiver montado na loja,
    /// basta definir a variável de ambiente SGV_USE_POSTGRES=1 e SGV_DB_CONNECTION.
    /// </summary>
    public class DbConnectionFactory
    {
        private readonly string _dbPath;
        private readonly string _connectionString;

        public DbConnectionFactory()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appFolder = Path.Combine(appDataPath, "ECVendas");

            if (!Directory.Exists(appFolder))
                Directory.CreateDirectory(appFolder);

            _dbPath = Path.Combine(appFolder, "ecv.db");
            _connectionString = $"Data Source={_dbPath};Version=3;";
            EnsureDatabaseSchema();
        }

        private void EnsureDatabaseSchema()
        {
            // Garante que o ficheiro da base de dados existe (cria vazio se necessário)
            if (!File.Exists(_dbPath))
                SQLiteConnection.CreateFile(_dbPath);

            string? scriptPath = FindSchemaFile("database_schema.sql");
            if (scriptPath == null) return;

            using var connection = new SQLiteConnection(_connectionString);
            connection.Open();

            // Só aplica o schema se a tabela principal ainda não existir
            var tableExists = connection.ExecuteScalar<int>(
                "SELECT count(*) FROM sqlite_master WHERE type='table' AND name='Usuarios';");

            if (tableExists == 0)
            {
                string scriptContent = File.ReadAllText(scriptPath);
                using var command = new SQLiteCommand(scriptContent, connection);
                command.ExecuteNonQuery();
            }
            else
            {
                // Migrações incrementais
                ApplyMigrationIfMissing(connection, "Produtos", "ImagemData",
                    "ALTER TABLE Produtos ADD COLUMN ImagemData BLOB;");

                ApplyMigrationIfMissing(connection, "Produtos", "CategoriaId",
                    "ALTER TABLE Produtos ADD COLUMN CategoriaId INTEGER;");

                ApplyMigrationIfMissing(connection, "ItensVenda", "ProdutoNome",
                    "ALTER TABLE ItensVenda ADD COLUMN ProdutoNome TEXT;");

                // IsSynced (Coluna adicionada para sincronização com a nuvem)
                ApplyMigrationIfMissing(connection, "Vendas", "IsSynced",
                    "ALTER TABLE Vendas ADD COLUMN IsSynced INTEGER NOT NULL DEFAULT 0;");

                ApplyMigrationIfMissing(connection, "Produtos", "IsSynced",
                    "ALTER TABLE Produtos ADD COLUMN IsSynced INTEGER NOT NULL DEFAULT 0;");

                ApplyMigrationIfMissing(connection, "Caixas", "IsSynced",
                    "ALTER TABLE Caixas ADD COLUMN IsSynced INTEGER NOT NULL DEFAULT 0;");

                // TenantId nas configurações
                var hasTenant = connection.ExecuteScalar<int>(
                    "SELECT count(*) FROM Configuracoes WHERE Chave='TenantId';");
                if (hasTenant == 0)
                    connection.Execute("INSERT INTO Configuracoes (Chave, Valor) VALUES ('TenantId', 'ELITE_COMPANY_01');");

                // IsServer nas configurações
                var hasIsServer = connection.ExecuteScalar<int>(
                    "SELECT count(*) FROM Configuracoes WHERE Chave='IsServer';");
                if (hasIsServer == 0)
                    connection.Execute("INSERT INTO Configuracoes (Chave, Valor) VALUES ('IsServer', '1');");

                // Criar tabela Categorias se não existir
                EnsureTable(connection, "Categorias",
                    "CREATE TABLE Categorias (Id INTEGER PRIMARY KEY AUTOINCREMENT, Nome TEXT NOT NULL UNIQUE, Descricao TEXT, Ativo INTEGER NOT NULL DEFAULT 1);");

                // Criar tabela Empresas se não existir
                EnsureTable(connection, "Empresas", @"
                    CREATE TABLE IF NOT EXISTS Empresas (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        IsMatriz INTEGER NOT NULL DEFAULT 0,
                        Nome VARCHAR(150) NOT NULL,
                        NomeComercial VARCHAR(150),
                        LogoImagePath TEXT,
                        Slogan VARCHAR(255),
                        NUIT VARCHAR(20),
                        RegistroComercial VARCHAR(50),
                        RegimeFiscal VARCHAR(50),
                        PercentagemIVA REAL DEFAULT 16.0,
                        TelefonePrincipal VARCHAR(20),
                        TelefoneSecundario VARCHAR(20),
                        WhatsApp VARCHAR(20),
                        Email VARCHAR(100),
                        Website VARCHAR(100),
                        Pais VARCHAR(50) DEFAULT 'Moçambique',
                        Provincia VARCHAR(50),
                        Cidade VARCHAR(50),
                        Bairro VARCHAR(50),
                        AvenidaRua VARCHAR(100),
                        Numero VARCHAR(20),
                        CodigoPostal VARCHAR(20),
                        BancoNome VARCHAR(100),
                        BancoConta VARCHAR(50),
                        BancoNIB VARCHAR(50),
                        BancoSWIFT VARCHAR(50),
                        BancoTitular VARCHAR(100),
                        MostrarLogo INTEGER DEFAULT 1,
                        MostrarSlogan INTEGER DEFAULT 1,
                        MostrarQRCode INTEGER DEFAULT 1,
                        MostrarDadosBancarios INTEGER DEFAULT 1,
                        MostrarPoliticaTroca INTEGER DEFAULT 1,
                        MostrarAssinaturaDigital INTEGER DEFAULT 1,
                        MensagemAgradecimento TEXT,
                        PoliticaTroca TEXT,
                        ObservacoesRecibo TEXT,
                        ObservacoesFatura TEXT,
                        ObservacoesCotacao TEXT,
                        Ativo INTEGER DEFAULT 1,
                        DataAtualizacao DATETIME DEFAULT CURRENT_TIMESTAMP
                    );
                    INSERT OR IGNORE INTO Empresas (Id, IsMatriz, Nome, NUIT, TelefonePrincipal, AvenidaRua, MensagemAgradecimento) 
                    VALUES (1, 1, 'ELITE COMPANY, LDA', '123456789', '+258 84 000 0000', 'Av. Julius Nyerere, Nº 100', 'Obrigado pela sua preferência.');");
            }
        }

        private static void ApplyMigrationIfMissing(SQLiteConnection connection, string table, string column, string sql)
        {
            var hasCol = connection.ExecuteScalar<int>(
                $"SELECT count(*) FROM pragma_table_info('{table}') WHERE name='{column}';");
            if (hasCol == 0)
                connection.Execute(sql);
        }

        private static void EnsureTable(SQLiteConnection connection, string tableName, string createSql)
        {
            var exists = connection.ExecuteScalar<int>(
                $"SELECT count(*) FROM sqlite_master WHERE type='table' AND name='{tableName}';");
            if (exists == 0)
                connection.Execute(createSql);
        }

        /// <summary>
        /// Procura o ficheiro de schema subindo até 6 níveis de directório a partir do executável.
        /// </summary>
        private static string? FindSchemaFile(string fileName)
        {
            var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            for (int i = 0; i < 6 && dir != null; i++)
            {
                string candidate = Path.Combine(dir.FullName, fileName);
                if (File.Exists(candidate)) return candidate;
                dir = dir.Parent;
            }
            return null;
        }

        /// <summary>
        /// Cria e retorna uma nova conexão aberta ao banco de dados SQLite.
        /// </summary>
        public IDbConnection CreateConnection()
        {
            var connection = new SQLiteConnection(_connectionString);
            connection.Open();
            return connection;
        }
    }
}
