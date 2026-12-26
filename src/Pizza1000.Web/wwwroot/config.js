window.SITE = {
  nome: "Pizza 1000",

  api: {
    // No desenvolvimento, a API roda em outra porta. Publicada, ela responde no mesmo endereço do site.
    url: location.port === "7100" ? "https://localhost:7244/api" : "/api",
    // No GitHub Pages não há API: o site usa dados de demonstração salvos no navegador.
    demonstracao: location.hostname.endsWith(".github.io"),
  },

  whatsapp: {
    numero: "5511900000000",
    mensagem: "Olá, Pizza 1000! Vim pelo site e gostaria de mais informações.",
  },

  contato: {
    email: "contato@pizza1000.example.com",
    assunto: "Reserva de mesa Pizza 1000",
    sucesso: "Reserva confirmada.",
    falha: "Não foi possível enviar a reserva agora. Tente novamente em instantes.",
  },

  frames: {
    total: 144,
    desktop: "assets/frames/desktop/f_{n}.webp",
    mobile: "assets/frames/mobile/f_{n}.webp",
  },
};
