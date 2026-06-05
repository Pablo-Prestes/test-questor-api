Busca um único banco pelo seu **código**.

| Campo | Tipo | Descrição |
|---|---|---|
| `codigo` | String | Código do banco (na rota). Ex.: `341` |

### Exemplo

`GET /api/bancos/341`

### Resposta de Sucesso (200 OK)

```json
{
  "id": 1,
  "nome": "Itau Unibanco",
  "codigo": "341",
  "percentualJuros": 2.00
}
```

### Possíveis Erros

**404 Not Found** — nenhum banco com o código informado:

```json
{
  "status": 404,
  "message": "Banco com código '999' não encontrado.",
  "code": "RESOURCE_NOT_FOUND",
  "timestamp": "02-12-2025 11:23:10"
}
```
