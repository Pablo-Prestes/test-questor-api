Cria um novo banco com os dados informados no corpo da requisição.

O `codigo` é **único** — não é possível cadastrar dois bancos com o mesmo código.

### Campos Obrigatórios

| Campo | Tipo | Restrições | Descrição |
|---|---|---|---|
| `nome` | String | máx. 150 chars | Nome do banco |
| `codigo` | String | máx. 10 chars, único | Código do banco (ex.: `341`) |
| `percentualJuros` | Decimal | >= 0 | Percentual de juros aplicado a boletos vencidos |

### Exemplo de Request

```json
{
  "nome": "Itau Unibanco",
  "codigo": "341",
  "percentualJuros": 2.0
}
```

### Resposta de Sucesso (201 Created)

```json
{
  "id": 1,
  "nome": "Itau Unibanco",
  "codigo": "341",
  "percentualJuros": 2.00
}
```

### Possíveis Erros

**400 Bad Request** — campos obrigatórios ausentes ou inválidos:

```json
{
  "status": 400,
  "message": "Erro de validação",
  "code": "VALIDATION_ERROR",
  "timestamp": "02-12-2025 11:23:10",
  "details": ["Nome: Nome do banco é obrigatório."]
}
```

**409 Conflict** — já existe um banco com o mesmo código:

```json
{
  "status": 409,
  "message": "Já existe um banco com o código '341'.",
  "code": "DUPLICATE_CODE",
  "timestamp": "02-12-2025 11:23:10"
}
```
