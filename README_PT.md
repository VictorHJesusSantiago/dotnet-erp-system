<div align="center">

**🌐 Choose Language / Selecione o Idioma / Elija el Idioma**

[![🇺🇸 English](https://img.shields.io/badge/🇺🇸%20English-README.md-005CA5?style=for-the-badge)](README.md)&nbsp;&nbsp;&nbsp;[![🇧🇷 Português](https://img.shields.io/badge/🇧🇷%20Português-Atual-009C3B?style=for-the-badge)](README_PT.md)&nbsp;&nbsp;&nbsp;[![🇪🇸 Español](https://img.shields.io/badge/🇪🇸%20Español-README__ES.md-C60B1E?style=for-the-badge)](README_ES.md)

</div>

---

<div align="center">

```
███████╗██████╗ ██████╗     ███████╗██████╗ ██████╗  ██████╗  ███████╗███╗   ██╗███████╗
██╔════╝██╔══██╗██╔══██╗    ██╔════╝██╔══██╗██╔══██╗██╔═══██╗██╔════╝████╗  ██║██╔════╝
█████╗  ██████╔╝██████╔╝    █████╗  ██████╔╝██████╔╝██║   ██║█████╗  ██╔██╗ ██║███████╗
██╔══╝  ██╔══██╗██╔═══╝     ██╔══╝  ██╔══██╗██╔══██╗██║   ██║██╔══╝  ██║╚██╗██║╚════██║
███████╗██║  ██║██║         ███████╗██║  ██║██║  ██║╚██████╔╝███████╗██║ ╚████║███████║
╚══════╝╚═╝  ╚═╝╚═╝         ╚══════╝╚═╝  ╚═╝╚═╝  ╚═╝ ╚═════╝ ╚══════╝╚═╝  ╚═══╝╚══════╝
              Sistema de Planejamento de Recursos Empresariais (ASP.NET Core)
```

---

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET](https://img.shields.io/badge/ASP.NET%20Core-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)]()
[![EF Core](https://img.shields.io/badge/EF%20Core-10.0.15-83B81A?style=for-the-badge&logo=entityframework&logoColor=white)]()
[![JWT](https://img.shields.io/badge/JWT%20Bearer-10.0.15-FF6B35?style=for-the-badge)]()
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-4169E1?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)]()
[![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=for-the-badge&logo=docker&logoColor=white)]()
[![Licença](https://img.shields.io/badge/Licença-Educacional-8B5CF6?style=for-the-badge)]()
[![Status](https://img.shields.io/badge/Status-Confiável-10B981?style=for-the-badge&logo=checkmarx&logoColor=white)]()

<br/>

> **Um backend ERP empresarial completo em estilo DDD sobre ASP.NET Core 10**
> cobrindo finanças, RH, inventário, vendas, CRM, manufatura, projetos e relatórios atrás de uma API REST protegida por JWT.

<br/>

![Arquivos C#](https://img.shields.io/badge/Arquivos%20C%23-930-512BD4?style=flat-square)
![Controllers](https://img.shields.io/badge/Controllers-36-10B981?style=flat-square)
![Entidades](https://img.shields.io/badge/Entidades-121-FF6B35?style=flat-square)
![Testes](https://img.shields.io/badge/Testes-309-8B5CF6?style=flat-square)
![Hubs](https://img.shields.io/badge/Hubs%20SignalR-4-FCC624?style=flat-square)

</div>

---

## 📑 Índice

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

<table>
<tr>
<td valign="top" width="50%">

**🏗️ Sistema**
- [Visão Geral](#-visão-geral)
- [Arquitetura do Sistema](#-arquitetura-do-sistema)
- [Stack Tecnológica](#-stack-tecnológica)
- [Padrões de Projeto](#-padrões-de-projeto-aplicados)
- [Estrutura do Projeto](#-estrutura-do-projeto)

**📦 Módulos**
- [Áreas de Domínio](#-áreas-de-domínio)
- [Web & Tempo Real](#-web--tempo-real)

</td>
<td valign="top" width="50%">

**💼 Negócio**
- [Regras de Negócio](#-regras-de-negócio)
- [Requisitos Funcionais](#-requisitos-funcionais)
- [Requisitos Não Funcionais](#-requisitos-não-funcionais)

**🔐 Segurança & Ops**
- [Modelo de Dados](#-modelo-de-dados)
- [Fluxos do Sistema](#-fluxos-do-sistema)
- [Segurança](#-segurança)
- [Instalação & Execução](#-instalação--execução)
- [Testes Automatizados](#-testes-automatizados)
- [Métricas & Monitoramento](#-métricas--monitoramento)
- [Limitações Conhecidas](#-limitações-conhecidas)

</td>
</tr>
</table>

---

</details>

## 🌟 Visão Geral

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

**dotnet-erp-system** é um backend de ERP moderno construído como uma solução ASP.NET Core 10 em estilo Clean/DDD. Dividido em cinco projetos — `ERP.Domain`, `ERP.Application`, `ERP.Infrastructure`, `ERP.Web` e `ERP.Tests` — expõe uma API REST que valida tokens JWT assinados e aplica políticas por papel com 36 controllers e ~121 entidades de domínio cobrindo 17 áreas de negócio: Finanças (razão geral, orçamentos, impostos, ativos), RH (funcionários, folha, desempenho, treinamento), Inventário & Armazenagem, Vendas (pedidos, cotações, CRM), Cadeia de Suprimentos (compras, fornecedores), Manufatura (BOM, ordens de produção, qualidade), Gerenciamento de Projetos, Painéis KPI/Relatórios e Gestão de Documentos/E-mail.

O sistema adiciona tempo real via SignalR (chat, notificações, painéis), serviços em segundo plano para processamento de e-mail/notificação/sincronização e um pipeline de dados em camadas com repositórios e interceptores sobre EF Core com SQL Server (17 migrations) e orquestração via Docker Compose.

### 🎯 Objetivos do Sistema

| Objetivo | Descrição |
|----------|-----------|
| 🧩 **Domínios modulares** | 17 áreas de negócio como contextos limitados coesos |
| 🔐 **API segura** | Validação JWT bearer com políticas de acesso por papel |
| ⚡ **Tempo real** | Hubs SignalR para chat, notificações e painéis ao vivo |
| 🔄 **Jobs em segundo plano** | Serviços de e-mail, notificação e sincronização |
| 📊 **Relatórios** | Painéis KPI, relatórios e relatórios agendados |
| 🐳 **Pronto para ops** | Docker Compose, health checks, logs estruturados (Serilog) |

---

</details>

## 🏗️ Arquitetura do Sistema

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

### Diagrama de Módulos

```mermaid
flowchart TB
    subgraph WEB["🌐 ERP.Web"]
        CTRL["36 Controllers\nAPI REST"]
        HUBS["Hubs SignalR\nChat/Dashboard/Notificação"]
        BG["BackgroundServices\nE-mail/Notificação/Sync"]
    end
    subgraph APP["🧩 ERP.Application"]
        SVC["Serviços de aplicação + DTOs Mapster"]
    end
    subgraph DOM["📦 ERP.Domain"]
        ENT["Entidades (121) + ValueObjects + Enums + Eventos de Domínio"]
        IF["Interfaces"]
    end
    subgraph INF["🗄️ ERP.Infrastructure"]
        DB["ApplicationDbContext (EF Core)"]
        REPO["Repositórios"]
        MIG["Migrations (17)"]
        SVC2["Serviços de infraestrutura"]
    end
    subgraph DB["🐘 Dados"]
        PG[("SQL Server")]
    end
    CTRL --> SVC --> IF
    SVC --> DOM
    INF --> DOM
    DB --> MIG
    MIG --> PG
    BG --> SVC
```

A camada Web orquestra os serviços de aplicação; a Infraestrutura implementa as interfaces de Domínio com EF Core e interceptores; SQL Server armazena o schema definido pelas 17 migrations do EF.

---

</details>

## 🛠️ Stack Tecnológica

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

<table>
<thead>
<tr><th>Camada</th><th>Tecnologia</th><th>Versão</th><th>Finalidade</th></tr>
</thead>
<tbody>
<tr><td><strong>🧠 Linguagem</strong></td><td>C#</td><td>NET 10</td><td>Toda a lógica — 930 arquivos</td></tr>
<tr><td><strong>🌐 Web</strong></td><td>ASP.NET Core</td><td>8.0</td><td>API REST + hosting</td></tr>
<tr><td><strong>🗄️ Dados</strong></td><td>EF Core</td><td>10.0.15</td><td>ORM, 17 migrations</td></tr>
<tr><td><strong>🔐 Auth</strong></td><td>JWT bearer</td><td>10.0.15</td><td>Papéis, permissões, tokens</td></tr>
<tr><td><strong>⚡ Tempo real</strong></td><td>SignalR</td><td>Integrado</td><td>4 hubs</td></tr>
<tr><td><strong>📊 Mapeamento</strong></td><td>Mapster</td><td>7.4.0</td><td>Mapeamento de DTOs</td></tr>
<tr><td><strong>🧪 Testes</strong></td><td>xUnit</td><td>8.0</td><td>309 testes (unit + integração)</td></tr>
<tr><td><strong>🪵 Logging</strong></td><td>Serilog</td><td>7.0</td><td>Sinks console + arquivo</td></tr>
<tr><td><strong>🐳 Ops</strong></td><td>Docker Compose</td><td>—</td><td>Orquestração SQL Server + app</td></tr>
<tr><td><strong>⛔ Rate limit</strong></td><td>AspNetCoreRateLimit</td><td>5.0.0</td><td>Limitador de API</td></tr>
</tbody>
</table>

---

</details>

## 🎨 Padrões de Projeto Aplicados

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

| Padrão | Onde | Justificativa |
|--------|------|---------------|
| 🧱 **Domain-Driven (em camadas)** | Domain / Application / Infrastructure / Web | Fronteiras claras por contexto limitado |
| 🗄️ **Repository** | `Repositories/` na Infrastructure | Abstração de acesso a dados sobre EF Core |
| 🔁 **Unit of Work** | `ApplicationDbContext` | Transações consistentes entre agregados |
| 🔦 **Interceptors** | `Interceptors/` | Comportamentos transversais do EF (auditoria, soft-delete) |
| 📦 **DTO + Mapster** | Camada Application | Desacopla contratos de API das entidades |
| 🎛️ **Background Service** | `ERP.Web/BackgroundServices` | Trabalhadores de e-mail/notificação/sync |
| 🕸️ **Padrão Hub** | `ERP.Web/Hubs` | Push em tempo real via SignalR |

---

</details>

## 📁 Estrutura do Projeto

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

```
dotnet-erp-system/
├── 📂 ERP.Domain/               # Entities, ValueObjects, Enums, Events, Interfaces
├── 📂 ERP.Application/          # Serviços de aplicação, casos de uso, DTOs
├── 📂 ERP.Infrastructure/       # DbContext, Repositories, Migrations, Interceptors, Services
├── 📂 ERP.Web/                  # Controllers, Hubs, BackgroundServices, Middleware, Filters
├── 📂 ERP.Tests/                # UnitTests, IntegrationTests, Factories
├── 📄 ERP.sln
├── 📄 Dockerfile & docker-compose.yml
└── 📄 README.md / README_PT.md / README_ES.md
```

A camada `ERP.Domain/Entities` é organizada por área de negócio: Finance, HR, Inventory, Manufacturing, Sales, SupplyChain, CRM, ProjectManagement, Reporting, Notification, DocumentManagement, Email, Integration, Settings, UserManagement.

---

</details>

## 📦 Módulos do Sistema

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

### 🧩 Áreas de Domínio

| Área | Exemplos |
|------|----------|
| 💰 **Finanças** | Razão, Contas, Lançamentos, Orçamentos, Impostos, Ativos, Depreciação |
| 👥 **RH** | Funcionários, Folha, Ponto, Desempenho, Treinamento, Benefícios |
| 📦 **Inventário** | Produtos, Estoque, Armazéns, Lotes, Números de Série |
| 🛒 **Vendas** | Pedidos de Venda, Cotações, Clientes, Comissão, Metas |
| 🔗 **Cadeia de Suprimentos** | Ordens de Compra, Recebimentos, Fornecedores, Faturas |
| 🏭 **Manufatura** | BOM, Ordens de Produção, Centros de Trabalho, Controle de Qualidade |
| 📋 **Projetos** | Projetos, Marcos, Tarefas, Recursos, Tempo |
| 📊 **Relatórios** | Painéis, KPI, Relatórios, Agendamentos, Widgets |
| 📄 **Docs & E-mail** | Documentos, Modelos, Fila de E-mail |

### 🌐 Web & Tempo Real

| Componente | Finalidade |
|------------|-----------|
| `Controllers` (36) | Endpoints REST para cada domínio + admin |
| `Hubs` (4) | Chat, Notificação, Dashboard, Relatórios em tempo real |
| `BackgroundServices` (3) | Trabalhadores de e-mail, notificação e sync |
| `Middleware` / `Filters` / `HealthChecks` | Pipelina transversal |

---

</details>

## 💼 Regras de Negócio

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

| # | Regra | Aplicação |
|---|-------|-----------|
| BR-01 | Somente papéis autorizados acessam endpoints restritos | `[Authorize]` + filtros de papel/permissão |
| BR-02 | Lançamentos financeiros devem equilibrar via razão geral | Validação de domínio em journals |
| BR-03 | Movimentações de estoque atualizam o saldo em uma transação | Unit of Work do EF Core |
| BR-04 | Ordens de produção consomem materiais de BOM consistentemente | Invariantes do agregado de manufatura |
| BR-05 | Trilha de auditoria registra quem alterou dados de negócio | Entidade `AuditTrail` + interceptores EF |

---

</details>

## ✅ Requisitos Funcionais

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

| ID | Requisito | Prioridade | Status |
|----|-----------|------------|--------|
| **RF-01** | Gerir finanças, orçamentos, lançamentos e impostos | 🔴 Alta | ✅ Implementado |
| **RF-02** | Gerir RH: funcionários, folha, desempenho, treinamento | 🔴 Alta | ✅ Implementado |
| **RF-03** | Gerir inventário, produtos e armazéns | 🔴 Alta | ✅ Implementado |
| **RF-04** | Processar pedidos de venda, cotações e leads de CRM | 🔴 Alta | ✅ Implementado |
| **RF-05** | Gerir ordens de compra e fornecedores | 🔴 Alta | ✅ Implementado |
| **RF-06** | Rodar manufatura: ordens de produção, BOM, qualidade | 🟡 Média | ✅ Implementado |
| **RF-07** | Chat, notificações e painéis em tempo real via SignalR | 🟡 Média | ✅ Implementado |
| **RF-08** | Relatórios agendados e painéis KPI | 🟡 Média | ✅ Implementado |
| **RF-09** | Gestão de usuários, papéis e permissões | 🔴 Alta | ✅ Implementado |

---

</details>

## ⚡ Requisitos Não Funcionais

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

| ID | Categoria | Requisito | Alvo |
|----|-----------|-----------|------|
| **RNF-01** | 🔐 Segurança | Acesso à API por papel/permissão | Políticas JWT bearer |
| **RNF-02** | 📈 Escalabilidade | Processamento em segundo plano desacoplado das requests | BackgroundServices |
| **RNF-03** | 📊 Observabilidade | Logs estruturados + health checks | Serilog + HealthChecks |
| **RNF-04** | 📱 Robustez | API limitada e filtrada | AspNetCoreRateLimit |
| **RNF-05** | 🧱 Manutenibilidade | Design em camadas e testável | 309 testes |

---

</details>

## 🗄️ Modelo de Dados

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

```mermaid
erDiagram
    COMPANY ||--o{ BRANCH : "has"
    BRANCH ||--o{ WAREHOUSE : "owns"
    WAREHOUSE ||--o{ STOCK : "holds"
    PRODUCT ||--o{ STOCK : "stocked as"
    CUSTOMER ||--o{ SALES_ORDER : "places"
    SALES_ORDER ||--o{ SALES_ORDER_ITEM : "contains"
    SUPPLIER ||--o{ PURCHASE_ORDER : "sends"
    EMPLOYEE ||--o{ PAYROLL_RECORD : "earns"
    ACCOUNT ||--o{ JOURNAL_ENTRY : "posts"
    USER ||--o{ ROLE : "has"

    COMPANY { string Name }
    ACCOUNT { string Code "chart of accounts" }
```

O schema relacional é gerenciado pelo EF Core com 17 migrations (`ERP.Infrastructure/Migrations`) e inclui entidades de auditoria e value objects transversais aos domínios.

---

</details>

## 🔄 Fluxos do Sistema

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

```mermaid
flowchart TD
    C[Cliente] -->|"POST /api/sales-orders"| AUTH[Middleware de auth JWT]
    AUTH -->|validado| CTRL[Controller]
    CTRL --> SVC[Serviço de aplicação]
    SVC --> REPO[Repository + DbContext]
    REPO --> TX{Commit?}
    TX -- ok --> EVENT[Evento de domínio / notificação]
    EVENT --> HUB[Push SignalR aos clientes]
    TX -- falha --> ERR[Resposta 400/500]

    style C fill:#512BD4,color:#fff
    style HUB fill:#2E7D32,color:#fff
    style ERR fill:#B71C1C,color:#fff
```

---

</details>

## 🔐 Segurança

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

### Controles Implementados

| Controle | Implementação |
|----------|---------------|
| 🔑 **Autenticação** | Tokens JWT bearer de emissor confiável; esta API ainda não emite credenciais |
| 🚦 **Autorização** | Papéis (`RolesController`) + filtros de permissão/grupo |
| 🛡️ **Hash de senha** | Helper PBKDF2 existente, ainda sem fluxo de login local integrado |
| ⏱️ **Rate limiting** | AspNetCoreRateLimit no host web |
| 🪵 **Trilha de auditoria** | Entidade `AuditTrail` registra ações do usuário |

### Limitações de Segurança Conhecidas

| Limitação | Risco | Caminho de mitigação |
|-----------|-------|----------------------|
| 🔐 **Granularidade de permissões** | Largura vs. profundidade de RBAC | Revisar seeds de papéis por área de domínio |
| 🌐 **Config CORS** | Depende do deploy | Restringir origins permitidas em produção |

---

</details>

## 🚀 Instalação & Execução

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

### Pré-requisitos

```bash
dotnet --version          # SDK .NET 10
docker --version          # para o stack compose
```

### Rodar com Docker Compose

```bash
docker-compose up --build
```

### Rodar localmente

```bash
dotnet restore
dotnet ef database update --project ERP.Infrastructure --startup-project ERP.Web
dotnet run --project ERP.Web
```

---

</details>

## 🧪 Testes Automatizados

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

`ERP.Tests` (309 arquivos) combina testes unitários e de integração:

```bash
dotnet test
```

- `UnitTests/` — comportamento de serviços e domínio isolados
- `IntegrationTests/` — fluxos de repositório e controller com banco real
- `Factories/` — factories compartilhadas de dados de teste

---

</details>

## 📊 Métricas & Monitoramento

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

| Métrica | Valor |
|---------|-------|
| Arquivos C# | 930 |
| Controllers | 36 |
| Entidades | 121 |
| Migrations EF | 17 |
| Testes | 309 |
| Hubs SignalR | 4 |

Os health checks (`ERP.Web/HealthChecks`) expõem endpoints de liveness/readiness; o Serilog escreve logs estruturados em sinks de console e arquivo.

---

</details>

## ⚠️ Limitações Conhecidas

<details>
<summary>▶️ <strong>Clique para expandir / recolher esta seção</strong></summary>

| Categoria | Problema | Status |
|-----------|----------|--------|
| 🎛️ **Frontend** | Backend-only; sem SPA/UI embutida | ⚠️ Aberto — esperam-se consumidores de API |
| 🧪 **Profundidade de cobertura** | Módulos amplos; testes podem ir mais fundo por área | ⚠️ Aberto — ampliar specs BDD |

</details>

---

<div align="center">

---

### 🧩 dotnet-erp-system

*Dezessete domínios de negócio, uma API protegida por JWT*

[![.NET](https://img.shields.io/badge/Powered%20by-ASP.NET%20Core%2010-512BD4?style=flat-square&logo=dotnet&logoColor=white)]()
[![EF](https://img.shields.io/badge/Dados-EF%20Core%20%2B%20SQL%20Server-83B81A?style=flat-square&logo=microsoftsqlserver&logoColor=white)]()

<br/>

```
"Cada departamento, um único backend coerente."
```

</div>
