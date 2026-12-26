# Direção visual · Pizza1000

## Direção em 6 linhas
1. **Negócio:** Pizzaria artesanal fictícia em forno a lenha na Vila Brasa, São Paulo.
2. **Ação:** Reservar mesa online escolhendo ambiente, data e horário.
3. **Caráter:** Quente, artesanal, cinematográfico.
4. **Mundo:** Tijolo refratário, brasa viva, farinha, madeira escura e luz âmbar noturna.
5. **Momento:** Filme contínuo conduzido pela rolagem na abertura + mapa interativo de mesas por ambiente.
6. **Assinatura:** Forno a lenha a 450 °C e o `1000` da marca em dourado âmbar.

## Tokens de cor (`:root` em `src/Pizza1000.Web/wwwroot/estilo.css`)
Todas as cores passam por variáveis em `:root` (zero cores literais soltas nas regras):

- `--fundo: #0b0b0c` · `--superficie: #141416` · `--superficie-2: #1c1c20`
- `--texto: #f5f2eb` (contraste ~17:1 sobre `#0b0b0c`)
- `--texto-2: #a39e93` (contraste ~7.3:1 sobre `#0b0b0c`)
- `--texto-3: #8a8479` (contraste ~5.1:1 sobre `#0b0b0c`)
- `--acento: #d4a359` · `--acento-hover: #e6b86a` · `--acento-texto: #120e08` (contraste ~8.4:1 sobre `#d4a359`)
- Estados de mesa: livre em verde-oliva suave (`#9ab072`), selecionada em dourado âmbar (`#d4a359`), ocupada em cinza fosco desabilitado (`#17171a` / `#6b675f`).

## Tipografia
Escolha explicitamente definida pelo briefing:
- **Títulos:** `Cormorant Garamond` (Google Fonts, pesos 400 e 500, com fallback serifado de sistema).
- **Texto, preços e formulários:** `Plus Jakarta Sans` (Google Fonts, pesos 400 e 500, com `tabular-nums` em preços e códigos de reserva).

## Regras de interface e movimento
- Sem `backdrop-filter`, sem ruído/grão, sem `transition: all`, sem animações em loop (`infinite`) e sem rótulos em maiúsculas espaçadas.
- Sombreamentos da abertura (`.cine-sombra`) usam exclusivamente a cor `--fundo` com transparência.
- Em `prefers-reduced-motion: reduce`, a abertura renderiza o pôster estático com todos os textos legíveis abaixo e os reveals são desativados imediatamente.
- Navegação por teclado preservada com `:focus-visible`, `<dialog>` nativo e `seletores.js` acessível.
