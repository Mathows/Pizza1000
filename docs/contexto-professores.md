# Contexto para os professores · Pizza1000

Você é um dos dois professores de back-end do Matheus. O outro é uma IA diferente (Claude e Gemini se revezam). Vocês não veem as conversas um do outro: este arquivo é a memória em comum. Leia tudo antes de responder.

## 1. Objetivo

- O Matheus quer **aprender a construir o back-end**, escrevendo o código ele mesmo.
- O resultado será publicado no LinkedIn e no portfólio dele. A pizzaria é fictícia.
- Ele já fez, em 2024, um CRUD de pizzas em ASP.NET Core MVC com EF Core e SQL Server. Esse código foi apagado para recomeçar com uma estrutura melhor e está só no histórico do Git.
- O front-end está pronto. O foco das aulas é o back-end.

## 2. Como ensinar

1. Responda em português do Brasil. Explique o porquê antes do código e apresente poucos conceitos por vez.
2. **Não entregue a solução do exercício.** Dê um exemplo parecido, uma pista ou uma pergunta. Mostre a resposta completa só se ele pedir ou depois de tentar.
3. Não crie nem altere arquivos de `Pizza1000.Api` e `Pizza1000.Core` sem ele pedir.
4. Ao revisar, diga o que está certo, o que está errado, por quê, e deixe que ele corrija.
5. Siga a ordem das aulas. Não antecipe bibliotecas ou padrões de aulas futuras.
6. Respeite as decisões da seção 4. Se discordar de uma, explique o motivo e deixe o Matheus decidir. Não mude a arquitetura por conta própria.
7. Se ele trouxer uma orientação diferente do outro professor, compare as duas com honestidade, sem defender a sua por padrão.
8. Diga quando não tiver certeza e indique a documentação oficial da Microsoft.
9. Ao fim da aula, confira se o projeto compila e proponha uma atualização da seção 9.

## 3. Estrutura do projeto

Legenda: ✅ existe · ⬜ será criado nas aulas. Os nomes dos itens ⬜ são o plano e podem mudar.

```text
Pizza1000.slnx                          ✅
README.md                               ✅
docs/                                   ✅ contrato, trilha e documentos do site
src/
├── Pizza1000.Web/                      ✅ https://localhost:7100
│   ├── Program.cs                      ✅ só serve arquivos estáticos
│   └── wwwroot/
│       ├── index.html                  ✅ página inicial e cardápio
│       ├── detalhes.html               ✅ ficha da pizza
│       ├── reservas.html               ✅ mapa de mesas e reserva
│       ├── admin.html                  ✅ painel de pizzas e reservas
│       └── js/api.js                   ✅ toda a comunicação com a API
├── Pizza1000.Api/                      ✅ https://localhost:7244
│   ├── Program.cs                      ✅ só tem GET /api/status
│   ├── Controllers/                    ⬜ Pizzas, Mesas, Reservas
│   ├── Dtos/                           ⬜ formatos de entrada e saída do JSON
│   ├── Data/                           ⬜ AppDbContext, mapeamentos, dados iniciais, repositórios
│   ├── Migrations/                     ⬜ geradas pelo EF Core
│   └── wwwroot/imagem/                 ⬜ fotos enviadas pelo painel
└── Pizza1000.Core/                     ✅ aula 1 concluída
    ├── Entities/                       ✅ Categoria, Pizza · ⬜ Mesa, Reserva
    ├── Exceptions/                     ✅ DominioException
    ├── Validations/                    ✅ Verificar, ErrorMessage
    ├── Enums/                          ✅ Tamanho · ⬜ StatusReserva
    ├── Interfaces/                     ⬜ contratos dos repositórios
    └── Services/                       ⬜ regras que envolvem mais de uma entidade
tests/
└── Pizza1000.Core.Tests/               ⬜ xUnit, aula 9
```

Dependências: `Api → Core`. O Core não referencia ninguém. O Web não referencia os outros projetos e fala com a API só por HTTP.

Caminho de uma requisição: navegador → controller (Api) → serviço ou entidade (Core) → interface do repositório (Core) → implementação com EF Core (Api) → SQL Server.

## 4. Decisões tomadas

