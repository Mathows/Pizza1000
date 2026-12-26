# Briefing do site · Pizza1000

> **Aviso de demonstração:** Pizza1000 é uma marca 100% fictícia criada exclusivamente para estudo e portfólio. Endereço, telefone, e-mail, redes sociais e depoimentos são ilustrativos.

## Objetivo
Entregar um front-end completo e desacoplado em HTML5, CSS3 e JavaScript puro (Vanilla JS) para a **Pizza1000**, pronto para rodar localmente com dados mock (`USE_MOCK = true`) e pronto para consumir uma Web API em ASP.NET Core (C#) + SQL Server via `fetch` (`USE_MOCK = false` em `src/Pizza1000.Web/wwwroot/js/api.js`).

## Ação principal e secundária
- **CTA principal:** Reservar mesa (`reservas.html`).
- **CTA secundário:** Explorar o cardápio (`index.html#cardapio`).

## Mapa de páginas e seções

| Página | Seção / Bloco | Propósito | Ação |
|---|---|---|---|
| `index.html` | Abertura cinematográfica (`.cine`) | Conduzir o filme de 8s pelo scroll (reversível) | `Reservar mesa` / `Explorar o cardápio` |
| `index.html` | Frase (`frase`) | Resumir a proposta de 48h e mesa sem pressa | Leitura |
| `index.html` | O forno e a massa (`dupla`) | Evidenciar processo (48h, 450 °C, aberta na hora) | Leitura |
| `index.html` | Cardápio (`lista`) | Buscar/filtrar sabores e alternar tamanho (P/M/G) | Abrir detalhes ou modal rápido |
| `index.html` | Finalização (`foto-cheia`) | Pausa visual com quadro em alta do vídeo | Leitura |
| `index.html` | Depoimentos (`depoimentos`) | 3 relatos ilustrativos (Lucas M., Camila R., Rafael S.) | Leitura |
| `index.html` | Horários e endereço (`visita`) | Dados fictícios, bloco estilizado e consulta rápida | Ir para `reservas.html` com filtros |
| `detalhes.html` | Ficha da pizza | Descrição, ingredientes e cálculo automático P/M/G | `Reservar mesa` ou WhatsApp ilustrativo |
| `reservas.html` | Mapa interativo de mesas | Filtrar data/horário/pessoas e reservar por ambiente | Enviar reserva e exibir `P1000-XXXX` |
| `admin.html` | Painel administrativo | CRUD de pizzas e gestão/cancelamento de reservas | Salvar, editar, excluir, liberar mesa |

## Regras comerciais confirmadas
- Acréscimos de tamanho: **Pequena** = `Preco`, **Média** = `Preco + 15`, **Grande** = `Preco + 25`.
- Funcionamento: terça a quinta (18h às 23h), sexta a domingo (18h às 00h), **segunda fechado**.
- Slots de reserva: `18:30`, `19:30`, `20:30` e `21:30`.
- Ambientes: *Perto do Forno*, *Salão Principal* e *Varanda* (12 mesas de 2, 4 e 6 lugares).
- Sem carrinho complexo nem checkout de pagamento na v1.

## Pendências de back-end (responsável: desenvolvedor C# / SQL Server)

| Item | Responsável | Impacto |
|---|---|---|
| Implementar endpoints REST de `/api/pizzas`, `/api/mesas/disponiveis` e `/api/reservas` | Desenvolvedor | Necessário para mudar `USE_MOCK = false` |
| Configurar CORS (se front-end rodar em origem separada) ou servir `src/Pizza1000.Web/wwwroot/` em `wwwroot/` | Desenvolvedor | Comunicação `fetch` no navegador |
| Adicionar autenticação no `/admin.html` e endpoints de escrita em produção | Desenvolvedor | Segurança antes de publicar fora de localhost |
| Remover/substituir aviso de marca fictícia caso evolua para cliente real | Desenvolvedor | Conformidade de conteúdo |
