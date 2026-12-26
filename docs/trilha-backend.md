# Guia de estudo do back-end

O código está completo. Este guia mostra a ordem para estudá-lo: leia o arquivo, responda à pergunta sem olhar e faça a mudança proposta. Marque quando conseguir explicar com suas palavras.

- [x] **1. Entidade e regra de preço.** [Pizza.cs](../src/Pizza1000.Core/Entities/Pizza.cs), [Verificar.cs](../src/Pizza1000.Core/Validations/Verificar.cs)
- [ ] **2. Endpoints.** [PizzasController.cs](../src/Pizza1000.Api/Controllers/PizzasController.cs), [PizzaResponse.cs](../src/Pizza1000.Api/Dtos/PizzaResponse.cs)
  Por que responder `404` em vez de `200` vazio? *Pratique:* adicione o preço da grande ao JSON.
- [ ] **3. Banco de dados.** [AppDbContext.cs](../src/Pizza1000.Api/Data/AppDbContext.cs), [DadosIniciais.cs](../src/Pizza1000.Api/Data/DadosIniciais.cs)
  Quem preenche o `Id`? *Pratique:* adicione uma oitava pizza aos dados iniciais e crie a migration.
- [ ] **4. Repositório e injeção de dependência.** [IPizzaRepository.cs](../src/Pizza1000.Core/Interfaces/IPizzaRepository.cs), [PizzaRepository.cs](../src/Pizza1000.Api/Data/PizzaRepository.cs), [Program.cs](../src/Pizza1000.Api/Program.cs)
  Por que a interface fica no Core e a implementação na Api?
- [ ] **5. Cadastro e erros.** [PizzasController.cs](../src/Pizza1000.Api/Controllers/PizzasController.cs), [TratadorDeErros.cs](../src/Pizza1000.Api/Erros/TratadorDeErros.cs)
  Por que os controllers quase não têm `try/catch`? *Pratique:* siga um preço negativo da tela até a resposta `400`.
- [ ] **6. Ligação com o site.** [config.js](../src/Pizza1000.Web/wwwroot/config.js), [api.js](../src/Pizza1000.Web/wwwroot/js/api.js), CORS no `Program.cs`
  Por que o navegador bloqueia chamadas entre portas diferentes?
- [ ] **7. Upload de fotos.** [ArmazenamentoDeFotos.cs](../src/Pizza1000.Api/Fotos/ArmazenamentoDeFotos.cs)
  O que poderia acontecer se o nome original do arquivo fosse usado?
- [ ] **8. Reservas.** [Reserva.cs](../src/Pizza1000.Core/Entities/Reserva.cs), [ReservaService.cs](../src/Pizza1000.Core/Services/ReservaService.cs), [ReservaRepository.cs](../src/Pizza1000.Api/Data/ReservaRepository.cs)
  Se o serviço já verifica a mesa, para que serve o índice único? *Pratique:* adicione o horário das 22:30.
- [ ] **9. Testes.** [PizzaTests.cs](../tests/Pizza1000.Core.Tests/PizzaTests.cs), [ReservasTests.cs](../tests/Pizza1000.Api.Tests/ReservasTests.cs)
  *Pratique:* mude o acréscimo da média para 20 e veja qual teste avisa.
- [ ] **10. Login.** [SessaoController.cs](../src/Pizza1000.Api/Controllers/SessaoController.cs)
  Por que o cookie é `HttpOnly`?
- [ ] **11. Publicação.** [publicacao.md](publicacao.md), [docker-compose.yml](../docker-compose.yml)
