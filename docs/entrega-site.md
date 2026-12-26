# Guia de entrega e contrato da API · Pizza1000

## Como rodar o front-end localmente (modo mock)

```powershell
dotnet run --project src/Pizza1000.Web
```

Abra `https://localhost:7100` (também `detalhes.html`, `reservas.html` e `admin.html`).

## Como ligar à API
1. Abra `src/Pizza1000.Web/wwwroot/js/api.js`.
2. Confira se `API_BASE_URL` aponta para o `Pizza1000.Api` (`https://localhost:7244/api`).
3. Troque `const USE_MOCK = true;` por `const USE_MOCK = false;`.
4. Habilite CORS na API para a origem `https://localhost:7100`.
5. Os campos de resposta aceitam tanto `camelCase` (padrão do ASP.NET Core) quanto `PascalCase`.

## Contrato REST esperado pela interface

| Método | Rota | Entrada | Retorno esperado |
|---|---|---|---|
| `GET` | `/api/pizzas` | `?pesquisar=` (opcional) | `[{ id, sabor, categoria?, descricao, ingredientes?, preco, capa }]` |
| `GET` | `/api/pizzas/{id}` | — | `{ id, sabor, categoria?, descricao, ingredientes?, preco, capa }` |
| `POST` | `/api/pizzas` | `FormData` (`sabor`, `descricao`, `preco`, `categoria`, `ingredientes`, `foto`), todos obrigatórios | Pizza criada com `id` e `capa` |
| `PUT` | `/api/pizzas/{id}` | `FormData` com `foto` nova, ou JSON com a `capa` atual | Pizza atualizada |
| `DELETE` | `/api/pizzas/{id}` | — | `200 OK` ou `204 No Content` |
| `GET` | `/api/mesas/disponiveis` | `?data=YYYY-MM-DD&horario=HH:mm&pessoas=N` | `[{ id, numero, ambiente, capacidade, observacao?, disponivel }]` |
| `POST` | `/api/reservas` | `{ mesaId, data, horario, pessoas, clienteNome, clienteTelefone, clienteEmail, observacoes }` | `{ id, codigoReserva: "P1000-4821", mesaId, mesaNumero, ambiente, data, horario, pessoas, clienteNome, status }` |
| `GET` | `/api/reservas` | `?data=YYYY-MM-DD` (opcional) | Lista de reservas |
| `PATCH` | `/api/reservas/{id}/cancelar` | — | Reserva atualizada com `status: "Cancelada"` |
