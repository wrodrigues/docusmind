# 📄 DocuMind

Assistente inteligente de documentos construído com **ASP.NET Core 8**, **Semantic Kernel** e **RAG** (Retrieval-Augmented Generation).

Faça perguntas em linguagem natural sobre qualquer documento que você indexar.

---

## 🏗️ Arquitetura

```
DocuMind/
├── src/
│   ├── DocuMind.API/              # ASP.NET Core Web API (controllers, middleware)
│   ├── DocuMind.Core/             # Modelos e interfaces (sem dependências externas)
│   └── DocuMind.Infrastructure/   # Semantic Kernel, pgvector, serviços de IA
├── tests/
│   └── DocuMind.Tests/            # Testes unitários (xUnit + NSubstitute)
├── scripts/
│   └── init.sql                   # Inicialização do Postgres + pgvector
└── docker-compose.yml
```

### Fluxo RAG

```
[Usuário faz pergunta]
        │
        ▼
[Gera embedding da pergunta]
        │
        ▼
[Busca semântica no pgvector]  ←── [Documentos indexados]
        │
        ▼
[Monta prompt com contexto]
        │
        ▼
[LLM gera resposta fundamentada]
        │
        ▼
[Retorna resposta + fontes citadas]
```

---

## 🚀 Como rodar

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/)
- Chave de API da [OpenAI](https://platform.openai.com/)

### 1. Clone e configure

```bash
git clone https://github.com/seu-usuario/DocuMind.git
cd DocuMind
```

Edite `src/DocuMind.API/appsettings.json` e insira sua chave:

```json
{
  "OpenAI": {
    "ApiKey": "sk-..."
  }
}
```

> ⚠️ Em produção, use **User Secrets** ou variáveis de ambiente. Nunca commite chaves reais.

### 2. Suba o banco

```bash
docker-compose up -d
```

### 3. Execute a API

```bash
cd src/DocuMind.API
dotnet run
```

Acesse o Swagger em: **http://localhost:5000/swagger**

---

## 📡 Endpoints

### `POST /api/documents/ingest`
Indexa um arquivo `.txt`, `.md` ou `.csv`.

```bash
curl -X POST http://localhost:5000/api/documents/ingest \
  -F "file=@meu-documento.txt"
```

**Resposta:**
```json
{
  "documentId": "abc123",
  "fileName": "meu-documento.txt",
  "totalChunks": 12,
  "indexedAt": "2025-01-01T10:00:00Z"
}
```

---

### `POST /api/documents/ask`
Faz uma pergunta sobre os documentos indexados.

```bash
curl -X POST http://localhost:5000/api/documents/ask \
  -H "Content-Type: application/json" \
  -d '{"question": "Quais são os principais pontos do contrato?"}'
```

**Resposta:**
```json
{
  "answer": "Os principais pontos do contrato são...",
  "sources": [
    {
      "documentId": "abc123",
      "fileName": "contrato.txt",
      "excerpt": "Cláusula 1: As partes concordam...",
      "relevanceScore": 0.92
    }
  ]
}
```

---

### `POST /api/chat`
Chat livre com o assistente (com histórico de conversa).

```bash
curl -X POST http://localhost:5000/api/chat \
  -H "Content-Type: application/json" \
  -d '{
    "message": "Olá, pode me ajudar?",
    "history": []
  }'
```

---

## 🧪 Testes

```bash
dotnet test
```

---

## 🗺️ Roadmap

| Fase | Feature | Status |
|------|---------|--------|
| 1 | Setup + Chat simples | ✅ |
| 2 | Ingestão + RAG com pgvector | ✅ |
| 3 | Suporte a PDF (PdfPig) | 🔜 |
| 4 | Agentes com SK Plugins | 🔜 |
| 5 | Cache semântico com Redis | 🔜 |
| 6 | Autenticação JWT | 🔜 |
| 7 | Dashboard de observabilidade | 🔜 |

---

## 🛠️ Stack

| Camada | Tecnologia |
|--------|-----------|
| Framework | ASP.NET Core 8 |
| IA / LLM | Semantic Kernel + OpenAI |
| Vector Store | PostgreSQL + pgvector |
| Logs | Serilog |
| Testes | xUnit + NSubstitute + FluentAssertions |
| CI | GitHub Actions |

---

## 📚 Próximos estudos sugeridos

1. **Semantic Kernel Plugins** — exponha funções C# como ferramentas para o LLM
2. **Azure OpenAI** — substitua a OpenAI direto pelo serviço gerenciado da Microsoft
3. **Fine-tuning** — quando e como customizar modelos base
4. **Avaliação de RAG** — métricas como faithfulness, relevance e context recall

---

## 📄 Licença

MIT
