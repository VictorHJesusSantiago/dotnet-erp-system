<div align="center">

**🌐 Choose Language / Selecione o Idioma / Elija el Idioma**

[![🇺🇸 English](https://img.shields.io/badge/🇺🇸%20English-Current-005CA5?style=for-the-badge)](README.md)&nbsp;&nbsp;&nbsp;[![🇧🇷 Português](https://img.shields.io/badge/🇧🇷%20Português-README__PT.md-009C3B?style=for-the-badge)](README_PT.md)&nbsp;&nbsp;&nbsp;[![🇪🇸 Español](https://img.shields.io/badge/🇪🇸%20Español-README__ES.md-C60B1E?style=for-the-badge)](README_ES.md)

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
            Enterprise Resource Planning System (ASP.NET Core)
```

---

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET](https://img.shields.io/badge/ASP.NET%20Core-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)]()
[![EF Core](https://img.shields.io/badge/EF%20Core-10.0.15-83B81A?style=for-the-badge&logo=entityframework&logoColor=white)]()
[![JWT](https://img.shields.io/badge/JWT%20Bearer-10.0.15-FF6B35?style=for-the-badge)]()
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-4169E1?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)]()
[![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=for-the-badge&logo=docker&logoColor=white)]()
[![License](https://img.shields.io/badge/License-Educational-8B5CF6?style=for-the-badge)]()
[![Status](https://img.shields.io/badge/Status-Reliable-10B981?style=for-the-badge&logo=checkmarx&logoColor=white)]()

<br/>

> **A full DDD-style Enterprise Resource Planning backend on ASP.NET Core 10**
> covering finance, HR, inventory, sales, CRM, manufacturing, project and reporting domains behind a JWT-secured REST API.

<br/>

![C# Files](https://img.shields.io/badge/C%23%20Files-930-512BD4?style=flat-square)
![Controllers](https://img.shields.io/badge/Controllers-36-10B981?style=flat-square)
![Entities](https://img.shields.io/badge/Entities-121-FF6B35?style=flat-square)
![Tests](https://img.shields.io/badge/Tests-309-8B5CF6?style=flat-square)
![Hubs](https://img.shields.io/badge/SignalR%20Hubs-4-FCC624?style=flat-square)

</div>

---

## 📑 Table of Contents

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

<table>
<tr>
<td valign="top" width="50%">

**🏗️ System**
- [Overview](#-overview)
- [System Architecture](#-system-architecture)
- [Technology Stack](#-technology-stack)
- [Design Patterns](#-design-patterns-applied)
- [Project Structure](#-project-structure)

**📦 Modules**
- [Domain Areas](#-domain-areas)
- [Web & Real-Time](#-web--real-time)

</td>
<td valign="top" width="50%">

**💼 Business**
- [Business Rules](#-business-rules)
- [Functional Requirements](#-functional-requirements)
- [Non-Functional Requirements](#-non-functional-requirements)

**🔐 Security & Ops**
- [Data Model](#-data-model)
- [System Flows](#-system-flows)
- [Security](#-security)
- [Installation & Execution](#-installation--execution)
- [Automated Tests](#-automated-tests)
- [Metrics & Monitoring](#-metrics--monitoring)
- [Known Limitations](#-known-limitations)

</td>
</tr>
</table>

---

</details>

## 🌟 Overview

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

**dotnet-erp-system** is a modern ERP backend built as an ASP.NET Core 10 solution following a Clean/Domain-Driven style. It is split across five projects — `ERP.Domain`, `ERP.Application`, `ERP.Infrastructure`, `ERP.Web` and `ERP.Tests` — exposing a REST API that validates signed JWT bearer tokens and applies role policies with 36 controllers and ~121 domain entities spanning 17 business areas: Finance (general ledger, budgets, taxes, assets), HR (employees, payroll, performance, training), Inventory & Warehousing, Sales (orders, quotations, CRM), Supply Chain (purchasing, suppliers), Manufacturing (BOM, work orders, quality), Project Management, Reporting/KPI dashboards and Document/Email management.

The system adds real-time signal over SignalR (chat, notifications, dashboards), background services for email/notification/sync processing, and a layered repository + interceptor data pipeline over EF Core with SQL Server (17 migrations) and Docker Compose orchestration.

### 🎯 System Objectives

| Objective | Description |
|-----------|-------------|
| 🧩 **Modular domains** | 17 business areas as cohesive bounded contexts |
| 🔐 **Secure API** | JWT bearer validation with role-based access policies |
| ⚡ **Real-time** | SignalR hubs for chat, notifications and live dashboards |
| 🔄 **Background jobs** | Email, notification and sync processing services |
| 📊 **Reporting** | KPI dashboards, reports and scheduled reporting |
| 🐳 **Ops-ready** | Docker Compose, health checks, structured logging (Serilog) |

---

</details>

## 🏗️ System Architecture

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Module Diagram

```mermaid
flowchart TB
    subgraph WEB["🌐 ERP.Web"]
        CTRL["36 Controllers\nREST API"]
        HUBS["SignalR Hubs\nChat/Dashboard/Notification"]
        BG["BackgroundServices\nEmail/Notification/Sync"]
    end
    subgraph APP["🧩 ERP.Application"]
        SVC["Application services + Mapster DTOs"]
    end
    subgraph DOM["📦 ERP.Domain"]
        ENT["Entities (121) + ValueObjects + Enums + Domain Events"]
        IF["Interfaces"]
    end
    subgraph INF["🗄️ ERP.Infrastructure"]
        DB["ApplicationDbContext (EF Core)"]
        REPO["Repositories"]
        MIG["Migrations (17)"]
        SVC2["Infrastructure services"]
    end
    subgraph DB["🐘 Data"]
        PG[("SQL Server")]
    end
    CTRL --> SVC --> IF
    SVC --> DOM
    INF --> DOM
    DB --> MIG
    MIG --> PG
    BG --> SVC
```

The Web layer orchestrates Application services; Infrastructure implements the Domain interfaces with EF Core and interceptors; SQL Server stores the schema defined by 17 EF migrations.

---

</details>

## 🛠️ Technology Stack

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

<table>
<thead>
<tr><th>Layer</th><th>Technology</th><th>Version</th><th>Purpose</th></tr>
</thead>
<tbody>
<tr><td><strong>🧠 Language</strong></td><td>C#</td><td>NET 10</td><td>All application logic — 930 files</td></tr>
<tr><td><strong>🌐 Web</strong></td><td>ASP.NET Core</td><td>8.0</td><td>REST API + hosting</td></tr>
<tr><td><strong>🗄️ Data</strong></td><td>EF Core</td><td>10.0.15</td><td>ORM, 17 migrations</td></tr>
<tr><td><strong>🔐 Auth</strong></td><td>JWT bearer</td><td>10.0.15</td><td>Roles, permissions, tokens</td></tr>
<tr><td><strong>⚡ Real-time</strong></td><td>SignalR</td><td>Built-in</td><td>4 hubs</td></tr>
<tr><td><strong>📊 Mapping</strong></td><td>Mapster</td><td>7.4.0</td><td>DTO mapping</td></tr>
<tr><td><strong>🧪 Tests</strong></td><td>xUnit</td><td>8.0</td><td>309 tests (unit + integration)</td></tr>
<tr><td><strong>🪵 Logging</strong></td><td>Serilog</td><td>7.0</td><td>Console + file sinks</td></tr>
<tr><td><strong>🐳 Ops</strong></td><td>Docker Compose</td><td>—</td><td>SQL Server + app orchestration</td></tr>
<tr><td><strong>⛔ Rate limit</strong></td><td>AspNetCoreRateLimit</td><td>5.0.0</td><td>API throttling</td></tr>
</tbody>
</table>

---

</details>

## 🎨 Design Patterns Applied

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| Pattern | Where | Rationale |
|---------|-------|-----------|
| 🧱 **Domain-Driven (Layered)** | Domain / Application / Infrastructure / Web | Clear boundaries per bounded context |
| 🗄️ **Repository** | `Repositories/` in Infrastructure | Data-access abstraction over EF Core |
| 🔁 **Unit of Work** | `ApplicationDbContext` | Consistent transactions across aggregates |
| 🔦 **Interceptors** | `Interceptors/` | Cross-cutting EF behaviours (audit, soft-delete) |
| 📦 **DTO + Mapster** | Application layer | Decouples API contracts from entities |
| 🎛️ **Background Service** | `ERP.Web/BackgroundServices` | Email/notification/sync worker processing |
| 🕸️ **Hub pattern** | `ERP.Web/Hubs` | Real-time push via SignalR |

---

</details>

## 📁 Project Structure

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

```
dotnet-erp-system/
├── 📂 ERP.Domain/               # Entities, ValueObjects, Enums, Events, Interfaces
├── 📂 ERP.Application/          # Application services, use cases, DTOs
├── 📂 ERP.Infrastructure/       # DbContext, Repositories, Migrations, Interceptors, Services
├── 📂 ERP.Web/                  # Controllers, Hubs, BackgroundServices, Middleware, Filters
├── 📂 ERP.Tests/                # UnitTests, IntegrationTests, Factories
├── 📄 ERP.sln
├── 📄 Dockerfile & docker-compose.yml
└── 📄 README.md / README_PT.md / README_ES.md
```

The `ERP.Domain/Entities` layer is organized per business area: Finance, HR, Inventory, Manufacturing, Sales, SupplyChain, CRM, ProjectManagement, Reporting, Notification, DocumentManagement, Email, Integration, Settings, UserManagement.

---

</details>

## 📦 System Modules

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### 🧩 Domain Areas

| Area | Examples |
|------|----------|
| 💰 **Finance** | Ledger, Accounts, Journal Entries, Budgets, Taxes, Assets, Depreciation |
| 👥 **HR** | Employees, Payroll, Attendance, Performance, Training, Benefits |
| 📦 **Inventory** | Products, Stock, Warehouses, Batches, Serial Numbers |
| 🛒 **Sales** | Sales Orders, Quotations, Customers, Commission, Targets |
| 🔗 **Supply Chain** | Purchase Orders, Goods Receipts, Suppliers, Purchase Invoices |
| 🏭 **Manufacturing** | BOM, Work Orders, Work Centers, Quality Control |
| 📋 **Projects** | Projects, Milestones, Tasks, Resources, Time Entries |
| 📊 **Reporting** | Dashboards, KPI, Reports, Schedules, Widgets |
| 📄 **Docs & Email** | Documents, Templates, Email Queue/Templates |

### 🌐 Web & Real-Time

| Component | Purpose |
|-----------|---------|
| `Controllers` (36) | REST endpoints for every domain + admin |
| `Hubs` (4) | Chat, Notification, Dashboard, Real-time reporting |
| `BackgroundServices` (3) | Email, Notification, Sync processing workers |
| `Middleware` / `Filters` / `HealthChecks` | Cross-cutting pipeline |

---

</details>

## 💼 Business Rules

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| # | Rule | Enforcement |
|---|------|-------------|
| BR-01 | Only authorized roles may access restricted endpoints | `[Authorize]` + role/permission filters |
| BR-02 | Financial entries must balance through the general ledger | Domain validation on journals |
| BR-03 | Inventory movements update stock in one transaction | EF Core Unit of Work |
| BR-04 | Work orders consume BOM materials consistently | Manufacturing aggregate invariants |
| BR-05 | Audit trail records who changed business data | `AuditTrail` entity + EF interceptors |

---

</details>

## ✅ Functional Requirements

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| ID | Requirement | Priority | Status |
|----|-------------|----------|--------|
| **RF-01** | Manage finance, budgets, journal entries and taxes | 🔴 High | ✅ Implemented |
| **RF-02** | Manage HR: employees, payroll, performance, training | 🔴 High | ✅ Implemented |
| **RF-03** | Manage inventory, products and warehouses | 🔴 High | ✅ Implemented |
| **RF-04** | Process sales orders, quotations and CRM leads | 🔴 High | ✅ Implemented |
| **RF-05** | Manage purchase orders and suppliers | 🔴 High | ✅ Implemented |
| **RF-06** | Run manufacturing: work orders, BOM, quality control | 🟡 Medium | ✅ Implemented |
| **RF-07** | Real-time chat, notifications and dashboards via SignalR | 🟡 Medium | ✅ Implemented |
| **RF-08** | Scheduled reporting and KPI dashboards | 🟡 Medium | ✅ Implemented |
| **RF-09** | User, role and permission management | 🔴 High | ✅ Implemented |

---

</details>

## ⚡ Non-Functional Requirements

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| ID | Category | Requirement | Target |
|----|----------|-------------|--------|
| **RNF-01** | 🔐 Security | Role/permission-based API access | JWT bearer policies |
| **RNF-02** | 📈 Scalability | Background processing decoupled from requests | BackgroundServices |
| **RNF-03** | 📊 Observability | Structured logging + health checks | Serilog + HealthChecks |
| **RNF-04** | 📱 Robustness | Rate-limited, filtered API | AspNetCoreRateLimit |
| **RNF-05** | 🧱 Maintainability | Layered, testable design | 309 tests |

---

</details>

## 🗄️ Data Model

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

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

The relational schema is managed by EF Core with 17 migrations (`ERP.Infrastructure/Migrations`) and includes auditing entities and cross-domain value objects.

---

</details>

## 🔄 System Flows

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

```mermaid
flowchart TD
    C[Client] -->|"POST /api/sales-orders"| AUTH[JWT auth middleware]
    AUTH -->|validated| CTRL[Controller]
    CTRL --> SVC[Application service]
    SVC --> REPO[Repository + DbContext]
    REPO --> TX{Commit?}
    TX -- ok --> EVENT[Domain event / notification]
    EVENT --> HUB[SignalR push to clients]
    TX -- fail --> ERR[400/500 response]

    style C fill:#512BD4,color:#fff
    style HUB fill:#2E7D32,color:#fff
    style ERR fill:#B71C1C,color:#fff
```

---

</details>

## 🔐 Security

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Implemented Controls

| Control | Implementation |
|---------|---------------|
| 🔑 **Authentication** | JWT bearer tokens from a configured trusted issuer; this API does not currently issue credentials |
| 🚦 **Authorization** | Roles (`RolesController`) + permission/group filters |
| 🛡️ **Password hashing** | PBKDF2 helper exists but is not connected to a local login flow |
| ⏱️ **Rate limiting** | AspNetCoreRateLimit in the web host |
| 🪵 **Audit trail** | `AuditTrail` entity records user actions |

### Known Security Limitations

| Limitation | Risk | Mitigation path |
|------------|------|-----------------|
| 🔐 **Permissions granularity** | RBAC breadth vs. depth | Review role seeds per domain area |
| 🌐 **CORS config** | Depends on deployment | Tighten allowed origins for production |

---

</details>

## 🚀 Installation & Execution

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

### Prerequisites

```bash
dotnet --version          # .NET 10 SDK
docker --version          # for the compose stack
```

### Run with Docker Compose

```bash
docker-compose up --build
```

### Run locally

```bash
dotnet restore
dotnet ef database update --project ERP.Infrastructure --startup-project ERP.Web
dotnet run --project ERP.Web
```

---

</details>

## 🧪 Automated Tests

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

`ERP.Tests` (309 files) combines unit and integration testing:

```bash
dotnet test
```

- `UnitTests/` — service and domain behaviour in isolation
- `IntegrationTests/` — repository and controller flows with a real database
- `Factories/` — shared test data factories

---

</details>

## 📊 Metrics & Monitoring

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| Metric | Value |
|--------|-------|
| C# files | 930 |
| Controllers | 36 |
| Entities | 121 |
| EF migrations | 17 |
| Tests | 309 |
| SignalR hubs | 4 |

Health checks (`ERP.Web/HealthChecks`) expose liveness/readiness endpoints; Serilog writes structured logs to console and file sinks.

---

</details>

## ⚠️ Known Limitations

<details>
<summary>▶️ <strong>Click to expand / collapse this section</strong></summary>

| Category | Issue | Status |
|----------|-------|--------|
| 🎛️ **Frontend** | Backend-only; no bundled SPA/UI | ⚠️ Open — API consumers expected |
| 🧪 **Coverage depth** | Broad modules, tests could go deeper per area | ⚠️ Open — expand BDD specs |

</details>

---

<div align="center">

---

### 🧩 dotnet-erp-system

*Seventeen business domains, one JWT-secured API*

[![.NET](https://img.shields.io/badge/Powered%20by-ASP.NET%20Core%2010-512BD4?style=flat-square&logo=dotnet&logoColor=white)]()
[![EF](https://img.shields.io/badge/Data-EF%20Core%20%2B%20SQL%20Server-83B81A?style=flat-square&logo=microsoftsqlserver&logoColor=white)]()

<br/>

```
"Every department, one coherent backend."
```

</div>
