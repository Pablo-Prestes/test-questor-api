Cria um novo boleto com os dados informados no corpo da requisição.

O boleto é sempre vinculado a um **banco** existente (`bancoId`). O percentual de juros usado no cálculo de boletos vencidos vem desse banco.

### Campos Obrigatórios

| Campo | Tipo | Descrição |
|---|---|---|
| `nomePagador` | String | Nome do pagador |
| `documentoPagador` | String | CPF/CNPJ do pagador (somente dígitos) |
| `nomeBeneficiario` | String | Nome do beneficiário |
| `documentoBeneficiario` | String | CPF/CNPJ do beneficiário (somente dígitos) |
| `valor` | Decimal | Valor do boleto. Deve ser maior que zero |
| `dataVencimento` | Date | Data de vencimento no formato `yyyy-MM-dd` |
| `bancoId` | Integer | ID de um banco já cadastrado |

### Campos Opcionais

| Campo | Tipo | Restrições | Descrição |
|---|---|---|---|
| `observacao` | String | máx. 500 chars | Observação livre |

### Exemplo de Request

```json
{
  "nomePagador": "Joao da Silva",
  "documentoPagador": "12345678901",
  "nomeBeneficiario": "Loja X Comercio LTDA",
  "documentoBeneficiario": "12345678000199",
  "valor": 1000.00,
  "dataVencimento": "2025-12-15",
  "observacao": "Referente ao pedido 42",
  "bancoId": 1
}
```

### Resposta de Sucesso (201 Created)

```json
{
  "id": 1,
  "nomePagador": "Joao da Silva",
  "documentoPagador": "12345678901",
  "nomeBeneficiario": "Loja X Comercio LTDA",
  "documentoBeneficiario": "12345678000199",
  "valor": 1000.00,
  "dataVencimento": "2025-12-15",
  "observacao": "Referente ao pedido 42",
  "bancoId": 1,
  "vencido": false,
  "valorAtualizado": 1000.00
}
```

> `valorAtualizado` é igual a `valor` enquanto o boleto não estiver vencido. Após o vencimento, passa a incluir o juros total do banco (ver endpoint de consulta).

### Possíveis Erros

**400 Bad Request** — campos obrigatórios ausentes ou inválidos. Todos os problemas vêm em `details`:

```json
{
  "status": 400,
  "message": "Erro de validação",
  "code": "VALIDATION_ERROR",
  "timestamp": "02-12-2025 11:23:10",
  "details": [
    "NomePagador: Nome do pagador é obrigatório.",
    "Valor: Valor deve ser maior que zero.",
    "BancoId: Banco com id '999' não existe."
  ]
}
```

**500 Internal Server Error** — falha inesperada ao processar a requisição. A mensagem é sempre genérica (não vaza detalhes internos):

```json
{
  "status": 500,
  "message": "Erro interno no servidor.",
  "code": "INTERNAL_SERVER_ERROR",
  "timestamp": "02-12-2025 11:23:10",
  "details": ["Ocorreu uma falha inesperada. Tente novamente mais tarde."]
}
```