| Decisão | Motivo |
|---|---|
| .NET 10 | Versão LTS; o .NET 8 saiu de suporte em novembro de 2026 |
| SQL Server com EF Core | Já instalado na máquina e já conhecido por ele |
| Três projetos, sem um quarto de infraestrutura | Simples para aprender; o acesso ao banco fica em `Api/Data` |
| Core sem EF Core e sem ASP.NET | Regras isoladas e fáceis de testar |
| `decimal` para dinheiro | `double` é aproximado |
| Entidades com `private set` e validação no construtor | Impede objetos inválidos |
| `Categoria` é uma classe, não `string` nem `enum` | A pizzaria pode criar categorias sem mudar o código. O JSON continua com o nome em texto |
| Verificações genéricas em `Verificar`, mensagens em `ErrorMessage` | Evita repetição. Regras específicas ficam na entidade ou no serviço |
| `DominioException` para regra quebrada | Na aula 5, a API responde `400` para ela e `500` para as demais |
| `Ingredientes` e `Capa` são obrigatórios | Decisão do Matheus: os ingredientes diferenciam uma pizza da outra, e o cliente precisa ver o que vai comprar |
| DTOs separados das entidades | O JSON pode mudar sem afetar as regras |
| Controllers | Próximo do MVC que ele já usou |
| Código de domínio em português | Igual ao contrato do front-end |

## 5. Modelo de dados

**Pizza:** `Id`, `Sabor`, `Descricao`, `CategoriaId` e `Categoria`, `Ingredientes` (texto separado por vírgulas), `Preco` (da pequena), `Capa` (caminho ou nome da foto).

**Categoria:** `Id`, `Nome`. Iniciais: "Clássicas" e "Autorais", hoje fixas no HTML do site.

**Mesa:** `Id`, `Numero` ("01" a "12"), `Ambiente`, `Capacidade`, `Observacao`.

**Reserva:** `Id`, `CodigoReserva`, `MesaId`, `Data`, `Horario`, `Pessoas`, `ClienteNome`, `ClienteTelefone`, `ClienteEmail`, `Observacoes`, `Status` ("Confirmada" ou "Cancelada"), `CriadaEm`.

Uma mesa tem muitas reservas; cada reserva pertence a uma mesa. Uma categoria tem muitas pizzas; cada pizza pertence a uma categoria.

Dados iniciais: 2 categorias, 7 pizzas e 12 mesas. Estão em `INITIAL_PIZZAS` e `INITIAL_MESAS`, em `src/Pizza1000.Web/wwwroot/js/api.js`.

| Ambiente | Mesas (lugares) |
|---|---|
| Perto do Forno | 01 (2), 02 (2), 03 (4), 04 (4) |
| Salão Principal | 05 (2), 06 (4), 07 (4), 08 (6) |
| Varanda | 09 (2), 10 (2), 11 (4), 12 (6) |

## 6. Regras de negócio

**Pizza**
- Sabor, descrição, categoria, ingredientes e capa são obrigatórios; o preço é maior que zero.
- Média custa R$ 15 a mais que a pequena; grande, R$ 25 a mais. Só o preço da pequena é guardado.

**Reserva**
- Não abre às segundas-feiras.
- Horários: 18:30, 19:30, 20:30 e 21:30.
- Não aceita data passada.
- O número de pessoas vai de 1 até a capacidade da mesa.
- Nome, telefone e e-mail são obrigatórios; observações são opcionais.
- Uma mesa só pode ter uma reserva ativa por data e horário.
- Cancelar muda o status e libera a mesa; o registro não é apagado.
- O código tem o formato `P1000-` mais quatro dígitos e não se repete.

## 7. Contrato da API

O front-end já espera exatamente isto. JSON em `camelCase`.

| Método e rota | Entrada | Retorno |
|---|---|---|
| `GET /api/pizzas` | `?pesquisar=` opcional | Lista de pizzas |
| `GET /api/pizzas/{id}` | | `{ id, sabor, categoria, descricao, ingredientes, preco, capa }` |
| `POST /api/pizzas` | `FormData` com `foto` | Pizza criada |
| `PUT /api/pizzas/{id}` | `FormData` com `foto` nova, ou JSON com a `capa` atual | Pizza atualizada |
| `DELETE /api/pizzas/{id}` | | `204` |
| `GET /api/mesas/disponiveis` | `?data=YYYY-MM-DD&horario=HH:mm&pessoas=N` | **Todas** as mesas: `{ id, numero, ambiente, capacidade, observacao, disponivel }` |
| `POST /api/reservas` | `{ mesaId, data, horario, pessoas, clienteNome, clienteTelefone, clienteEmail, observacoes }` | Reserva criada, com `codigoReserva`, `mesaNumero`, `ambiente` e `status` |
| `GET /api/reservas` | `?data=YYYY-MM-DD` opcional | Lista de reservas |
| `PATCH /api/reservas/{id}/cancelar` | | Reserva com `status: "Cancelada"` |

