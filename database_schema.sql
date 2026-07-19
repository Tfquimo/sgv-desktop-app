-- Script de Criação do Banco de Dados SQLite (SuperMarketManager)
-- Autor: Sistema Antigravity / Deepmind

PRAGMA foreign_keys = ON;

-- 1. TABELA PERFIS
CREATE TABLE IF NOT EXISTS Perfis (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome VARCHAR(50) NOT NULL UNIQUE, -- 'Administrador', 'Caixa', 'Estoquista'
    Descricao TEXT
);

-- Iniciar Dados de Perfis
INSERT OR IGNORE INTO Perfis (Id, Nome, Descricao) VALUES (1, 'Administrador', 'Acesso total ao sistema');
INSERT OR IGNORE INTO Perfis (Id, Nome, Descricao) VALUES (2, 'Caixa', 'Acesso exclusivo ao PDV e operações de venda');
INSERT OR IGNORE INTO Perfis (Id, Nome, Descricao) VALUES (3, 'Estoquista', 'Acesso a inventário e compras');

-- 2. TABELA USUÁRIOS
CREATE TABLE IF NOT EXISTS Usuarios (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    NomeCompleto VARCHAR(100) NOT NULL,
    Username VARCHAR(50) NOT NULL UNIQUE,
    SenhaHash TEXT NOT NULL,
    PerfilId INTEGER NOT NULL,
    Ativo INTEGER NOT NULL DEFAULT 1,
    DataCriacao DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (PerfilId) REFERENCES Perfis(Id)
);

-- Criar Administrador Inicial (Senha deve ser tratada posteriormente, aqui é um hash bcrypt dummy ou vazia temporária)
-- Recomendado criar a senha no code e injetar após o setup
INSERT OR IGNORE INTO Usuarios (Id, NomeCompleto, Username, SenhaHash, PerfilId, Ativo) 
VALUES (1, 'Administrador do Sistema', 'admin', '$2a$11$w8Yl4XlXYW1iH6t.aI9Ufuc1sLQKv7A9h5M.G8wM1xKkZVxM6Z6/2', 1, 1); -- Pass: 123456

-- 3. TABELA FORNECEDORES
CREATE TABLE IF NOT EXISTS Fornecedores (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    NomeEmpresa VARCHAR(150) NOT NULL,
    NomeResponsavel VARCHAR(100),
    Telefone VARCHAR(20),
    Email VARCHAR(100),
    Endereco TEXT,
    NUIT VARCHAR(20) UNIQUE,
    Observacoes TEXT,
    Ativo INTEGER NOT NULL DEFAULT 1,
    DataCadastro DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- 4. TABELA CATEGORIAS
CREATE TABLE IF NOT EXISTS Categorias (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome VARCHAR(100) NOT NULL UNIQUE,
    Descricao TEXT,
    Ativo INTEGER NOT NULL DEFAULT 1
);

-- 5. TABELA PRODUTOS
CREATE TABLE IF NOT EXISTS Produtos (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CodigoInterno VARCHAR(20) UNIQUE,
    CodigoBarras VARCHAR(50) UNIQUE,
    Nome VARCHAR(150) NOT NULL,
    Descricao TEXT,
    CategoriaId INTEGER,
    Marca VARCHAR(50),
    UnidadeMedida VARCHAR(10) NOT NULL, -- 'UN', 'KG', 'L', 'CX'
    PrecoCompra REAL NOT NULL DEFAULT 0.0,
    PrecoVenda REAL NOT NULL DEFAULT 0.0,
    MargemLucro REAL,
    QuantidadeEstoque REAL NOT NULL DEFAULT 0.0,
    EstoqueMinimo REAL NOT NULL DEFAULT 0.0,
    DataValidade DATETIME,
    ImagemCaminho TEXT,
    Ativo INTEGER NOT NULL DEFAULT 1,
    DataCadastro DATETIME DEFAULT CURRENT_TIMESTAMP,
    IsSynced INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id) ON DELETE SET NULL
);

-- 6. TABELA CLIENTES (Opcional para recibos e vendas a prazo)
CREATE TABLE IF NOT EXISTS Clientes (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome VARCHAR(150) NOT NULL,
    Telefone VARCHAR(20),
    Email VARCHAR(100),
    Endereco TEXT,
    Observacoes TEXT,
    DataCadastro DATETIME DEFAULT CURRENT_TIMESTAMP
);

-- 7. TABELA CAIXAS (Turnos)
CREATE TABLE IF NOT EXISTS Caixas (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UsuarioId INTEGER NOT NULL,
    StatusFluxo VARCHAR(20) NOT NULL DEFAULT 'ABERTO', -- 'ABERTO', 'FECHADO'
    DataAbertura DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    DataFechamento DATETIME,
    ValorInicial REAL NOT NULL DEFAULT 0.0,
    ValorFinalInformado REAL DEFAULT 0.0,
    ValorFinalCalculado REAL DEFAULT 0.0,
    Diferenca REAL DEFAULT 0.0,
    Observacoes TEXT,
    IsSynced INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id)
);

-- 8. TABELA VENDAS
CREATE TABLE IF NOT EXISTS Vendas (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CaixaId INTEGER NOT NULL,
    UsuarioId INTEGER NOT NULL,
    ClienteId INTEGER,
    DataHora DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    TotalBruto REAL NOT NULL DEFAULT 0.0,
    Desconto REAL NOT NULL DEFAULT 0.0,
    TotalLiquido REAL NOT NULL DEFAULT 0.0,
    ValorRecebido REAL NOT NULL DEFAULT 0.0,
    Troco REAL NOT NULL DEFAULT 0.0,
    FormaPagamento VARCHAR(30) NOT NULL, -- 'DINHEIRO', 'CARTAO', 'M-PESA', 'E-MOLA', 'MISTO'
    Status VARCHAR(20) NOT NULL DEFAULT 'FINALIZADA', -- 'FINALIZADA', 'CANCELADA', 'SUSPENSA'
    MotivoCancelamento TEXT,
    IsSynced INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (CaixaId) REFERENCES Caixas(Id),
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id),
    FOREIGN KEY (ClienteId) REFERENCES Clientes(Id)
);

