# Auditoria do site · Pizza1000

Data: 2026-12-23 · Ambiente: preview local `http://localhost:4173` (`USE_MOCK = true`) · Navegador: Google Chrome headless (`1440×900` e `390×844`).

## Verificação automática (regras `site-cinematografico` v3)
- **Técnico:** `ok` (0 erros, 0 avisos).
- **Direção anti-IA:** `ok` (0 erros, 0 avisos — zero `backdrop-filter`, zero `transition: all`, zero `animation: infinite`, zero cores fora de `:root`, zero emojis, zero exclamações no texto visível, zero palavras proibidas).
- **Mídia:** 144 frames desktop (`6,06 MB` / `6,35 MB` decimais) + 144 frames mobile (`2,99 MB` / `3,13 MB` decimais, abaixo do limite de 12 MB). Peso total da pasta `src/Pizza1000.Web/wwwroot/` incluindo o MP4 original: `17,64 MB`.

## Cobertura testada em execução real (exit code `0`)
| Fluxo | Resultado | Evidência |
|---|---|---|
| `index.html` hero (`1440×900`) | Confirmado | `<h1>Forno a lenha na Vila Brasa</h1>`, 2 CTAs visíveis juntos, `canvas` pronto, sem overflow |
| Abertura reversível (`.cine`) | Confirmado | Ida até ~94% (`Sua mesa espera por você`) e retorno a ~42% (`450 °C de lenha e pedra`) |
| Cardápio (`#cardapio`) | Confirmado | 7 sabores carregados, busca `cogumelos` retornou 1 item, tamanho `Grande` atualizou Marguerita para `R$ 83,00` |
| `detalhes.html?id=1` | Confirmado | Cálculo automático: `R$ 58,00` (P) · `R$ 73,00` (M) · `R$ 83,00` (G) |
| `reservas.html` | Confirmado | 3 ambientes, 12 mesas (10 livres, 2 ocupadas no slot padrão), reserva criada com comprovante `P1000-6766` |
| `admin.html` | Confirmado | Reserva `P1000-6766` localizada e cancelada (`Cancelada` / `Mesa liberada`); cadastro de pizza (`Diavola QA`) testado e dados restaurados ao padrão |
| Mobile `390×844` | Confirmado | `scrollWidth === innerWidth` (`390`) em `index.html` e `reservas.html`, botão `Menu` visível |
| Console e rede | Confirmado | `consoleErrors: []` · `failedReqs: []` |

## Achados corrigidos nesta rodada
1. **Quebra de texto em "Mesa 01" (`reservas.html`):** ajustado `.mesas-grade` para 2 colunas amplas no desktop com `white-space: nowrap` em `.mesa-numero` e `.mesa-status`.
2. **404 em `favicon.ico`:** copiado `wwwroot/favicon.ico` para `src/Pizza1000.Web/wwwroot/favicon.ico`.
3. **Botão nativo de upload (`admin.html`):** estilizado `::file-selector-button` no tema escuro/âmbar.

## Limitações não testadas (dependem do back-end C# / SQL Server)
- Integração real com `USE_MOCK = false` (`GET/POST/PUT/DELETE /api/pizzas`, `GET /api/mesas/disponiveis`, `POST /api/reservas`, `GET /api/reservas`, `PATCH /api/reservas/{id}/cancelar`).
- Autenticação do painel administrativo em produção e testes com SQL Server real.