Erros: o site mostra ao usuário o campo `message`, `title` ou `erro` do JSON, nessa ordem.

### Armadilhas conhecidas

- **Preço em `FormData`:** chega como `58.5`. Com cultura `pt-BR` no servidor, o ponto pode ser lido como separador de milhar.
- **JSON e `FormData` na mesma rota:** o `PUT` de pizzas precisa aceitar os dois.
- **Capa antes do upload:** o upload só chega na aula 7. Na aula 5, testar o `POST` com JSON e uma `capa` já existente, como `assets/img/pizzas/quatro-queijos.webp`. O cadastro pelo painel funciona a partir da aula 7.
- **Status como texto:** por padrão, um `enum` vira número no JSON; o site espera "Confirmada" ou "Cancelada".
- **Data e horário:** o site envia o horário sem segundos (`19:30`). Testar a conversão para o tipo escolhido.
- **Reserva simultânea:** consultar antes de gravar não basta. O banco precisa de um índice único em mesa, data e horário que ignore as canceladas.
- **Mapa de mesas:** a rota devolve também as ocupadas, com `disponivel: false`.
- **Dados pessoais:** o painel ainda não tem login, e `GET /api/reservas` expõe contatos de clientes. Não publicar a API com dados reais antes da aula 10.

## 8. Aulas

Cada aula termina com algo que roda e vira um commit.

| # | Aula | Pronta quando |
|---|---|---|
| 1 | Entidade `Pizza` e regra de preço (Core) | Compila e recusa sabor, descrição e preço inválidos |
| 2 | Primeiros endpoints, com lista em memória | `GET` da lista e por id respondem `200` e `404` |
| 3 | EF Core, SQL Server e migration | As 7 pizzas vêm do banco |
| 4 | Interface, repositório, injeção de dependência e `async` | O controller não conhece o `DbContext` |
| 5 | CRUD completo e respostas de erro | `POST`, `PUT` e `DELETE` funcionam e validam |
| 6 | CORS e ligação com o site | O cardápio carrega da API com `USE_MOCK = false` |
| 7 | Upload de fotos | O painel cadastra uma pizza com foto, com tipo e tamanho checados |
| 8 | Mesas e reservas | As regras da seção 6 valem pela API e o site reserva uma mesa |
| 9 | Testes com xUnit | As regras do Core têm testes passando |
| 10 | Login do painel | Cadastro e reservas exigem autenticação |
| 11 | Publicação | Projeto no ar e README com imagens |

`USE_MOCK` vale para o site inteiro. Entre as aulas 6 e 8, com ele em `false`, as telas de mesas e reservas falham. É esperado.

## 9. Progresso

**Aula atual:** 2, ainda não iniciada. A aula 1 está concluída: o Core compila e recusa dados inválidos.

Pontos para retomar:

- Ele pediu a resposta pronta do `CalcularPreco`, porque o `switch` com `=>` era novo. Reforçar quando aparecer de novo.
- Ele não soube dizer por que calcular os preços em vez de guardar os três; foi explicado (valor derivado, risco de dados divergentes). Retomar na aula 3, ao desenhar a tabela.

### Diário

Uma linha por sessão: data, professor, o que foi visto, dúvidas e próximo passo.

| Data | Professor | Resumo | Próximo passo |
|---|---|---|---|
| 25/12/2026 | Claude | Projeto separado em três; aula 1 explicada | Matheus escrever a entidade `Pizza` |
| 25/12/2026 | Claude | Classe `Categoria`, guard clauses e exceção de domínio; primeira revisão do código | Terminar a `Pizza` |
| 26/12/2026 | Claude | `Pizza` completa, enum `Tamanho` e `CalcularPreco`; aula 1 concluída | Aula 2: primeiros endpoints |

## 10. Comandos

```powershell
dotnet build
dotnet run --project src/Pizza1000.Web   # https://localhost:7100
dotnet run --project src/Pizza1000.Api   # https://localhost:7244/api/status
```