-- 9. TABELA ITENS DA VENDA
CREATE TABLE IF NOT EXISTS ItensVenda (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    VendaId INTEGER NOT NULL,
    ProdutoId INTEGER NOT NULL,
    ProdutoNome TEXT,
    Quantidade REAL NOT NULL,
    PrecoUnitario REAL NOT NULL,
    Subtotal REAL NOT NULL,
    FOREIGN KEY (VendaId) REFERENCES Vendas(Id) ON DELETE CASCADE,
    FOREIGN KEY (ProdutoId) REFERENCES Produtos(Id)
);

-- 10. TABELA COMPRAS (Entrada de estoque)
CREATE TABLE IF NOT EXISTS Compras (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FornecedorId INTEGER,
    UsuarioId INTEGER NOT NULL,
    DataHora DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    NumeroNotaFiscal VARCHAR(50),
    TotalCompra REAL NOT NULL,
    Observacoes TEXT,
    FOREIGN KEY (FornecedorId) REFERENCES Fornecedores(Id),
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id)
);

-- 11. TABELA ITENS DA COMPRA
CREATE TABLE IF NOT EXISTS ItensCompra (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CompraId INTEGER NOT NULL,
    ProdutoId INTEGER NOT NULL,
    Quantidade REAL NOT NULL,
    CustoUnitario REAL NOT NULL,
    CustoTotal REAL NOT NULL,
    FOREIGN KEY (CompraId) REFERENCES Compras(Id) ON DELETE CASCADE,
    FOREIGN KEY (ProdutoId) REFERENCES Produtos(Id)
);

-- 12. TABELA MOVIMENTOS DE CAIXA
CREATE TABLE IF NOT EXISTS MovimentosCaixa (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CaixaId INTEGER NOT NULL,
    DataHora DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    TipoMovimento VARCHAR(20) NOT NULL, -- 'ABERTURA', 'VENDA', 'SANGRIA', 'SUPRIMENTO', 'FECHAMENTO'
    Descricao TEXT,
    Valor REAL NOT NULL,
    VendaId INTEGER, -- Opcional
    IsSynced INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (CaixaId) REFERENCES Caixas(Id),
    FOREIGN KEY (VendaId) REFERENCES Vendas(Id)
);

-- 13. TABELA MOVIMENTOS DE ESTOQUE
CREATE TABLE IF NOT EXISTS MovimentosEstoque (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ProdutoId INTEGER NOT NULL,
    UsuarioId INTEGER NOT NULL,
    DataHora DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    TipoMovimento VARCHAR(20) NOT NULL, -- 'ENTRADA', 'SAIDA', 'AJUSTE', 'PERDA'
    QuantidadeAnterior REAL NOT NULL,
    QuantidadeMovimentada REAL NOT NULL,
    QuantidadeFinal REAL NOT NULL,
    Motivo TEXT,
    DocumentoReferencia VARCHAR(50), -- ID Venda ou Compra
    IsSynced INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (ProdutoId) REFERENCES Produtos(Id),
    FOREIGN KEY (UsuarioId) REFERENCES Usuarios(Id)
);

-- 14. TABELA CONFIGURACOES (Legado - Mantida para configurações do sistema)
CREATE TABLE IF NOT EXISTS Configuracoes (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Chave VARCHAR(100) NOT NULL UNIQUE,
    Valor TEXT
);

-- Dados Iniciais das Configurações
INSERT OR IGNORE INTO Configuracoes (Chave, Valor) VALUES ('Empresa_Nome', 'Supermercado Demo');
INSERT OR IGNORE INTO Configuracoes (Chave, Valor) VALUES ('Empresa_NUIT', '000000000');
INSERT OR IGNORE INTO Configuracoes (Chave, Valor) VALUES ('Empresa_Endereco', 'Av. Central, 123');
INSERT OR IGNORE INTO Configuracoes (Chave, Valor) VALUES ('Empresa_Telefone', '+258 000 000 000');
INSERT OR IGNORE INTO Configuracoes (Chave, Valor) VALUES ('Empresa_Slogan', 'O melhor preço da cidade');
INSERT OR IGNORE INTO Configuracoes (Chave, Valor) VALUES ('Empresa_RodapeRecibo', 'Obrigado pela preferência. Volte sempre!');
INSERT OR IGNORE INTO Configuracoes (Chave, Valor) VALUES ('Empresa_LogoImagePath', ''); 
INSERT OR IGNORE INTO Configuracoes (Chave, Valor) VALUES ('PDV_ImprimirReciboAutomatico', '1');
INSERT OR IGNORE INTO Configuracoes (Chave, Valor) VALUES ('Backup_Directory', 'C:\Backups\SGV');
INSERT OR IGNORE INTO Configuracoes (Chave, Valor) VALUES ('TenantId', ''); -- UUID do cliente na nuvem

-- 15. TABELA EMPRESAS (Suporte a múltiplas filiais e dados detalhados)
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

-- Dados Iniciais da Matriz
INSERT OR IGNORE INTO Empresas (Id, IsMatriz, Nome, NUIT, TelefonePrincipal, AvenidaRua, MensagemAgradecimento) 
VALUES (1, 1, 'ELITE COMPANY, LDA', '123456789', '+258 84 000 0000', 'Av. Julius Nyerere, Nº 100', 'Obrigado pela sua preferência.');

-- Fim do Script

