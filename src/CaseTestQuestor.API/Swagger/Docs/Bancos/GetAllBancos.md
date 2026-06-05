Retorna **todos** os bancos cadastrados.

Não recebe parâmetros. Retorna uma lista (possivelmente vazia) com `200 OK`.

### Resposta de Sucesso (200 OK)

```json
[
  {
    "id": 1,
    "nome": "Itau Unibanco",
    "codigo": "341",
    "percentualJuros": 2.00
  },
  {
    "id": 2,
    "nome": "Banco do Brasil",
    "codigo": "001",
    "percentualJuros": 1.50
  }
]
```

> Quando não há bancos cadastrados, o retorno é uma lista vazia `[]` com status `200`.
