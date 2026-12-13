# Auditoria de seguranca — dotnet-erp-system

**Data:** 01/12/2026  
**Escopo:** snapshot com 953 caminhos; 934 arquivos de codigo, 17 arquivos de texto e 2 amostras de texto. O inventario marcou todos os 953 caminhos como leitura completa. Foram feitas varreduras estaticas por camada, revisao manual das rotas, autenticacao, configuracao, persistencia, arquivos, integracoes, workflows e componentes sensiveis. A cobertura por caminho esta em [`docs/AUDIT_FILE_COVERAGE.tsv`](docs/AUDIT_FILE_COVERAGE.tsv).

## Reconhecimento

```text
LANGUAGE:       C#
RUNTIME:        .NET 10
FRAMEWORK:      ASP.NET Core MVC; EF Core 10
ARCHITECTURE:   API em camadas (Web, Application, Domain, Infrastructure)
PERSISTENCE:    SQL Server
ASYNC MODEL:    async/await em I/O de HTTP e persistencia
TEST SETUP:     xUnit; testes presentes, nao executados nesta auditoria
FRONTEND:       nenhum identificado
MESSAGING:      nenhum broker ativo identificado
ML/DATA:        nenhum pipeline ML/analytics identificado
ACTIVE DOMAINS: API, persistencia, integracao, seguranca, DevOps
```

## Resultado

- **CRITICAL:** 0
- **HIGH corrigidos:** 8
- **HIGH conhecidos em aberto:** 0
- **MEDIUM corrigidos:** 6
- **MEDIUM/LOW em backlog:** detalhados abaixo

