-- ==============================================================================
-- SCHEMA SUPABASE - SUPER MARKET CLOUD (MULTI-TENANT)
-- Execute este script no SQL Editor do painel Supabase
-- ==============================================================================

-- 1. Tabela de Lojas (Tenants)
CREATE TABLE IF NOT EXISTS public.lojas (
    tenant_id VARCHAR(50) PRIMARY KEY,
    nome_empresa VARCHAR(150) NOT NULL,
    criado_em TIMESTAMPTZ DEFAULT NOW()
);

-- 2. Tabela de Utilizadores Web (Painel)
CREATE TABLE IF NOT EXISTS public.utilizadores_web (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    tenant_id VARCHAR(50) REFERENCES public.lojas(tenant_id) ON DELETE CASCADE,
    username VARCHAR(50) UNIQUE NOT NULL,
    senha_hash VARCHAR(255) NOT NULL,
    nome VARCHAR(100),
    criado_em TIMESTAMPTZ DEFAULT NOW()
);

-- 3. Tabela de Vendas (Cloud)
CREATE TABLE IF NOT EXISTS public.vendas_cloud (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    tenant_id VARCHAR(50) REFERENCES public.lojas(tenant_id) ON DELETE CASCADE,
    venda_id_local INTEGER NOT NULL,
    caixa_id_local INTEGER,
    total_liquido DECIMAL(10,2) NOT NULL,
    forma_pagamento VARCHAR(50),
    status VARCHAR(20),
    data_hora TIMESTAMPTZ NOT NULL,
    sincronizado_em TIMESTAMPTZ DEFAULT NOW(),
    UNIQUE(tenant_id, venda_id_local)
);

-- 4. Tabela de Produtos / Estoque (Cloud)
CREATE TABLE IF NOT EXISTS public.produtos_cloud (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    tenant_id VARCHAR(50) REFERENCES public.lojas(tenant_id) ON DELETE CASCADE,
    produto_id_local INTEGER NOT NULL,
    nome VARCHAR(150) NOT NULL,
    estoque_atual DECIMAL(10,2) DEFAULT 0,
    estoque_minimo DECIMAL(10,2) DEFAULT 0,
    categoria VARCHAR(100),
    preco_venda DECIMAL(10,2) NOT NULL DEFAULT 0,
    sincronizado_em TIMESTAMPTZ DEFAULT NOW(),
    UNIQUE(tenant_id, produto_id_local)
);

-- 5. Tabela de Caixas / Turnos (Cloud)
CREATE TABLE IF NOT EXISTS public.caixas_cloud (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    tenant_id VARCHAR(50) REFERENCES public.lojas(tenant_id) ON DELETE CASCADE,
    caixa_id_local INTEGER NOT NULL,
    usuario_nome VARCHAR(100),
    status_fluxo VARCHAR(20),
    data_abertura TIMESTAMPTZ,
    data_fechamento TIMESTAMPTZ,
    valor_inicial DECIMAL(10,2) DEFAULT 0,
    valor_final_calculado DECIMAL(10,2) DEFAULT 0,
    sincronizado_em TIMESTAMPTZ DEFAULT NOW(),
    UNIQUE(tenant_id, caixa_id_local)
);

-- ==============================================================================
-- POLÍTICAS DE SEGURANÇA (Row Level Security)
-- Permite ao backend (anon key) ler e escrever em todas as tabelas
-- ==============================================================================
ALTER TABLE public.vendas_cloud ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.produtos_cloud ENABLE ROW LEVEL SECURITY;
ALTER TABLE public.caixas_cloud ENABLE ROW LEVEL SECURITY;

CREATE POLICY "Acesso total anon" ON public.vendas_cloud FOR ALL USING (true) WITH CHECK (true);
CREATE POLICY "Acesso total anon" ON public.produtos_cloud FOR ALL USING (true) WITH CHECK (true);
CREATE POLICY "Acesso total anon" ON public.caixas_cloud FOR ALL USING (true) WITH CHECK (true);

-- ==============================================================================
-- DADOS INICIAIS (Apenas se ainda não existirem)
-- ==============================================================================
INSERT INTO public.lojas (tenant_id, nome_empresa)
VALUES ('ELITE_COMPANY_01', 'Elite Company Lda')
ON CONFLICT (tenant_id) DO NOTHING;

-- Utilizador web do painel (altere a senha depois)
INSERT INTO public.utilizadores_web (tenant_id, username, senha_hash, nome)
VALUES ('ELITE_COMPANY_01', 'admin', 'Ec@2026!', 'Administrador Web')
ON CONFLICT (username) DO NOTHING;
