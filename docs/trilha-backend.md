# Trilha do back-end

Cada aula termina com algo que roda e vira um commit. O contrato completo está em [entrega-site.md](entrega-site.md).

- [ ] **1. Entidade e regra de preço (Core).** Classe `Pizza`, `decimal` para dinheiro, validação no construtor.
- [ ] **2. Primeiros endpoints (Api).** `GET /api/pizzas` e `GET /api/pizzas/{id}` com lista em memória, DTOs, `200` e `404`.
- [ ] **3. Banco de dados.** EF Core, `DbContext`, SQL Server, migration e as 7 pizzas iniciais.
- [ ] **4. Injeção de dependência.** Interface no Core, implementação na Api, `async/await`.
- [ ] **5. CRUD completo.** `POST`, `PUT`, `DELETE`, validação e respostas de erro.
- [ ] **6. Ligar o site à API.** CORS e `USE_MOCK = false`. As telas de mesas e reservas só funcionam após a aula 8.
- [ ] **7. Upload de fotos.** `IFormFile`, checagem de tipo e tamanho, nome de arquivo seguro.
- [ ] **8. Mesas e reservas.** Relacionamento, disponibilidade, segunda fechada, capacidade e conflito de horário.
- [ ] **9. Testes.** xUnit para as regras do Core.
- [ ] **10. Login do painel.** Proteger cadastro, reservas e dados de clientes.
- [ ] **11. Publicação.** Configuração por ambiente, deploy, README com imagens.

## Armadilhas do contrato

- **Preço em formulário:** com foto, o site envia `58.5` em `FormData`. Em um servidor com cultura `pt-BR`, o ponto pode ser lido como separador de milhar. Tratar na aula 7.
- **Dois formatos na mesma rota:** o `PUT` de pizzas chega como `FormData` quando há foto nova e como JSON quando a foto é mantida. O `POST` do painel sempre traz foto.
- **Ingredientes:** o painel envia um texto separado por vírgulas; o site aceita texto ou lista na resposta.
- **Mensagens de erro:** o site exibe `message`, `title` ou `erro` do JSON, nessa ordem.
- **Reserva dupla:** consultar antes de gravar não basta quando duas pessoas reservam ao mesmo tempo. O banco também precisa de um índice único que ignore as canceladas.