O repositorio passou a exigir JWT em todas as rotas de negocio, com politica de papel por area. `/health` e a unica rota anonima e agora retorna somente estado operacional. Segredos e credenciais de banco deixaram de ter valores padrao versionados. O target foi atualizado para .NET 10.0.15 porque .NET 8 encerrou suporte em 10/11/2026; a politica oficial lista .NET 10 LTS como ativo ate 14/11/2028. [Ciclo de vida oficial do .NET](https://learn.microsoft.com/en-us/lifecycle/products/microsoft-net-and-net-core).

## Achados HIGH corrigidos

| ID | Achado | Correcao |
|---|---|---|
| DTE-H01 | As rotas de negocio nao exigiam autenticacao, apesar da validacao JWT estar registrada. | `AddCustomAuthentication` agora define politica fallback autenticada; os 35 controladores de negocio receberam politicas de papel. Apenas health checks permitem acesso anonimo. A Microsoft documenta esse fallback como forma segura de proteger endpoints sem metadados explicitos. [Authorization policies](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-10.0). |
| DTE-H02 | `Jwt:Key` tinha valor placeholder versionado e permitia falsificar tokens se usado em producao. | O valor foi removido. A inicializacao e os helpers agora exigem chave configurada fora do repositorio com pelo menos 32 bytes; emissor, audience e assinatura sao validados. |
| DTE-H03 | O Compose continha senha fixa de `sa` e publicava SQL Server em todas as interfaces; Staging/Production tambem continham strings de conexao com senha. | Compose exige `ERP_DB_SA_PASSWORD` e `ERP_JWT_SIGNING_KEY`, limita portas a `127.0.0.1`; strings de conexao de Staging/Production estao vazias e a configuracao falha se nao forem fornecidas pelo ambiente. |
| DTE-H04 | Endpoints de notificacao aceitavam `userId` arbitrario e permitiam ler notificacoes de terceiros ou marcar IDs sem verificar titularidade. | Leitura e marcacao de lote comparam o ID de rota com o claim autenticado; marcacao individual so atualiza notificacao pertencente ao usuario autenticado. |
| DTE-H05 | Aplicacao, imagens Docker e CI usavam .NET 8, fora de suporte na data da auditoria. | Projetos, pacotes Microsoft, imagens Docker e workflow foram alinhados a .NET/EF Core 10.0.15. A atualizacao ainda nao passou por build neste turno. |
| DTE-H06 | A leitura estatica encontrou bloqueios de compilacao: contexto Identity incompatível com a entidade customizada; tipo JWT inexistente; propriedades de auditoria divergentes; controlador de integracao apontando para interface/metodos inexistentes; extensoes de Redis/API versioning sem dependencias; comandos DTO usados pela Web excluidos do projeto; classe de middleware duplicada; e 87 nomes de classes de teste duplicados. | O contexto usa `DbContext` coerente com as entidades existentes; nomes e propriedades foram alinhados; a integracao usa repositorios registrados; verificacoes de saude usam `AddDbContextCheck`; helpers nao utilizados que dependiam de pacotes ausentes foram removidos; DTOs de comando voltaram a compilar e o tipo de linha duplicado foi renomeado; a duplicata de middleware foi removida; classes de teste repetidas receberam nomes unicos sem mudar seus corpos. Nenhum build ou teste foi executado. |
| DTE-H07 | Bind direto de entidades em clientes, fornecedores, documentos, dashboards e relatorios permitia alterar estado, campos financeiros, proprietarios, navegacoes e dados de banco. A listagem de fornecedores/clientes tambem retornava campos financeiros/bancarios a papeis operacionais. | Entradas foram substituidas por DTOs permitidos; estado inicial e proprietario sao definidos no servidor; saldos, limites, auditoria, relacoes e dados bancarios nao sao aceitos como entrada operacional nem devolvidos nesses endpoints. Documentos iniciam em Draft e o cliente nao pode enviar status Approved. Sistemas externos retornam campos selecionados, sem API keys/tokens e payloads de sincronizacao. |
| DTE-H08 | O criador podia aprovar o proprio documento, lancamento, pedido de compra ou pedido de venda; auditoria gravava sempre `system`. | Endpoints passam o claim do aprovador; services rejeitam autoaprovacao. `ICurrentUserProvider` preenche `CreatedBy`/`UpdatedBy` com o claim e usa `system` somente em operacoes sem usuario HTTP. |

## MEDIUM corrigidos

1. CORS deixou de aceitar qualquer origem e agora depende da lista `Cors:AllowedOrigins`.
2. O rate limiter customizado guardava um bucket permanente por IP; ele foi removido em favor do middleware AspNetCoreRateLimit ja configurado.
3. Respostas de erro nao devolvem mensagens/paths de excecoes.
4. Caminhos de armazenamento e nomes de templates de email sao confinados aos diretorios configurados.
5. Valores interpolados em templates HTML de email sao escapados.
6. Comparacao de hash de senha usa `CryptographicOperations.FixedTimeEquals`.

## Impacto de compatibilidade e migracao

As correcoes de autorizacao e DTO alteram o contrato observado: chamadas de negocio sem token passam a receber 401/403; campos de titularidade/estado enviados pelo cliente sao ignorados ou rejeitados; respostas de clientes/fornecedores deixam de expor dados financeiros e bancarios. Antes do rollout, clientes devem adotar tokens do emissor configurado e os contratos reduzidos em staging. Se consumidores legados precisarem de transicao, publique uma versao de API com DTOs reduzidos, migre consumidores, monitore uso da versao antiga e remova-a depois; nao reabra campos sensiveis nem rotas anonimas durante a transicao.

## Backlog MEDIUM/LOW

- Nao existe fluxo local completo de login/refresh nem autoridade JWT configurada. A API espera token emitido por sistema confiavel com a mesma chave simetrica, issuer e audience configurados; o helper de geracao de token nao esta ligado a uma rota de login.
- `EncryptionService` usa PBKDF2-SHA256 com 10.000 iteracoes e possui cifragem AES-CBC sem autenticacao, derivando a chave por padding/truncamento. O servico nao tem usos encontrados; migrar para `PasswordHasher`/formato versionado e AES-GCM antes de conectar a dados existentes.
- `FileStorageService` ainda nao aplica `MaxFileSizeBytes` nem `AllowedExtensions`; nao foi encontrado endpoint web que exponha upload/download. Aplicar limites e allowlist antes de publicar essa capacidade.
- `IntegrationService` aceita URL e cabecalhos como argumentos, sem allowlist de host/esquema ou protecao contra SSRF. O controlador auditado usa repositorios e nao chama esse cliente atualmente.
- Rate limiting permanece em memoria por instancia; replicas podem aplicar limites independentes. Avaliar store distribuido se o servico escalar horizontalmente.
- Listagens de varias areas retornam colecoes sem paginacao, e nao ha filtros de tenant/ownership globais. Confirmar requisito multiempresa e adicionar escopo por usuario/empresa antes de usar os dados entre tenants.
- Pacotes nao Microsoft continuam sem lockfile/assinaturas; o workflow ja possui scan de vulnerabilidades, mas ele nao foi executado nesta auditoria. Fixar actions por SHA e revisar resultados de `dotnet list package --vulnerable`.
- A verificacao de hash PBKDF2 foi fortalecida em tempo constante, mas iteracoes e formato legado continuam pendentes de migracao.

## AUDIT SUMMARY

Os HIGH estao contados uma unica vez por dominio primario. O total MEDIUM inclui 6 corrigidos e 8 em backlog; LOW e NIT nao tiveram achados confirmados nesta revisao estatica.

| Domain | CRITICAL | HIGH | MEDIUM | LOW | NIT | Status |
|---|---:|---:|---:|---:|---:|---|
| 1. Coding Principles & Smells | 0 | 0 | 0 | 0 | 0 | Coberto |
| 2. SOLID, GRASP & OOP | 0 | 0 | 0 | 0 | 0 | Coberto |
| 3. Functional Programming | 0 | 0 | 0 | 0 | 0 | Coberto |
| 4. Refactoring | 0 | 0 | 0 | 0 | 0 | Coberto |
| 5. Package & Component Principles | 0 | 0 | 0 | 0 | 0 | Coberto |
| 6. Design Patterns (GoF) | 0 | 0 | 0 | 0 | 0 | Coberto |
| 7. Concurrency Patterns & PoEAA | 0 | 0 | 0 | 0 | 0 | Coberto |
| 8. Architecture Principles/Styles | 0 | 1 | 0 | 0 | 0 | Camadas e compilacao estaticamente revistas |
| 9. DDD Strategic & Tactical | 0 | 1 | 1 | 0 | 0 | Autoria/ownership; escopo de tenant pendente |
| 10. Enterprise Integration | 0 | 0 | 1 | 0 | 0 | Validacao de destino SSRF pendente |
| 11. API Design | 0 | 1 | 2 | 0 | 0 | Auth/DTO corrigidos; erros e paginacao |
| 12. Database Principles | 0 | 1 | 0 | 0 | 0 | Segredos externalizados |
| 13. Security & OWASP | 0 | 1 | 4 | 0 | 0 | Tres MEDIUM corrigidos; limites de upload pendentes |
| 14. Auth, AuthZ & Cryptography | 0 | 2 | 3 | 0 | 0 | Uma MEDIUM corrigida; autoridade e formato criptografico pendentes |
| 15. Performance & Scalability | 0 | 0 | 1 | 0 | 0 | Rate limiting distribuido pendente |
| 16. Concurrency & Parallelism | 0 | 0 | 1 | 0 | 0 | Estado ilimitado local removido |
| 17. Testing Principles | 0 | 0 | 0 | 0 | 0 | Estrutura revista; suite nao executada |
| 18. DevOps, SRE, 12-Factor, Microservices | 0 | 1 | 1 | 0 | 0 | Runtime corrigido; lockfiles/SHA pendentes |
| 19. Frontend, Web Perf & A11y | 0 | 0 | 0 | 0 | 0 | N/A: API sem frontend |
| 20. Observability, Data & ML | 0 | 0 | 0 | 0 | 0 | Sem pipeline ML/data ativo identificado |
| **TOTAL** | **0** | **8** | **14** | **0** | **0** | **GOOD com backlog MEDIUM** |

### Fixed this session

- DTE-H01 — Auth/AuthZ — HIGH corrigido: fallback autenticado e politicas por papel.
- DTE-H02 — Auth/AuthZ/Cryptography — HIGH corrigido: chave JWT validada e segredos removidos do repositorio.
- DTE-H03 — Database/Security — HIGH corrigido: senha fixa removida e conexoes de producao externalizadas.
- DTE-H04 — Security/OWASP — HIGH corrigido: verificacao de ownership em notificacoes.
- DTE-H05 — DevOps — HIGH corrigido: atualizacao para runtime suportado.
- DTE-H06 — Architecture — HIGH corrigido: bloqueios estaticos de compilacao e tipos duplicados resolvidos.
- DTE-H07 — API/Security — HIGH corrigido: DTOs de entrada/saida e atribuicao server-side.
- DTE-H08 — DDD/AuthZ — HIGH corrigido: autoaprovacao bloqueada e ator de auditoria registrado.
- Seis MEDIUM corrigidos: CORS, rate limiter local sem limite de estado, respostas de erro, confinamento de paths, codificacao HTML e comparacao constante de hash.

### Remaining Backlog (priority order)

1. Configurar emissor de identidade e fluxo de token/refresh — Auth/AuthZ — MEDIUM — M.
2. Migrar o formato legado de senha/cifra para hashing com custo atual e AES-GCM versionado — Cryptography — MEDIUM — M.
3. Validar esquema/host/IP de destino no cliente de integracao — Enterprise Integration/SSRF — MEDIUM — M.
4. Aplicar ownership por tenant e paginacao nas listagens — DDD/API — MEDIUM — M.
5. Aplicar tamanho maximo e extensoes permitidas antes de expor upload — Security — MEDIUM — S.
6. Usar store distribuido de rate limiting se houver replicas — Scalability — MEDIUM — M.
7. Fixar dependencias/actions e revisar o resultado do scan SCA — DevOps — MEDIUM — S.

Propostas de codigo para os MEDIUM: rejeitar destino HTTP salvo se HTTPS e host estiver na allowlist; rejeitar upload quando `Length > MaxFileSizeBytes` ou extensao nao estiver na allowlist; usar `PasswordHasher<TUser>` e envelope versionado com `AesGcm`; filtrar cada consulta com o tenant do claim e cursor ordenado com `Take(pageSize + 1)`; trocar store local por store distribuido; configurar actions por SHA e lockfile. A decisao de provedor de identidade e rollout de contrato depende do ambiente de implantacao.

### Three things this codebase does well

1. Mantem camadas Web, Application, Domain e Infrastructure reconheciveis.
2. Usa EF Core e repositorios, sem SQL dinamico ou execucao de processo externo encontrados na revisao.
3. Possui workflow de CI com build/test/format e scan de vulnerabilidades configurados.

### Top systemic risk

Antes das correcoes, a API tinha controles de JWT/papeis registrados sem exigir autenticacao nas rotas e aceitava entidades do cliente em varios writes. Isso permitia acesso anonimo ou alteracao de propriedade/estado/dados financeiros conforme o endpoint. As novas politicas e DTOs reduzem esse risco; clientes e provedores de token ainda precisam ser migrados antes do rollout.

### Architecture health

**GOOD** — riscos HIGH identificados foram corrigidos estaticamente e as fronteiras de camadas estao preservadas; o backlog MEDIUM e a ausencia de build/teste deixam a atualizacao sem validacao de runtime.

## Cobertura e estado local

- Inventario inicial: 953 caminhos, todos marcados `read=full`; 934 codigo, 17 texto, 2 texto de amostra. A arvore atual tem 955 arquivos; o indice tem 956 linhas de caminho incluindo o arquivo removido e os tres arquivos novos.
- Arquivos existentes antes da auditoria foram preservados: `ERP.Infrastructure/Services/PDF/PDFService.cs`, `ERP.Tests/UnitTests/Services/HashSetOperationsTests.cs`, `README*.md`, `.github/workflows/ci.yml` e `CLAUDE.md`. As alteracoes preexistentes em `PDFService.cs` e `HashSetOperationsTests.cs` nao foram revertidas.
- `ERP.Web/Middleware/RateLimitingMiddleware.cs` foi removido por manter estado ilimitado por IP; o middleware AspNetCoreRateLimit configurado passou a ser utilizado.
- Validacoes estaticas realizadas: JSON de `appsettings*.json`, XML dos `.csproj`, cobertura de metadados de autorizacao em 36 controladores, scan conservador de nomes de tipos publicos e referencias de configuracao. Nao houve build, restore, teste, deploy ou chamada a servicos externos.
- O indice lista cada caminho do snapshot e registra tamanho/hash atuais; as novas paginas e o contrato de usuario tambem estao indexados. O registro do indice informa seu tamanho, mas deixa o proprio hash em branco para evitar autorreferencia.

