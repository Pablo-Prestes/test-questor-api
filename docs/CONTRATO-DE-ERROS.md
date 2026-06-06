# Contrato de Erros da API

Todos os erros da API seguem o **mesmo envelope**. Isso permite tratamento genérico no cliente:
olhar `status` + `code`, exibir `message` e iterar `details` quando vier preenchido.

## Envelope

```json
{
  "status": 400,
  "message": "Mensagem legível em pt-BR",
  "code": "CODIGO_ESTAVEL",
  "timestamp": "05-06-2026 11:23:10",
  "details": ["..."]
}
```

| Campo | Tipo | Descrição |
|---|---|---|
| `status` | Integer | Código HTTP |
| `message` | String | Mensagem legível (pt-BR). **Não** use para lógica — é texto. |
| `code` | String | Identificador **estável** do erro. Use este para lógica no cliente. |
| `timestamp` | String | Data/hora do servidor no formato `dd-MM-yyyy HH:mm:ss` |
| `details` | String[] | Lista de detalhes. **Omitido quando vazio** — hoje só a validação o preenche. |

## Códigos (`code`)

| HTTP | `code` | Quando ocorre | `details` |
|---|---|---|---|
| 400 | `BAD_REQUEST` | Violação de regra de negócio | omitido |
| 400 | `VALIDATION_FAILED` | Falha na validação do payload | preenchido |
| 403 | `FORBIDDEN` | Usuário autenticado sem permissão | omitido |
| 404 | `RESOURCE_NOT_FOUND` | Recurso inexistente | omitido |
| 409 | `CONFLICT` | Conflito de estado (duplicado / associação) | omitido |
| 429 | `RATE_LIMIT_EXCEEDED` | Limite de requisições por IP excedido | omitido |
| 500 | `INTERNAL_SERVER_ERROR` | Erro inesperado não tratado | omitido |

> O `code` é o contrato estável para o cliente — mais confiável que parsear a `message`.

## Exemplos

### 400 — regra de negócio (`BAD_REQUEST`)

```json
{
  "status": 400,
  "message": "O percentual de juros não pode ser negativo.",
  "code": "BAD_REQUEST",
  "timestamp": "05-06-2026 11:23:10"
}
```

### 400 — validação de payload (`VALIDATION_FAILED`)

Único caso com `details`: traz **todos** os problemas de uma vez (um item por campo inválido).

```json
{
  "status": 400,
  "message": "Erro de validação. Verifique o campo 'details' para mais informações.",
  "code": "VALIDATION_FAILED",
  "timestamp": "05-06-2026 11:23:10",
  "details": [
    "NomePagador: Nome do pagador é obrigatório.",
    "Valor: Valor deve ser maior que zero."
  ]
}
```

### 403 — sem permissão (`FORBIDDEN`)

```json
{
  "status": 403,
  "message": "Usuário sem permissão para esta operação.",
  "code": "FORBIDDEN",
  "timestamp": "05-06-2026 11:23:10"
}
```

### 404 — não encontrado (`RESOURCE_NOT_FOUND`)

```json
{
  "status": 404,
  "message": "Boleto com id '9999' não encontrado.",
  "code": "RESOURCE_NOT_FOUND",
  "timestamp": "05-06-2026 11:23:10"
}
```

### 409 — conflito (`CONFLICT`)

```json
{
  "status": 409,
  "message": "Já existe um banco com o código '341'.",
  "code": "CONFLICT",
  "timestamp": "05-06-2026 11:23:10"
}
```

### 429 — rate limit (`RATE_LIMIT_EXCEEDED`)

```json
{
  "status": 429,
  "message": "Limite de requisições excedido. Tente novamente em instantes.",
  "code": "RATE_LIMIT_EXCEEDED",
  "details": []
}
```

### 500 — erro interno (`INTERNAL_SERVER_ERROR`)

A mensagem é **sempre genérica** — o stacktrace fica apenas no log do servidor (segurança).

```json
{
  "status": 500,
  "message": "Erro interno no servidor.",
  "code": "INTERNAL_SERVER_ERROR",
  "timestamp": "05-06-2026 11:23:10"
}
```

## Notas para quem consome

- **Trate genérico:** olhe `status` + `code`, mostre `message`, e itere `details` **quando vier** (só validação).
- **Use `code`, não `message`:** o `code` é estável; a `message` é texto em pt-BR e pode mudar.
- **O 500 nunca expõe a causa real** — proposital, por segurança. O detalhe fica no log do servidor.

## Observações de implementação (este projeto)

- O envelope é o `ResponseErrorJson`, montado pelo `ExceptionFilter` (filtro global).
- `details` é omitido na serialização quando nulo (`JsonIgnore` / `WhenWritingNull`).
- Cada `code` vem de uma exceção de negócio (`BadRequestException`, `ForbiddenException`,
  `NotFoundException`, `ConflictException`, `ErrorOnValidationException`).
- ⚠️ O **429** (rate limit) é tratado pelo middleware `AspNetCoreRateLimit`, que roda **antes** do MVC.
  Por isso seu corpo é estático (definido no `appsettings.json`) e **não tem `timestamp` dinâmico** —
  é a única exceção ao envelope completo.
