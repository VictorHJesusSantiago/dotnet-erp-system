<div align="center">

**🌐 Choose Language / Selecione o Idioma / Elija el Idioma**

[![🇺🇸 English](https://img.shields.io/badge/🇺🇸%20English-README.md-005CA5?style=for-the-badge)](README.md)&nbsp;&nbsp;&nbsp;[![🇧🇷 Português](https://img.shields.io/badge/🇧🇷%20Português-README__PT.md-009C3B?style=for-the-badge)](README_PT.md)&nbsp;&nbsp;&nbsp;[![🇪🇸 Español](https://img.shields.io/badge/🇪🇸%20Español-Actual-C60B1E?style=for-the-badge)](README_ES.md)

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
           Sistema de Planificación de Recursos Empresariales (ASP.NET Core)
```

---

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET](https://img.shields.io/badge/ASP.NET%20Core-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)]()
[![EF Core](https://img.shields.io/badge/EF%20Core-10.0.15-83B81A?style=for-the-badge&logo=entityframework&logoColor=white)]()
[![JWT](https://img.shields.io/badge/JWT%20Bearer-10.0.15-FF6B35?style=for-the-badge)]()
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-4169E1?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)]()
[![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=for-the-badge&logo=docker&logoColor=white)]()
[![Licencia](https://img.shields.io/badge/Licencia-Educativa-8B5CF6?style=for-the-badge)]()
[![Estado](https://img.shields.io/badge/Estado-Confiable-10B981?style=for-the-badge&logo=checkmarx&logoColor=white)]()

<br/>

> **Un backend ERP empresarial completo en estilo DDD sobre ASP.NET Core 10**
> que cubre finanzas, RRHH, inventario, ventas, CRM, manufactura, proyectos y reportes detrás de una API REST protegida por JWT.

<br/>

![Archivos C#](https://img.shields.io/badge/Archivos%20C%23-930-512BD4?style=flat-square)
![Controllers](https://img.shields.io/badge/Controllers-36-10B981?style=flat-square)
![Entidades](https://img.shields.io/badge/Entidades-121-FF6B35?style=flat-square)
![Pruebas](https://img.shields.io/badge/Pruebas-309-8B5CF6?style=flat-square)
![Hubs](https://img.shields.io/badge/Hubs%20SignalR-4-FCC624?style=flat-square)

</div>

---

## 📑 Tabla de Contenidos

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

<table>
<tr>
<td valign="top" width="50%">

**🏗️ Sistema**
- [Visión General](#-visión-general)
- [Arquitectura del Sistema](#-arquitectura-del-sistema)
- [Stack Tecnológico](#-stack-tecnológico)
- [Patrones de Diseño](#-patrones-de-diseño-aplicados)
- [Estructura del Proyecto](#-estructura-del-proyecto)

**📦 Módulos**
- [Áreas de Dominio](#-áreas-de-dominio)
- [Web & Tiempo Real](#-web--tiempo-real)

</td>
<td valign="top" width="50%">

**💼 Negocio**
- [Reglas de Negocio](#-reglas-de-negocio)
- [Requisitos Funcionales](#-requisitos-funcionales)
- [Requisitos No Funcionales](#-requisitos-no-funcionales)

**🔐 Seguridad & Operaciones**
- [Modelo de Datos](#-modelo-de-datos)
- [Flujos del Sistema](#-flujos-del-sistema)
- [Seguridad](#-seguridad)
- [Instalación & Ejecución](#-instalación--ejecución)
- [Pruebas Automatizadas](#-pruebas-automatizadas)
- [Métricas & Monitoreo](#-métricas--monitoreo)
- [Limitaciones Conocidas](#-limitaciones-conocidas)

</td>
</tr>
</table>

---

</details>

## 🌟 Visión General

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

**dotnet-erp-system** es un backend ERP moderno construido como una solución ASP.NET Core 10 en estilo Clean/DDD. Dividido en cinco proyectos — `ERP.Domain`, `ERP.Application`, `ERP.Infrastructure`, `ERP.Web` y `ERP.Tests` — expone una API REST que valida tokens JWT firmados y aplica políticas por rol con 36 controllers y ~121 entidades de dominio que cubren 17 áreas de negocio: Finanzas (libro mayor, presupuestos, impuestos, activos), RRHH (empleados, nómina, desempeño, capacitación), Inventario y Almacenamiento, Ventas (pedidos, cotizaciones, CRM), Cadena de Suministro (compras, proveedores), Manufactura (BOM, órdenes de trabajo, calidad), Gestión de Proyectos, Paneles KPI/Reportes y Gestión de Documentos/Correo.

El sistema añade tiempo real vía SignalR (chat, notificaciones, paneles), servicios en segundo plano para procesamiento de correo/notificación/sincronización, y un pipeline de datos en capas con repositorios e interceptores sobre EF Core con SQL Server (17 migraciones) y orquestación con Docker Compose.

### 🎯 Objetivos del Sistema

| Objetivo | Descripción |
|----------|-------------|
| 🧩 **Dominios modulares** | 17 áreas de negocio como contextos limitados cohesivos |
| 🔐 **API segura** | Validación JWT bearer con políticas de acceso por rol |
| ⚡ **Tiempo real** | Hubs SignalR para chat, notificaciones y paneles en vivo |
| 🔄 **Jobs en segundo plano** | Servicios de correo, notificación y sincronización |
| 📊 **Reportes** | Paneles KPI, reportes y reportes programados |
| 🐳 **Listo para ops** | Docker Compose, health checks, logs estructurados (Serilog) |

---

</details>

## 🏗️ Arquitectura del Sistema

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

### Diagrama de Módulos

```mermaid
flowchart TB
    subgraph WEB["🌐 ERP.Web"]
        CTRL["36 Controllers\nAPI REST"]
        HUBS["Hubs SignalR\nChat/Dashboard/Notificación"]
        BG["BackgroundServices\nCorreo/Notificación/Sync"]
    end
    subgraph APP["🧩 ERP.Application"]
        SVC["Servicios de aplicación + DTOs Mapster"]
    end
    subgraph DOM["📦 ERP.Domain"]
        ENT["Entidades (121) + ValueObjects + Enums + Eventos de Dominio"]
        IF["Interfaces"]
    end
    subgraph INF["🗄️ ERP.Infrastructure"]
        DB["ApplicationDbContext (EF Core)"]
        REPO["Repositorios"]
        MIG["Migraciones (17)"]
        SVC2["Servicios de infraestructura"]
    end
    subgraph DB["🐘 Datos"]
        PG[("SQL Server")]
    end
    CTRL --> SVC --> IF
    SVC --> DOM
    INF --> DOM
    DB --> MIG
    MIG --> PG
    BG --> SVC
```

La capa Web orquesta los servicios de aplicación; la Infraestructura implementa las interfaces de Dominio con EF Core e interceptores; SQL Server almacena el esquema definido por las 17 migraciones de EF.

---

</details>

## 🛠️ Stack Tecnológico

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

<table>
<thead>
<tr><th>Capa</th><th>Tecnología</th><th>Versión</th><th>Finalidad</th></tr>
</thead>
<tbody>
<tr><td><strong>🧠 Lenguaje</strong></td><td>C#</td><td>NET 10</td><td>Toda la lógica — 930 archivos</td></tr>
<tr><td><strong>🌐 Web</strong></td><td>ASP.NET Core</td><td>8.0</td><td>API REST + hosting</td></tr>
<tr><td><strong>🗄️ Datos</strong></td><td>EF Core</td><td>10.0.15</td><td>ORM, 17 migraciones</td></tr>
<tr><td><strong>🔐 Auth</strong></td><td>JWT bearer</td><td>10.0.15</td><td>Roles, permisos, tokens</td></tr>
<tr><td><strong>⚡ Tiempo real</strong></td><td>SignalR</td><td>Integrado</td><td>4 hubs</td></tr>
<tr><td><strong>📊 Mapeo</strong></td><td>Mapster</td><td>7.4.0</td><td>Mapeo de DTOs</td></tr>
<tr><td><strong>🧪 Pruebas</strong></td><td>xUnit</td><td>8.0</td><td>309 pruebas (unit + integración)</td></tr>
<tr><td><strong>🪵 Logging</strong></td><td>Serilog</td><td>7.0</td><td>Sinks consola + archivo</td></tr>
<tr><td><strong>🐳 Ops</strong></td><td>Docker Compose</td><td>—</td><td>Orquestación SQL Server + app</td></tr>
<tr><td><strong>⛔ Rate limit</strong></td><td>AspNetCoreRateLimit</td><td>5.0.0</td><td>Limitador de API</td></tr>
</tbody>
</table>

---

</details>

## 🎨 Patrones de Diseño Aplicados

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

| Patrón | Dónde | Justificación |
|--------|-------|---------------|
| 🧱 **Domain-Driven (en capas)** | Domain / Application / Infrastructure / Web | Fronteras claras por contexto limitado |
| 🗄️ **Repository** | `Repositories/` en Infrastructure | Abstracción de acceso a datos sobre EF Core |
| 🔁 **Unit of Work** | `ApplicationDbContext` | Transacciones consistentes entre agregados |
| 🔦 **Interceptors** | `Interceptors/` | Comportamientos transversales de EF (auditoría, soft-delete) |
| 📦 **DTO + Mapster** | Capa Application | Desacopla contratos de API de las entidades |
| 🎛️ **Background Service** | `ERP.Web/BackgroundServices` | Trabajadores de correo/notificación/sync |
| 🕸️ **Patrón Hub** | `ERP.Web/Hubs` | Push en tiempo real vía SignalR |

---

</details>

## 📁 Estructura del Proyecto

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

```
dotnet-erp-system/
├── 📂 ERP.Domain/               # Entities, ValueObjects, Enums, Events, Interfaces
├── 📂 ERP.Application/          # Servicios de aplicación, casos de uso, DTOs
├── 📂 ERP.Infrastructure/       # DbContext, Repositories, Migrations, Interceptors, Services
├── 📂 ERP.Web/                  # Controllers, Hubs, BackgroundServices, Middleware, Filters
├── 📂 ERP.Tests/                # UnitTests, IntegrationTests, Factories
├── 📄 ERP.sln
├── 📄 Dockerfile & docker-compose.yml
└── 📄 README.md / README_PT.md / README_ES.md
```

La capa `ERP.Domain/Entities` está organizada por área de negocio: Finance, HR, Inventory, Manufacturing, Sales, SupplyChain, CRM, ProjectManagement, Reporting, Notification, DocumentManagement, Email, Integration, Settings, UserManagement.

---

</details>

## 📦 Módulos del Sistema

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

### 🧩 Áreas de Dominio

| Área | Ejemplos |
|------|----------|
| 💰 **Finanzas** | Libro mayor, Cuentas, Asientos, Presupuestos, Impuestos, Activos |
| 👥 **RRHH** | Empleados, Nómina, Asistencia, Desempeño, Capacitación, Beneficios |
| 📦 **Inventario** | Productos, Stock, Almacenes, Lotes, Números de Serie |
| 🛒 **Ventas** | Pedidos de Venta, Cotizaciones, Clientes, Comisión, Metas |
| 🔗 **Cadena de Suministro** | Órdenes de Compra, Recepciones, Proveedores, Facturas |
| 🏭 **Manufactura** | BOM, Órdenes de Trabajo, Centros de Trabajo, Control de Calidad |
| 📋 **Proyectos** | Proyectos, Hitos, Tareas, Recursos, Tiempo |
| 📊 **Reportes** | Paneles, KPI, Reportes, Programaciones, Widgets |
| 📄 **Docs & Correo** | Documentos, Plantillas, Cola de Correo |

### 🌐 Web & Tiempo Real

| Componente | Finalidad |
|------------|-----------|
| `Controllers` (36) | Endpoints REST para cada dominio + admin |
| `Hubs` (4) | Chat, Notificación, Dashboard, Reportes en tiempo real |
| `BackgroundServices` (3) | Trabajadores de correo, notificación y sync |
| `Middleware` / `Filters` / `HealthChecks` | Pipeline transversal |

---

</details>

## 💼 Reglas de Negocio

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

| # | Regla | Aplicación |
|---|-------|------------|
| BR-01 | Solo roles autorizados acceden a endpoints restringidos | `[Authorize]` + filtros de rol/permiso |
| BR-02 | Los asientos financieros deben cuadran vía libro mayor | Validación de dominio en journals |
| BR-03 | Los movimientos de inventario actualizan stock en una transacción | Unit of Work de EF Core |
| BR-04 | Las órdenes de trabajo consumen materiales BOM de forma consistente | Invariantes del agregado de manufactura |
| BR-05 | La traza de auditoría registra quién cambió datos de negocio | Entidad `AuditTrail` + interceptores EF |

---

</details>

## ✅ Requisitos Funcionales

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

| ID | Requisito | Prioridad | Estado |
|----|-----------|-----------|--------|
| **RF-01** | Gestionar finanzas, presupuestos, asientos e impuestos | 🔴 Alta | ✅ Implementado |
| **RF-02** | Gestionar RRHH: empleados, nómina, desempeño, capacitación | 🔴 Alta | ✅ Implementado |
| **RF-03** | Gestionar inventario, productos y almacenes | 🔴 Alta | ✅ Implementado |
| **RF-04** | Procesar pedidos de venta, cotizaciones y leads CRM | 🔴 Alta | ✅ Implementado |
| **RF-05** | Gestionar órdenes de compra y proveedores | 🔴 Alta | ✅ Implementado |
| **RF-06** | Ejecutar manufactura: órdenes de trabajo, BOM, calidad | 🟡 Media | ✅ Implementado |
| **RF-07** | Chat, notificaciones y paneles en tiempo real vía SignalR | 🟡 Media | ✅ Implementado |
| **RF-08** | Reportes programados y paneles KPI | 🟡 Media | ✅ Implementado |
| **RF-09** | Gestión de usuarios, roles y permisos | 🔴 Alta | ✅ Implementado |

---

</details>

## ⚡ Requisitos No Funcionales

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

| ID | Categoría | Requisito | Objetivo |
|----|-----------|-----------|----------|
| **RNF-01** | 🔐 Seguridad | Acceso a API por rol/permiso | Políticas JWT bearer |
| **RNF-02** | 📈 Escalabilidad | Procesamiento en segundo plano desacoplado de las requests | BackgroundServices |
| **RNF-03** | 📊 Observabilidad | Logs estructurados + health checks | Serilog + HealthChecks |
| **RNF-04** | 📱 Robustez | API limitada y filtrada | AspNetCoreRateLimit |
| **RNF-05** | 🧱 Mantenibilidad | Diseño en capas y testeable | 309 pruebas |

---

</details>

## 🗄️ Modelo de Datos

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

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

El esquema relacional es gestionado por EF Core con 17 migraciones (`ERP.Infrastructure/Migrations`) e incluye entidades de auditoría y value objects transversales a los dominios.

---

</details>

## 🔄 Flujos del Sistema

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

```mermaid
flowchart TD
    C[Cliente] -->|"POST /api/sales-orders"| AUTH[Middleware de auth JWT]
    AUTH -->|validado| CTRL[Controller]
    CTRL --> SVC[Servicio de aplicación]
    SVC --> REPO[Repository + DbContext]
    REPO --> TX{Commit?}
    TX -- ok --> EVENT[Evento de dominio / notificación]
    EVENT --> HUB[Push SignalR a clientes]
    TX -- falla --> ERR[Respuesta 400/500]

    style C fill:#512BD4,color:#fff
    style HUB fill:#2E7D32,color:#fff
    style ERR fill:#B71C1C,color:#fff
```

---

</details>

## 🔐 Seguridad

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

### Controles Implementados

| Control | Implementación |
|---------|----------------|
| 🔑 **Autenticación** | Tokens JWT bearer de un emisor confiable; esta API todavía no emite credenciales |
| 🚦 **Autorización** | Roles (`RolesController`) + filtros de permiso/grupo |
| 🛡️ **Hash de contraseña** | Helper PBKDF2 presente, aún sin flujo de inicio de sesión local integrado |
| ⏱️ **Rate limiting** | AspNetCoreRateLimit en el host web |
| 🪵 **Traza de auditoría** | Entidad `AuditTrail` registra acciones de usuario |

### Limitaciones de Seguridad Conocidas

| Limitación | Riesgo | Ruta de mitigación |
|------------|--------|--------------------|
| 🔐 **Granularidad de permisos** | Ancho vs. profundidad de RBAC | Revisar seeds de roles por área de dominio |
| 🌐 **Config CORS** | Depende del deploy | Restringir origins permitidas en producción |

---

</details>

## 🚀 Instalación & Ejecución

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

### Requisitos previos

```bash
dotnet --version          # SDK .NET 10
docker --version          # para el stack compose
```

### Ejecutar con Docker Compose

```bash
docker-compose up --build
```

### Ejecutar localmente

```bash
dotnet restore
dotnet ef database update --project ERP.Infrastructure --startup-project ERP.Web
dotnet run --project ERP.Web
```

---

</details>

## 🧪 Pruebas Automatizadas

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

`ERP.Tests` (309 archivos) combina pruebas unitarias y de integración:

```bash
dotnet test
```

- `UnitTests/` — comportamiento de servicios y dominio aislados
- `IntegrationTests/` — flujos de repositorio y controller con base real
- `Factories/` — factories compartidas de datos de prueba

---

</details>

## 📊 Métricas & Monitorización

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

| Métrica | Valor |
|---------|-------|
| Archivos C# | 930 |
| Controllers | 36 |
| Entidades | 121 |
| Migraciones EF | 17 |
| Pruebas | 309 |
| Hubs SignalR | 4 |

Los health checks (`ERP.Web/HealthChecks`) exponen endpoints de liveness/readiness; Serilog escribe logs estructurados en sinks de consola y archivo.

---

</details>

## ⚠️ Limitaciones Conocidas

<details>
<summary>▶️ <strong>Haga clic para expandir / contraer esta sección</strong></summary>

| Categoría | Problema | Estado |
|-----------|----------|--------|
| 🎛️ **Frontend** | Solo backend; sin SPA/UI integrada | ⚠️ Abierto — se esperan consumidores de API |
| 🧪 **Profundidad de cobertura** | Módulos amplios; las pruebas pueden profundizar por área | ⚠️ Abierto — ampliar specs BDD |

</details>

---

<div align="center">

---

### 🧩 dotnet-erp-system

*Diecisiete dominios de negocio, una API protegida por JWT*

[![.NET](https://img.shields.io/badge/Powered%20by-ASP.NET%20Core%2010-512BD4?style=flat-square&logo=dotnet&logoColor=white)]()
[![EF](https://img.shields.io/badge/Datos-EF%20Core%20%2B%20SQL%20Server-83B81A?style=flat-square&logo=microsoftsqlserver&logoColor=white)]()

<br/>

```
"Cada departamento, un único backend coherente."
```

</div>
