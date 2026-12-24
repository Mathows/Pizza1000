# Guia de entrega e contrato da API · Pizza1000

## Como rodar o front-end localmente (modo mock)
Nenhuma etapa de build ou Node.js é necessária para servir o site:

```powershell
# Opção 1: com Node já instalado
npx --yes serve C:\Dev\piza1000\frontend -l 4173

# Opção 2: extensão Live Server no VS Code abrindo frontend/index.html
```

Abra `http://localhost:4173` (também `detalhes.html`, `reservas.html` e `admin.html`).

## Como plugar no back-end ASP.NET Core (C#) + SQL Server
1. Abra `frontend/js/api.js`.
2. Ajuste `API_BASE_URL` (ex.: `"https://localhost:7244/api"` para API separada ou `"/api"` se os arquivos de `frontend/` forem copiados para `wwwroot/`).
3. Troque `const USE_MOCK = true;` para `const USE_MOCK = false;`.
4. Se o front-end e a API rodarem em portas diferentes, habilite CORS no `Program.cs`.
5. Os campos de resposta aceitam tanto `camelCase` (padrão do ASP.NET Core) quanto `PascalCase`.

## Contrato REST esperado pela interface

| Método | Rota | Entrada | Retorno esperado |
|---|---|---|---|
| `GET` | `/api/pizzas` | `?pesquisar=` (opcional) | `[{ id, sabor, categoria?, descricao, ingredientes?, preco, capa }]` |
| `GET` | `/api/pizzas/{id}` | — | `{ id, sabor, categoria?, descricao, ingredientes?, preco, capa }` |
| `POST` | `/api/pizzas` | `FormData` (`sabor`, `descricao`, `preco`, `categoria`, `foto`) ou JSON | Pizza criada com `id` e `capa` |
| `PUT` | `/api/pizzas/{id}` | `FormData` (`foto` opcional) ou JSON | Pizza atualizada |
| `DELETE` | `/api/pizzas/{id}` | — | `200 OK` ou `204 No Content` |
| `GET` | `/api/mesas/disponiveis` | `?data=YYYY-MM-DD&horario=HH:mm&pessoas=N` | `[{ id, numero, ambiente, capacidade, observacao?, disponivel }]` |
| `POST` | `/api/reservas` | `{ mesaId, data, horario, pessoas, clienteNome, clienteTelefone, clienteEmail, observacoes }` | `{ id, codigoReserva: "P1000-4821", mesaId, mesaNumero, ambiente, data, horario, pessoas, clienteNome, status }` |
| `GET` | `/api/reservas` | `?data=YYYY-MM-DD` (opcional) | Lista de reservas |
| `PATCH` | `/api/reservas/{id}/cancelar` | — | Reserva atualizada com `status: "Cancelada"` |

## Arquivos do projeto existente preservados
Nenhum arquivo `.cs`, `.cshtml`, `.csproj`, `.sln` ou imagem original em `wwwroot/` foi modificado ou removido. Todo o novo front-end está isolado em `C:\Dev\piza1000\frontend\` e a documentação em `C:\Dev\piza1000\docs\`.
