# Contrato da API · Pizza1000

O endereço da API e o modo de demonstração são definidos em `src/Pizza1000.Web/wwwroot/config.js`. As rotas com 🔒 exigem login no painel.

## Rotas

| Método | Rota | Entrada | Retorno esperado |
|---|---|---|---|
| `GET` | `/api/pizzas` | `?pesquisar=` (opcional) | `[{ id, sabor, categoria, descricao, ingredientes, preco, capa }]` |
| `GET` | `/api/pizzas/{id}` | — | `{ id, sabor, categoria, descricao, ingredientes, preco, capa }` |
| `POST` | `/api/pizzas` 🔒 | `FormData` (`sabor`, `descricao`, `preco`, `categoria`, `ingredientes`, `foto`), todos obrigatórios | Pizza criada com `id` e `capa` |
| `PUT` | `/api/pizzas/{id}` 🔒 | `FormData` com `foto` nova, ou JSON com a `capa` atual | Pizza atualizada |
| `DELETE` | `/api/pizzas/{id}` 🔒 | — | `204 No Content` |
| `GET` | `/api/mesas/disponiveis` | `?data=YYYY-MM-DD&horario=HH:mm&pessoas=N` | `[{ id, numero, ambiente, capacidade, observacao, disponivel }]`, com todas as mesas |
| `POST` | `/api/reservas` | `{ mesaId, data, horario, pessoas, clienteNome, clienteTelefone, clienteEmail, observacoes }` | `{ id, codigoReserva: "P1000-4821", mesaId, mesaNumero, ambiente, data, horario, pessoas, clienteNome, status }` |
| `GET` | `/api/reservas` 🔒 | `?data=YYYY-MM-DD` (opcional) | Lista de reservas |
| `PATCH` | `/api/reservas/{id}/cancelar` 🔒 | — | Reserva atualizada com `status: "Cancelada"` |
| `GET` | `/api/categorias` | — | `[{ id, nome }]` |
| `POST` | `/api/sessao` | `{ usuario, senha }` | Entra no painel e grava o cookie de sessão |
| `GET` | `/api/sessao` 🔒 | — | `{ usuario }` |
| `DELETE` | `/api/sessao` | — | Sai do painel |

## Erros

Toda resposta de erro traz `{ "message": "..." }`, que o site mostra ao usuário.

| Código | Quando |
|---|---|
| `400` | Dados inválidos ou regra da casa quebrada |
| `401` | Falta login, ou a senha está errada |
| `404` | Registro não encontrado |
| `409` | Mesa já reservada naquele horário |
| `429` | Muitas tentativas em um minuto |
