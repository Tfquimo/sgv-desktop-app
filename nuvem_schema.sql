-- Script de Criação do Banco de Dados Nuvem (PostgreSQL / Supabase)
-- Suporte Multi-Tenant (Múltiplos Clientes)

-- 1. Tabela de Tenants (Clientes do Sistema)
CREATE TABLE tenants (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    nome_empresa VARCHAR(255) NOT NULL,
    email_responsavel VARCHAR(255) NOT NULL,
    telefone VARCHAR(50),
    ativo BOOLEAN DEFAULT true,
    data_cadastro TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
);

-- Habilitar RLS (Row Level Security) na tabela Tenants
ALTER TABLE tenants ENABLE ROW LEVEL SECURITY;

-- 2. Tabela Produtos (Sincronizada da Loja)
CREATE TABLE produtos (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    tenant_id UUID NOT NULL REFERENCES tenants(id) ON DELETE CASCADE,
    produto_id_local INTEGER NOT NULL, -- ID do produto no SQLite local
    codigo_barras VARCHAR(50),
    nome VARCHAR(150) NOT NULL,
    categoria VARCHAR(100),
    preco_venda NUMERIC(10, 2) NOT NULL DEFAULT 0.0,
    quantidade_estoque NUMERIC(10, 2) NOT NULL DEFAULT 0.0,
    ativo BOOLEAN DEFAULT true,
    ultima_sincronizacao TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (tenant_id, produto_id_local)
);

ALTER TABLE produtos ENABLE ROW LEVEL SECURITY;

-- 3. Tabela Caixas / Turnos
CREATE TABLE caixas (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    tenant_id UUID NOT NULL REFERENCES tenants(id) ON DELETE CASCADE,
    caixa_id_local INTEGER NOT NULL,
    status_fluxo VARCHAR(20) NOT NULL,
    data_abertura TIMESTAMP WITH TIME ZONE NOT NULL,
    data_fechamento TIMESTAMP WITH TIME ZONE,
    valor_final_informado NUMERIC(10, 2),
    valor_final_calculado NUMERIC(10, 2),
    ultima_sincronizacao TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (tenant_id, caixa_id_local)
);

ALTER TABLE caixas ENABLE ROW LEVEL SECURITY;

-- 4. Tabela Vendas
CREATE TABLE vendas (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    tenant_id UUID NOT NULL REFERENCES tenants(id) ON DELETE CASCADE,
    venda_id_local INTEGER NOT NULL,
    caixa_id_local INTEGER NOT NULL,
    data_hora TIMESTAMP WITH TIME ZONE NOT NULL,
    total_liquido NUMERIC(10, 2) NOT NULL DEFAULT 0.0,
    forma_pagamento VARCHAR(30) NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'FINALIZADA',
    ultima_sincronizacao TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (tenant_id, venda_id_local)
);

ALTER TABLE vendas ENABLE ROW LEVEL SECURITY;

-- 5. Tabela Itens da Venda
CREATE TABLE itens_venda (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    tenant_id UUID NOT NULL REFERENCES tenants(id) ON DELETE CASCADE,
    item_id_local INTEGER NOT NULL,
    venda_id_local INTEGER NOT NULL,
    produto_id_local INTEGER NOT NULL,
    produto_nome TEXT NOT NULL,
    quantidade NUMERIC(10, 2) NOT NULL,
    preco_unitario NUMERIC(10, 2) NOT NULL,
    subtotal NUMERIC(10, 2) NOT NULL,
    UNIQUE (tenant_id, item_id_local)
);

ALTER TABLE itens_venda ENABLE ROW LEVEL SECURITY;


-- -------------------------------------------------------------
-- POLÍTICAS DE SEGURANÇA (RLS - Row Level Security)
-- -------------------------------------------------------------
-- Para o Supabase, normalmente vinculamos o TenantId ao ID do usuário autenticado no painel web.
-- Assume-se que o JWT token tenha um metadado "tenant_id" ou usamos uma tabela de mapeamento de usuários para tenants.

-- Exemplo genérico de Policy: O usuário só pode ver dados do seu próprio Tenant
CREATE POLICY "Isolamento_Tenant_Produtos" ON produtos
    FOR ALL
    USING (tenant_id = (current_setting('request.jwt.claims')::json->>'tenant_id')::uuid);

CREATE POLICY "Isolamento_Tenant_Caixas" ON caixas
    FOR ALL
    USING (tenant_id = (current_setting('request.jwt.claims')::json->>'tenant_id')::uuid);

CREATE POLICY "Isolamento_Tenant_Vendas" ON vendas
    FOR ALL
    USING (tenant_id = (current_setting('request.jwt.claims')::json->>'tenant_id')::uuid);

CREATE POLICY "Isolamento_Tenant_ItensVenda" ON itens_venda
    FOR ALL
    USING (tenant_id = (current_setting('request.jwt.claims')::json->>'tenant_id')::uuid);
