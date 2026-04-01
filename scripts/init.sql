-- Habilita a extensão pgvector
CREATE EXTENSION IF NOT EXISTS vector;

-- Semantic Kernel cria as tabelas automaticamente,
-- mas você pode adicionar aqui tabelas de metadados extras se precisar.

-- Exemplo: tabela para rastrear documentos ingeridos
CREATE TABLE IF NOT EXISTS document_index (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    document_id TEXT NOT NULL UNIQUE,
    file_name TEXT NOT NULL,
    total_chunks INT NOT NULL,
    indexed_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE INDEX IF NOT EXISTS idx_document_index_document_id ON document_index(document_id);
