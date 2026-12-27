# Pizza1000

[![CI](https://github.com/Mathows/Pizza1000/actions/workflows/ci.yml/badge.svg)](https://github.com/Mathows/Pizza1000/actions/workflows/ci.yml)

Site de uma pizzaria artesanal fictícia, com cardápio, reserva de mesas em um mapa do salão e painel administrativo. Projeto de estudo e portfólio em ASP.NET Core.

**[Ver a demonstração](https://mathows.github.io/Pizza1000/)**: só o site, com dados fictícios salvos no seu navegador. A API e o banco estão neste repositório e rodam localmente ou com Docker.

![Página inicial](docs/imagens/inicio.webp)

| Cardápio | Reservas | Painel |
|---|---|---|
| ![Cardápio com busca e filtros](docs/imagens/cardapio.webp) | ![Mapa de mesas](docs/imagens/reservas.webp) | ![Painel administrativo](docs/imagens/painel.webp) |

## O que faz

- **Cardápio:** busca, filtro por categoria e preço por tamanho.
- **Reservas:** mesas livres por data, horário e número de pessoas. Duas pessoas nunca ficam com a mesma mesa, mesmo confirmando no mesmo instante.
- **Painel com login:** cadastro de pizzas com foto, consulta e cancelamento de reservas.

## Tecnologias

.NET 10, ASP.NET Core, Entity Framework Core, SQL Server, xUnit, Docker, GitHub Actions. O site usa HTML, CSS e JavaScript puro.

## Organização

| Projeto | Responsabilidade |
|---|---|
| `src/Pizza1000.Core` | Entidades e regras de negócio, sem dependência de web ou banco |
| `src/Pizza1000.Api` | API REST, acesso ao banco, upload de fotos e login |
| `src/Pizza1000.Web` | Site estático |
| `tests/` | Testes das regras e da API completa |

A Api referencia o Core. O site conversa com a Api somente por HTTP.

### Decisões que valem a leitura

- **Reserva dupla:** além da verificação no [serviço](src/Pizza1000.Core/Services/ReservaService.cs), um índice único filtrado no [banco](src/Pizza1000.Api/Data/AppDbContext.cs) recusa a segunda gravação simultânea. Há um [teste](tests/Pizza1000.Api.Tests/ReservasTests.cs) com oito pedidos ao mesmo tempo.
- **Upload:** a foto é reconhecida pelo conteúdo, não pela extensão, e o nome original é descartado.
- **Erros:** as regras lançam exceções de domínio, e um [único ponto](src/Pizza1000.Api/Erros/TratadorDeErros.cs) as transforma em 400, 404 ou 409.
- **Dois bancos:** SQL Server no desenvolvimento e SQLite na publicação, para caber em um servidor gratuito.

## Como rodar

Requer o [SDK do .NET 10](https://dotnet.microsoft.com/download) e um SQL Server local. O banco `Pizza1000` é criado na primeira execução.

```powershell
dotnet dev-certs https --trust            # só na primeira vez
dotnet run --project src/Pizza1000.Api    # terminal 1
dotnet run --project src/Pizza1000.Web    # terminal 2
```

Abra `https://localhost:7100`. No painel, use `admin` e `pizza1000-dev`, credenciais que valem só no ambiente de desenvolvimento.

Se o seu SQL Server não estiver em `localhost`, ajuste a conexão em `src/Pizza1000.Api/appsettings.Development.json`.

### Testes

```powershell
dotnet test
```

Não precisam de SQL Server: usam um banco SQLite temporário.

## Documentação

- [Contrato da API](docs/entrega-site.md)
- [Como publicar](docs/publicacao.md)

Pizza1000 é uma marca fictícia. Endereço, contatos e depoimentos são ilustrativos.
