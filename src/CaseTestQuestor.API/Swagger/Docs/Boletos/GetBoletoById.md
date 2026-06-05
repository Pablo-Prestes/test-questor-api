Busca um boleto pelo seu **id**.

### Regra de negócio: juros por vencimento

Se a consulta for feita **após a data de vencimento**, o campo `valorAtualizado` retorna o valor do boleto acrescido do **juros total do banco** vinculado.

- O cálculo **não é proporcional por dias** — aplica-se o percentual cheio do banco assim que o boleto vence.
- Fórmula: `valorAtualizado = valor + (valor * percentualJuros / 100)`, arredondado para 2 casas.
- Enquanto o boleto **não** estiver vencido, `valorAtualizado` é igual a `valor` e `vencido` é `false`.

| Campo | Tipo | Descrição |
|---|---|---|
| `id` | Integer | Identificador do boleto (na rota) |

### Exemplo — boleto vencido (banco com 2% de juros)

`GET /api/boletos/1`

```json
{
  "id": 1,
  "nomePagador": "Joao da Silva",
  "documentoPagador": "12345678901",
  "nomeBeneficiario": "Loja X Comercio LTDA",
  "documentoBeneficiario": "12345678000199",
  "valor": 1000.00,
  "dataVencimento": "2020-01-01",
  "observacao": "Referente ao pedido 42",
  "bancoId": 1,
  "vencido": true,
  "valorAtualizado": 1020.00
}
```

### Possíveis Erros

**404 Not Found** — boleto inexistente:

```json
{
  "status": 404,
  "message": "Boleto com id '999' não encontrado.",
  "code": "RESOURCE_NOT_FOUND",
  "timestamp": "02-12-2025 11:23:10"
}
```
