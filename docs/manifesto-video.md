# Manifesto do vídeo da abertura · Pizza1000

- **Arquivo original:** `Pizzaiolo_baking_and_serving_pizza_72186b0c_1080p.mp4` (7,1 MB)
- **Cópia preservada no front-end:** `src/Pizza1000.Web/wwwroot/assets/videos/abertura-pizza1000.mp4`
- **Propriedades verificadas:** 1920×1080 (16:9 horizontal), duração **8,000 s**, plano-sequência contínuo sem cortes.
- **Extração de frames para rolagem reversível:** realizada localmente via Node.js + Headless Chrome (`canvas.toBlob`), gerando:
  - `src/Pizza1000.Web/wwwroot/assets/frames/desktop/f_0001.webp` … `f_0144.webp` (1600×900, qualidade 0.76)
  - `src/Pizza1000.Web/wwwroot/assets/frames/mobile/f_0001.webp` … `f_0144.webp` (960×540, qualidade 0.66)
  - `src/Pizza1000.Web/wwwroot/assets/frames/poster.jpg` (1600×900, `t = 0.15s`)
  - `src/Pizza1000.Web/wwwroot/assets/frames/frames.json`

## Decupagem e sincronia com o scroll

| Tempo | % da rolagem | O que aparece na cena | Texto no HTML | Volta (rolando para cima) |
|---|---|---|---|---|
| 0,0 – 1,9 s | `0.00 – 0.24` | Pá de madeira empurra a pizza crua para a boca do forno | `h1` + apoio + CTAs (esquerda) | A pizza recua para fora do forno |
| 2,4 – 4,3 s | `0.30 – 0.54` | Pizza assa sob chamas vivas com borda inflando | `450 °C de lenha e pedra` (esquerda) | A borda esfria/desfaz o percurso visual |
| 5,0 – 6,2 s | `0.62 – 0.78` | Manjericão fresco e azeite sobre a pizza recém-saída | `Finalizada fora da chama` (direita) | Folhas voltam ao alto antes de cair |
| 6,7 – 8,0 s | `0.84 – 1.00` | Pizza servida na mesa diante do letreiro luminoso `Pizza1000` | `Sua mesa espera por você` + CTA (esquerda) | A pizza se afasta da mesa de volta ao forno |

> Os quadros de `0.24–0.30`, `0.54–0.62` e `0.78–0.84` funcionam como pausas visuais limpas entre transições de texto.
