-- Script de Criação do Banco de Dados PostgreSQL (Servidor Local)
-- Autor: Sistema Antigravity / Deepmind
-- Adaptado do original SQLite para padrão Cliente/Servidor

-- 1. TABELA PERFIS
CREATE TABLE IF NOT EXISTS Perfis (
    Id SERIAL PRIMARY KEY,
    Nome VARCHAR(50) NOT NULL UNIQUE,
    Descricao TEXT
);

INSERT INTO Perfis (Id, Nome, Descricao) VALUES (1, 'Administrador', 'Acesso total ao sistema') ON CONFLICT DO NOTHING;
INSERT INTO Perfis (Id, Nome, Descricao) VALUES (2, 'Caixa', 'Acesso exclusivo ao PDV e operações de venda') ON CONFLICT DO NOTHING;
INSERT INTO Perfis (Id, Nome, Descricao) VALUES (3, 'Estoquista', 'Acesso a inventário e compras') ON CONFLICT DO NOTHING;

-- 2. TABELA USUÁRIOS
CREATE TABLE IF NOT EXISTS Usuarios (
    Id SERIAL PRIMARY KEY,
    NomeCompleto VARCHAR(100) NOT NULL,
    Username VARCHAR(50) NOT NULL UNIQUE,
    SenhaHash TEXT NOT NULL,
    PerfilId INTEGER NOT NULL REFERENCES Perfis(Id),
    Ativo INTEGER NOT NULL DEFAULT 1,
    DataCriacao TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

INSERT INTO Usuarios (Id, NomeCompleto, Username, SenhaHash, PerfilId, Ativo) 
VALUES (1, 'Administrador do Sistema', 'admin', '$2a$11$w8Yl4XlXYW1iH6t.aI9Ufuc1sLQKv7A9h5M.G8wM1xKkZVxM6Z6/2', 1, 1) ON CONFLICT DO NOTHING;

-- 3. TABELA FORNECEDORES
CREATE TABLE IF NOT EXISTS Fornecedores (
    Id SERIAL PRIMARY KEY,
    NomeEmpresa VARCHAR(150) NOT NULL,
    NomeResponsavel VARCHAR(100),
    Telefone VARCHAR(20),
    Email VARCHAR(100),
    Endereco TEXT,
    NUIT VARCHAR(20) UNIQUE,
    Observacoes TEXT,
    Ativo INTEGER NOT NULL DEFAULT 1,
    DataCadastro TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- 4. TABELA CATEGORIAS
CREATE TABLE IF NOT EXISTS Categorias (
    Id SERIAL PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL UNIQUE,
    Descricao TEXT,
    Ativo INTEGER NOT NULL DEFAULT 1
);

-- 5. TABELA PRODUTOS
CREATE TABLE IF NOT EXISTS Produtos (
    Id SERIAL PRIMARY KEY,
    CodigoInterno VARCHAR(20) UNIQUE,
    CodigoBarras VARCHAR(50) UNIQUE,
    Nome VARCHAR(150) NOT NULL,
    Descricao TEXT,
    CategoriaId INTEGER REFERENCES Categorias(Id) ON DELETE SET NULL,
    Marca VARCHAR(50),
    UnidadeMedida VARCHAR(10) NOT NULL,
    PrecoCompra NUMERIC(10,2) NOT NULL DEFAULT 0.0,
    PrecoVenda NUMERIC(10,2) NOT NULL DEFAULT 0.0,
    MargemLucro NUMERIC(5,2),
    QuantidadeEstoque NUMERIC(10,2) NOT NULL DEFAULT 0.0,
    EstoqueMinimo NUMERIC(10,2) NOT NULL DEFAULT 0.0,
    DataValidade TIMESTAMP WITH TIME ZONE,
    ImagemCaminho TEXT,
    Ativo INTEGER NOT NULL DEFAULT 1,
    DataCadastro TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    IsSynced INTEGER NOT NULL DEFAULT 0
);

-- 6. TABELA CLIENTES
CREATE TABLE IF NOT EXISTS Clientes (
    Id SERIAL PRIMARY KEY,
    Nome VARCHAR(150) NOT NULL,
    Telefone VARCHAR(20),
    Email VARCHAR(100),
    Endereco TEXT,
    Observacoes TEXT,
    DataCadastro TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- 7. TABELA CAIXAS
CREATE TABLE IF NOT EXISTS Caixas (
    Id SERIAL PRIMARY KEY,
    UsuarioId INTEGER NOT NULL REFERENCES Usuarios(Id),
    StatusFluxo VARCHAR(20) NOT NULL DEFAULT 'ABERTO',
    DataAbertura TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    DataFechamento TIMESTAMP WITH TIME ZONE,
    ValorInicial NUMERIC(10,2) NOT NULL DEFAULT 0.0,
    ValorFinalInformado NUMERIC(10,2) DEFAULT 0.0,
    ValorFinalCalculado NUMERIC(10,2) DEFAULT 0.0,
    Diferenca NUMERIC(10,2) DEFAULT 0.0,
    Observacoes TEXT,
    IsSynced INTEGER NOT NULL DEFAULT 0
);

-- 8. TABELA VENDAS
CREATE TABLE IF NOT EXISTS Vendas (
    Id SERIAL PRIMARY KEY,
    CaixaId INTEGER NOT NULL REFERENCES Caixas(Id),
    UsuarioId INTEGER NOT NULL REFERENCES Usuarios(Id),
    ClienteId INTEGER REFERENCES Clientes(Id),
    DataHora TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
    TotalBruto NUMERIC(10,2) NOT NULL DEFAULT 0.0,
    Desconto NUMERIC(10,2) NOT NULL DEFAULT 0.0,
    TotalLiquido NUMERIC(10,2) NOT NULL DEFAULT 0.0,
    ValorRecebido NUMERIC(10,2) NOT NULL DEFAULT 0.0,
    Troco NUMERIC(10,2) NOT NULL DEFAULT 0.0,
    FormaPagamento VARCHAR(30) NOT NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'FINALIZADA',
    MotivoCancelamento TEXT,
    IsSynced INTEGER NOT NULL DEFAULT 0
);

-- 9. TABELA ITENS DA VENDA
CREATE TABLE IF NOT EXISTS ItensVenda (
    Id SERIAL PRIMARY KEY,
    VendaId INTEGER NOT NULL REFERENCES Vendas(Id) ON DELETE CASCADE,
    ProdutoId INTEGER NOT NULL REFERENCES Produtos(Id),
    ProdutoNome TEXT,
    Quantidade NUMERIC(10,2) NOT NULL,
    PrecoUnitario NUMERIC(10,2) NOT NULL,
    Subtotal NUMERIC(10,2) NOT NULL
);

-- 10. TABELA CONFIGURACOES
CREATE TABLE IF NOT EXISTS Configuracoes (
    Id SERIAL PRIMARY KEY,
    Chave VARCHAR(100) NOT NULL UNIQUE,
    Valor TEXT
);

INSERT INTO Configuracoes (Chave, Valor) VALUES ('TenantId', '') ON CONFLICT DO NOTHING;
INSERT INTO Configuracoes (Chave, Valor) VALUES ('IsServer', '1') ON CONFLICT DO NOTHING; -- 1 para Principal, 0 para Caixas filhos
