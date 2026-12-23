# Central Inteligente — SaaS Multi-Tenant de Atendimento com Agente de IA (.NET 10)

[![CI/CD](https://github.com/Sandokanalves/central-inteligente/actions/workflows/ci.yml/badge.svg)](https://github.com/Sandokanalves/central-inteligente/actions/workflows/ci.yml)

Plataforma SaaS Multi-Tenant de Central de Atendimento construída do zero em **.NET 10 / C# 14** seguindo **Clean Architecture**, **Domain-Driven Design (DDD)**, **isolamento multi-tenant Fail-Closed**, **mensageria assíncrona**, **cache distribuído**, **observabilidade OpenTelemetry**, **documentação interativa OpenAPI + Scalar** e **Agente de IA com RAG Semântico (`pgvector` + Google Gemini)**.

---

## Arquitetura Geral

```mermaid
flowchart LR
    Cliente["Cliente HTTP / Scalar UI"] --> API["CentralInteligente.API (.NET 10 Minimal APIs)"]
    API --> PG["PostgreSQL 17 + pgvector (Multi-Tenant)"]
    API --> Redis["Redis 7 (Cache-Aside por Tenant)"]
    API --> Rabbit["RabbitMQ 4 (Topic Exchange + Worker)"]
    API --> Gemini["Google Gemini API (LLM 3.5 + Embeddings 768d)"]
    API --> OTel["OpenTelemetry (OTLP) -> Aspire Dashboard / Azure Monitor"]
```

### Camadas (Clean Architecture)
- **`src/CentralInteligente.Dominio`** — Entidades ricas (`Empresa`, `Usuario`, `Chamado`, `ArtigoConhecimento`), Value Objects (`Cnpj`, `Email`, `Protocolo`), máquina de estados, política de SLA e UUID v7. **Zero dependências externas** (validado automaticamente por `NetArchTest`).
- **`src/CentralInteligente.Aplicacao`** — Casos de uso, DTOs (`record`), contratos (`IRepositorio*`, `IServicoCache`, `IPublicadorEventos`, `IProvedorLlm`, `IProvedorEmbedding`) e orquestrador do **Agente de Suporte IA** com guardrail de passos.
- **`src/CentralInteligente.Infraestrutura`** — EF Core 10 + `Npgsql` + `Pgvector.EntityFrameworkCore`, Global Query Filters multi-tenant, PBKDF2-HMAC-SHA512, Redis, RabbitMQ 7 (async), `ProvedorLlmGemini` e `ProvedorEmbeddingGemini` (com provedores locais determinísticos para CI/testes).
- **`src/CentralInteligente.API`** — Minimal APIs, OpenAPI nativo + **Scalar UI** com suporte a JWT Bearer, JWT Auth + RBAC, `IExceptionHandler` (RFC 9457 `ProblemDetails`), `CorrelationIdMiddleware`, Health Checks (`/health/live` e `/health/ready`), `BackgroundService` consumidor do RabbitMQ e OpenTelemetry.

---

## Principais Decisões de Engenharia

| Pilar | Implementação |
| :--- | :--- |
| **Multi-Tenancy Seguro** | Isolamento **Fail-Closed** via `HasQueryFilter(e => e.EmpresaId == EmpresaAtualId)` no EF Core, lendo `empresa_id` exclusivamente da claim assinada do JWT. |
| **Segurança** | Senhas com **PBKDF2-HMAC-SHA512** + sal aleatório + `FixedTimeEquals`; JWT Bearer; **RBAC** (`Administrador`, `Atendente`, `Cliente`); zero segredos no repositório (`User Secrets` / Azure Key Vault). |
| **Agente de IA + RAG Semântico** | Loop autônomo com **Tool Calling** (`buscar_base_conhecimento`, `consultar_chamado_por_protocolo`), suporte a `thoughtSignature` (Gemini 3.5) e busca vetorial por **Distância de Cosseno (`<=>`)** em `vector(768)` no PostgreSQL (`pgvector`), isolada por tenant. |
| **Documentação Interativa** | **OpenAPI nativo (.NET 10) + Scalar (`Scalar.AspNetCore`)** em `/scalar/v1` com autenticação JWT Bearer integrada automaticamente nas rotas protegidas. |
| **Performance & Escala** | Cache-Aside no **Redis** com chave escopada por tenant (`tenant:{empresaId}:chamados:lista`) e invalidação ativa em escritas; mensageria assíncrona com **RabbitMQ** (Manual Ack). |
| **Observabilidade** | `/health/live` e `/health/ready` (JSON estruturado), `X-Correlation-Id` validado contra log injection, Logs + Traces + Métricas via **OpenTelemetry (OTLP)** no **.NET Aspire Dashboard**. |
| **Qualidade & CI/CD** | **40 testes automatizados** (Unitários, Arquitetura com NetArchTest e Integração ponta a ponta com `WebApplicationFactory` + banco real), auditoria de vulnerabilidades NuGet bloqueante e publicação automática de imagem Docker Multi-Stage no **GHCR**. |

---

## Como Executar Localmente

### Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### 1. Subir a infraestrutura (PostgreSQL + pgvector, Redis, RabbitMQ, Aspire Dashboard)
```powershell
docker compose up -d postgres redis rabbitmq aspire-dashboard
```

### 2. Configurar segredos locais (`User Secrets`)
```powershell
dotnet user-secrets init --project src/CentralInteligente.API
dotnet user-secrets set "ConnectionStrings:Padrao" "Host=localhost;Port=5432;Database=central_inteligente;Username=postgres;Password=dev_local_password" --project src/CentralInteligente.API
dotnet user-secrets set "ConnectionStrings:Redis" "localhost:6379" --project src/CentralInteligente.API
dotnet user-secrets set "ConnectionStrings:RabbitMq" "amqp://guest:dev_local_password@localhost:5672" --project src/CentralInteligente.API
dotnet user-secrets set "Jwt:ChaveSecreta" "SuaChaveSecretaLocalComMaisDe32Caracteres!" --project src/CentralInteligente.API
dotnet user-secrets set "Jwt:Emissor" "CentralInteligente" --project src/CentralInteligente.API
dotnet user-secrets set "Jwt:Audiencia" "CentralInteligente.Clientes" --project src/CentralInteligente.API
dotnet user-secrets set "OTEL_EXPORTER_OTLP_ENDPOINT" "http://localhost:4317" --project src/CentralInteligente.API

# Opcional: ativar Gemini real (sem isso, usa ProvedorLocal automaticamente)
dotnet user-secrets set "IA:Provedor" "Gemini" --project src/CentralInteligente.API
dotnet user-secrets set "IA:Modelo" "gemini-3.5-flash-lite" --project src/CentralInteligente.API
dotnet user-secrets set "IA:ApiKey" "SUA_CHAVE_GOOGLE_AI_STUDIO" --project src/CentralInteligente.API
```

### 3. Aplicar Migrations e executar a API
```powershell
dotnet ef database update --project src/CentralInteligente.Infraestrutura --startup-project src/CentralInteligente.API
dotnet run --project src/CentralInteligente.API
```

- **Documentação Interativa (Scalar UI):** `http://localhost:5188/scalar/v1`
- **Contrato OpenAPI JSON:** `http://localhost:5188/openapi/v1.json`
- **Aspire Dashboard (Logs, Traces e Métricas):** `http://localhost:18888`
- **RabbitMQ Management:** `http://localhost:15672`

### 4. Executar toda a suíte de testes (40 testes)
```powershell
dotnet test
```

---

## Principais Endpoints

| Método | Rota | Descrição | Permissão |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/empresas` | Cadastra nova empresa (tenant) com validação de CNPJ | Público |
| `GET` | `/api/empresas` | Lista empresas cadastradas | Público |
| `GET` | `/api/empresas/{id}` | Consulta empresa por ID | Público |
| `POST` | `/api/auth/registrar` | Registra usuário vinculado à empresa | Público |
| `POST` | `/api/auth/login` | Autentica e retorna JWT Bearer | Público |
| `GET` | `/api/auth/eu` | Retorna identidade e tenant do token atual | Autenticado |
| `POST` | `/api/chamados` | Abre chamado com protocolo, SLA e evento no RabbitMQ | Autenticado |
| `GET` | `/api/chamados` | Lista chamados do tenant (com cache Redis) | Autenticado |
| `GET` | `/api/chamados/{id}` | Consulta chamado por ID (isolado por tenant) | Autenticado |
| `POST` | `/api/chamados/{id}/iniciar` | Inicia atendimento do chamado | `Administrador`, `Atendente` |
| `POST` | `/api/chamados/{id}/resolver` | Resolve chamado | `Administrador`, `Atendente` |
| `POST` | `/api/chamados/{id}/reabrir` | Reabre chamado resolvido (até 7 dias) | Autenticado |
| `POST` | `/api/chamados/{id}/cancelar` | Cancela chamado aberto ou em atendimento | Autenticado |
| `POST` | `/api/conhecimento` | Cadastra artigo e gera embedding vetorial (`pgvector`) | `Administrador`, `Atendente` |
| `GET` | `/api/conhecimento` | Lista artigos da base de conhecimento do tenant | Autenticado |
| `POST` | `/api/ia/perguntar` | Consulta o Agente de IA (RAG Semântico + Tool Calling) | Autenticado |
| `GET` | `/health/live` | Sonda de Liveness | Público |
| `GET` | `/health/ready` | Sonda de Readiness (PostgreSQL, Redis e RabbitMQ) | Público |

---

## Documentação Adicional
- [Guia Completo de Engenharia de Software (PDF)](docs/Guia-Completo-Central-Inteligente.pdf)
