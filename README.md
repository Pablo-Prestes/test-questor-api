# CaseTestQuestor API

API REST em **.NET 6** para cadastro de **Bancos** e **Boletos**, com cálculo de juros em boletos vencidos, autenticação por token de integração e documentação Swagger.

> Case técnico. O foco é código limpo, camadas bem separadas.

---

## O que a API faz

- **Bancos**: cadastro, listagem de todos e busca por código.
- **Boletos**: cadastro e busca por id. Ao consultar um boleto **vencido**, o valor retorna acrescido do **juros total do banco** (sem cálculo proporcional por dias).
- **Token de acesso**: gera um token com expiração para proteger os cadastros (POST).
- **Erros padronizados**: todo erro segue um envelope único (ver [`docs/CONTRATO-DE-ERROS.md`](docs/CONTRATO-DE-ERROS.md)).

---

## Arquitetura (Clean enxuta)

```
src/
├── CaseTestQuestor.API             → Controllers, Swagger, filtros, Program (composição)
├── CaseTestQuestor.Application      → Services, DTOs, validações, exceções, mapeamento
├── CaseTestQuestor.Domain           → Entidades + regras de negócio + interfaces (núcleo puro)
└── CaseTestQuestor.Infrastructure   → EF Core, repositórios, migrations, acesso a dados
tests/
└── CaseTestQuestor.UnitTests        → testes de Domain e Application (xUnit)
```

Regra de dependência apontando para dentro: **API → Application → Domain ← Infrastructure**.

---

## Como rodar

### Pré-requisitos
- .NET SDK **6.0** (o `global.json` fixa a versão)
- Docker (opcional se quiser se não muda a connection string e seja feliz.)

### Passo a passo

```bash
# 1. Se não tiver o postgress local só subir o container docker e boa.
docker compose up -d

# 2. Restaura a ferramenta dotnet-ef (fixada em 6.0.29)
dotnet tool restore

# 3. Sobe a API — as tabelas do banco são criadas/atualizadas automaticamente no startup
#    (auto-migration).
dotnet run --project src/CaseTestQuestor.API
```

A API sobe em **https://localhost:7034** e o **Swagger** abre em `https://localhost:7034/swagger`.

---

## Banco de dados pode ser qualquer postgress não precisa subir um container desde que tenha local.

A conexão é configurada em **`src/CaseTestQuestor.API/appsettings.json`**:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=3310;Database=casetestquestor;Username=postgres;Password=postgres"
}
```

> Por preferência minha as tabelas/colunas no banco ficam em **snake_case** (`nome_pagador`, `data_vencimento`) automaticamente, via convenção — o C# segue em PascalCase.

---

## Autenticação (token de integração)

Token simples, com expiração, **sem usuário/login**. Só existe **um token válido por vez**: ao gerar um novo, o anterior é invalidado (Hard Delete).

```bash
# 1. Gera o token
curl -X POST https://localhost:7034/api/token
# -> { "token": "ABC123...", "expiraEmUtc": "..." }

# 2. Usa o token nos cadastros (POST), no header Authorization
curl -X POST https://localhost:7034/api/bancos \
  -H "Authorization: Bearer ABC123..." \
  -H "Content-Type: application/json" \
  -d '{ "nome": "Itau", "codigo": "341", "percentualJuros": 2.0 }'
```
---

## Endpoints

| Método | Rota | Protegido? | Descrição |
|---|---|---|---|
| POST | `/api/token` | não | Gera um novo token (invalida o anterior) |
| POST | `/api/bancos` | **token** | Cadastra um banco |
| GET | `/api/bancos` | não | Lista todos os bancos |
| GET | `/api/bancos/{codigo}` | não | Busca banco pelo código |
| POST | `/api/boletos` | **token** | Cadastra um boleto |
| GET | `/api/boletos/{id}` | não | Busca boleto pelo id (aplica juros se vencido) |

Cada endpoint tem documentação detalhada (campos, exemplos, erros) no **Swagger**, a documentação foi utlizada um caso de testes utlizando .md para não poluir a controller.

---

## Bibliotecas usadas (e para quê)

| Biblioteca | Para quê                                                                                                                                    |
|---|---------------------------------------------------------------------------------------------------------------------------------------------|
| **Microsoft.EntityFrameworkCore** + **Npgsql.EntityFrameworkCore.PostgreSQL** | ORM + provider PostgreSQL                                                                                                                   |
| **EFCore.NamingConventions** | Converte nomes para **snake_case** no banco automaticamente                                                                                 |
| **Mapster** + **Mapster.DependencyInjection** | Mapeamento entidade ↔ DTO (substitui o AutoMapper preferência minha mais rápido, precisa gerar menos código e não é pago nas versões atuais.) |
| **FluentValidation** | Validação dos campos obrigatórios das requisições                                                                                           |
| **AspNetCoreRateLimit** | Rate limiting por IP (Só possuir nativamente após o .Net7 então por minha preferência utilizamos essa lib)                                  |
| **Swashbuckle.AspNetCore** | Documentação Swagger / OpenAPI                                                                                                              |
| **xUnit** + **FluentAssertions** + **Moq** | Testes unitários                                                                                                                            |
| **dotnet-ef** (tool local) | Migrations                                                                                                                                  |

---

## Testes

```bash
dotnet test
```

**27 testes** cobrindo o núcleo: cálculo de juros e vencimento (Domain), e os services de Banco, Boleto e Token (com repositórios/validações mockados).

---

## Minhas preferências

Só porque eu gosto e é isso.

- **Banco em `snake_case`**: as tabelas/colunas no banco ficam em `snake_case` (`nome_pagador`, `data_vencimento`) automaticamente, via convenção (`EFCore.NamingConventions`) — enquanto o C# segue em PascalCase.
- **Proibido `var`**: o código usa sempre o **tipo explícito**, nunca `var`. A regra está travada no `.editorconfig` (`IDE0008 = error`) + `EnforceCodeStyleInBuild`, então usar `var` **quebra o build** — tanto na IDE quanto no CI, código legível tem tipagem explícita !.