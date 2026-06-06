Gera um **novo token de acesso** para consumir as rotas protegidas.

### Como funciona

- O token tem **expiração** (configurável; padrão 60 min).
- **Só existe um token válido por vez:** ao gerar um novo, o **anterior é invalidado** imediatamente.
- Use o token nas rotas protegidas no header:

```
Authorization: Bearer <token>
```

Rotas protegidas hoje: `POST /api/bancos` e `POST /api/boletos`.

### Resposta de Sucesso (201 Created)

```json
{
  "token": "9F3A1C... (64 caracteres)",
  "expiraEmUtc": "2026-06-05T21:30:00Z"
}
```

### Erros ao usar o token (nas rotas protegidas)

Token ausente, inválido (ex.: já substituído por um novo) ou expirado retorna **401**:

```json
{
  "status": 401,
  "message": "Token de acesso inválido.",
  "code": "INVALID_TOKEN",
  "timestamp": "05-06-2026 11:23:10"
}
```
