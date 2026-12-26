# Pizza1000

Site de uma pizzaria artesanal fictícia, com cardápio, reserva de mesas por ambiente e painel administrativo. Projeto de estudo e portfólio.

> **Status:** front-end pronto, rodando com dados de demonstração. API em construção.

## Projetos

| Projeto | Responsabilidade |
|---|---|
| `src/Pizza1000.Web` | Site em HTML, CSS e JavaScript puro, servido pelo ASP.NET Core |
| `src/Pizza1000.Api` | API REST: rotas HTTP, banco de dados e upload de fotos |
| `src/Pizza1000.Core` | Entidades e regras de negócio, sem dependência de web ou banco |

A API referencia o Core. O Web conversa com a API somente por HTTP.

## Como rodar

Requer o [SDK do .NET 10](https://dotnet.microsoft.com/download).

```powershell
dotnet dev-certs https --trust   # só na primeira vez
dotnet run --project src/Pizza1000.Web
```

Abra `https://localhost:7100`. Para subir a API, em outro terminal:

```powershell
dotnet run --project src/Pizza1000.Api
```

Teste em `https://localhost:7244/api/status`.

## Documentação

- [Contrato da API](docs/entrega-site.md)
- [Trilha do back-end](docs/trilha-backend.md)
- [Direção visual](docs/direcao-visual.md)

Pizza1000 é uma marca fictícia. Endereço, contatos e depoimentos são ilustrativos.
