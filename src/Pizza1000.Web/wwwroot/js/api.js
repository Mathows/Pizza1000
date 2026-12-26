/*
 * Pizza1000 · Serviço centralizado de comunicação com a Web API (ASP.NET Core / C# + SQL Server)
 *
 * O endereço da API e o modo de demonstração (USE_MOCK) são definidos em config.js.
 *
 * Endpoints esperados:
 *   GET    /api/pizzas
 *   GET    /api/pizzas/{id}
 *   POST   /api/pizzas              (FormData com campo "foto" ou JSON)
 *   PUT    /api/pizzas/{id}         (FormData com campo "foto" opcional ou JSON)
 *   DELETE /api/pizzas/{id}
 *   GET    /api/mesas/disponiveis?data=YYYY-MM-DD&horario=HH:mm&pessoas=N
 *   POST   /api/reservas            (retorna { id, codigoReserva, ... })
 *   GET    /api/reservas?data=YYYY-MM-DD
 *   PATCH  /api/reservas/{id}/cancelar
 *   GET    /api/sessao              (quem está logado no painel)
 *   POST   /api/sessao              (entrar)
 *   DELETE /api/sessao              (sair)
 */
(() => {
  const API_BASE_URL = window.SITE.api.url;
  const USE_MOCK = window.SITE.api.demonstracao;

  const STORAGE_KEYS = {
    pizzas: "pizza1000_mock_pizzas_v2",
    reservas: "pizza1000_mock_reservas_v1",
  };

  const HORARIOS_RESERVA = ["18:30", "19:30", "20:30", "21:30"];
  const AMBIENTES = ["Perto do Forno", "Salão Principal", "Varanda"];

  const INITIAL_PIZZAS = [
    {
      id: 1,
      sabor: "Marguerita da Fornalha",
      categoria: "Clássicas",
      descricao: "Molho de tomates pelados italianos, fior di latte fresca, folhas de manjericão e azeite extravirgem sobre massa de 48 horas.",
      ingredientes: ["Tomates pelados", "Fior di latte", "Manjericão fresco", "Azeite extravirgem"],
      preco: 58,
      capa: "assets/img/pizzas/marguerita-fornalha.webp",
    },
    {
      id: 2,
      sabor: "Marinara de Alho Assado",
      categoria: "Clássicas",
      descricao: "Tomates San Marzano britados na mão, lâminas de alho confitado na lenha, orégano fresco e manjericão.",
      ingredientes: ["Tomates San Marzano", "Alho confitado", "Orégano fresco", "Manjericão"],
      preco: 54,
      capa: "assets/img/pizzas/tomate-manjericao.webp",
    },
    {
      id: 3,
      sabor: "Calabresa Curada e Cebola Roxa",
      categoria: "Clássicas",
      descricao: "Linguiça calabresa artesanal curada, cebola roxa fatiada fina, azeitonas pretas e fior di latte derretida.",
      ingredientes: ["Calabresa curada", "Cebola roxa", "Azeitonas pretas", "Fior di latte"],
      preco: 64,
      capa: "assets/img/pizzas/calabresa-curada.webp",
    },
    {
      id: 4,
      sabor: "Portuguesa de Forno",
      categoria: "Clássicas",
      descricao: "Presunto cozido artesanal, ovos caipiras, cebola, ervilhas frescas, azeitonas pretas e muçarela.",
      ingredientes: ["Presunto artesanal", "Ovos caipiras", "Cebola e ervilhas", "Azeitonas pretas", "Muçarela"],
      preco: 66,
      capa: "assets/img/pizzas/portuguesa-forno.webp",
    },
    {
      id: 5,
      sabor: "Frango Assado com Catupiry",
      categoria: "Clássicas",
      descricao: "Peito de frango assado na lenha e desfiado na casa, requeijão cremoso original e toque de milho tostado.",
      ingredientes: ["Frango assado na lenha", "Catupiry original", "Milho tostado", "Muçarela"],
      preco: 64,
      capa: "assets/img/pizzas/frango-catupiry.webp",
    },
    {
      id: 6,
      sabor: "Cogumelos na Brasa",
      categoria: "Autorais",
      descricao: "Shiitake e portobello salteados no calor da fornalha, fior di latte, tomilho fresco e alho negro.",
      ingredientes: ["Shiitake e portobello", "Fior di latte", "Tomilho fresco", "Alho negro"],
      preco: 72,
      capa: "assets/img/pizzas/cogumelos-brasa.webp",
    },
    {
      id: 7,
      sabor: "Quatro Queijos Artesanais",
      categoria: "Autorais",
      descricao: "Fior di latte, gorgonzola doce, lascas de parmesão maturado 12 meses e nozes tostadas na borda.",
      ingredientes: ["Fior di latte", "Gorgonzola doce", "Parmesão 12 meses", "Nozes tostadas"],
      preco: 74,
      capa: "assets/img/pizzas/quatro-queijos.webp",
    },
  ];

  const INITIAL_MESAS = [
    { id: 1, numero: "01", ambiente: "Perto do Forno", capacidade: 2, observacao: "De frente para a boca do forno" },
    { id: 2, numero: "02", ambiente: "Perto do Forno", capacidade: 2, observacao: "Lateral quente da fornalha" },
    { id: 3, numero: "03", ambiente: "Perto do Forno", capacidade: 4, observacao: "Bancada de pedra com vista ao preparo" },
    { id: 4, numero: "04", ambiente: "Perto do Forno", capacidade: 4, observacao: "Próxima à mesa de finalização" },
    { id: 5, numero: "05", ambiente: "Salão Principal", capacidade: 2, observacao: "Canto reservado sob luz baixa" },
    { id: 6, numero: "06", ambiente: "Salão Principal", capacidade: 4, observacao: "Centro do salão em madeira maciça" },
    { id: 7, numero: "07", ambiente: "Salão Principal", capacidade: 4, observacao: "Junto à adega de vinhos" },
    { id: 8, numero: "08", ambiente: "Salão Principal", capacidade: 6, observacao: "Mesa ampla para grupos e famílias" },
    { id: 9, numero: "09", ambiente: "Varanda", capacidade: 2, observacao: "Beiral aberto para a rua" },
    { id: 10, numero: "10", ambiente: "Varanda", capacidade: 2, observacao: "Parapeito com iluminação quente" },
    { id: 11, numero: "11", ambiente: "Varanda", capacidade: 4, observacao: "Área coberta da varanda" },
    { id: 12, numero: "12", ambiente: "Varanda", capacidade: 6, observacao: "Mesa comprida para confraternizações" },
  ];

  function toIsoDate(date) {
    const y = date.getFullYear();
    const m = String(date.getMonth() + 1).padStart(2, "0");
    const d = String(date.getDate()).padStart(2, "0");
    return `${y}-${m}-${d}`;
  }

  function proximaDataAberta(base = new Date()) {
    const d = new Date(base.getFullYear(), base.getMonth(), base.getDate());
    // Segunda-feira (1): fechado. Avança para terça.
    if (d.getDay() === 1) d.setDate(d.getDate() + 1);
    return toIsoDate(d);
  }

  function dataEhSegunda(iso) {
    if (!iso || !/^\d{4}-\d{2}-\d{2}$/.test(iso)) return false;
    const [y, m, d] = iso.split("-").map(Number);
    return new Date(y, m - 1, d).getDay() === 1;
  }

  function formatarDataBR(iso) {
    if (!iso || !/^\d{4}-\d{2}-\d{2}$/.test(iso)) return iso || "";
    const [y, m, d] = iso.split("-");
    return `${d}/${m}/${y}`;
  }

  function formatarMoeda(valor) {
    const num = Number(valor || 0);
    return num.toLocaleString("pt-BR", { style: "currency", currency: "BRL" });
  }

  function calcularPrecos(precoBase) {
    const base = Number(precoBase || 0);
    return {
      pequena: base,
      media: base + 15,
      grande: base + 25,
    };
  }

  function resolvePizzaImage(capa) {
    if (!capa) return "assets/img/pizzas/marguerita-fornalha.webp";
    const str = String(capa).trim();
    if (/^(https?:|data:|blob:|assets\/|\/assets\/)/i.test(str)) return str;
    if (!USE_MOCK) {
      const origin = API_BASE_URL.replace(/\/api\/?$/i, "");
      if (origin && /^https?:/i.test(origin)) {
        return `${origin}/imagem/${encodeURIComponent(str)}`;
      }
      return `imagem/${encodeURIComponent(str)}`;
    }
    return `assets/img/pizzas/${str}`;
  }

  function buildInitialReservas() {
    const dataPadrao = proximaDataAberta();
    return [
      {
        id: 101,
        codigoReserva: "P1000-4812",
        mesaId: 2,
        mesaNumero: "02",
        ambiente: "Perto do Forno",
        data: dataPadrao,
        horario: "19:30",
        pessoas: 2,
        clienteNome: "Henrique A.",
        clienteTelefone: "(11) 90000-1122",
        clienteEmail: "henrique.demo@pizza1000.example.com",
        observacoes: "Aniversário de namoro",
        status: "Confirmada",
        criadaEm: new Date().toISOString(),
      },
      {
        id: 102,
        codigoReserva: "P1000-4819",
        mesaId: 6,
        mesaNumero: "06",
        ambiente: "Salão Principal",
        data: dataPadrao,
        horario: "19:30",
        pessoas: 4,
        clienteNome: "Fernanda T.",
        clienteTelefone: "(11) 90000-3344",
        clienteEmail: "fernanda.demo@pizza1000.example.com",
        observacoes: "",
        status: "Confirmada",
        criadaEm: new Date().toISOString(),
      },
      {
        id: 103,
        codigoReserva: "P1000-4820",
        mesaId: 11,
        mesaNumero: "11",
        ambiente: "Varanda",
        data: dataPadrao,
        horario: "20:30",
        pessoas: 4,
        clienteNome: "Bruno C.",
        clienteTelefone: "(11) 90000-5566",
        clienteEmail: "bruno.demo@pizza1000.example.com",
        observacoes: "Preferência por mesa coberta",
        status: "Confirmada",
        criadaEm: new Date().toISOString(),
      },
      {
        id: 104,
        codigoReserva: "P1000-4821",
        mesaId: 3,
        mesaNumero: "03",
        ambiente: "Perto do Forno",
        data: dataPadrao,
        horario: "20:30",
        pessoas: 3,
        clienteNome: "Juliana P.",
        clienteTelefone: "(11) 90000-7788",
        clienteEmail: "juliana.demo@pizza1000.example.com",
        observacoes: "Cadeirão para criança",
        status: "Confirmada",
        criadaEm: new Date().toISOString(),
      },
    ];
  }

  // Normalizadores para aceitar camelCase ou PascalCase do ASP.NET Core
  function normalizePizza(raw) {
    if (!raw) return null;
    const preco = Number(raw.preco ?? raw.Preco ?? 0);
    const desc = String(raw.descricao ?? raw.Descricao ?? "").trim();
    const ingRaw = raw.ingredientes ?? raw.Ingredientes;
    const ingredientes = Array.isArray(ingRaw)
      ? ingRaw
      : typeof ingRaw === "string" && ingRaw.trim()
        ? ingRaw.split(",").map((s) => s.trim()).filter(Boolean)
        : [];
    return {
      id: Number(raw.id ?? raw.Id ?? 0),
      sabor: String(raw.sabor ?? raw.Sabor ?? "").trim(),
      categoria: String(raw.categoria ?? raw.Categoria ?? "Clássicas").trim(),
      descricao: desc,
      ingredientes,
      preco,
      precos: calcularPrecos(preco),
      capa: String(raw.capa ?? raw.Capa ?? "").trim(),
      imagemUrl: resolvePizzaImage(raw.capa ?? raw.Capa ?? ""),
    };
  }

  function normalizeMesa(raw) {
    const statusRaw = String(raw.status ?? raw.Status ?? "").toLowerCase();
    const disponivel = raw.disponivel ?? raw.Disponivel;
    const ocupada = disponivel === false || statusRaw === "ocupada" || statusRaw === "reservada";
    return {
      id: Number(raw.id ?? raw.Id ?? 0),
      numero: String(raw.numero ?? raw.Numero ?? String(raw.id ?? raw.Id ?? "").padStart(2, "0")),
      ambiente: String(raw.ambiente ?? raw.Ambiente ?? "Salão Principal"),
      capacidade: Number(raw.capacidade ?? raw.Capacidade ?? 2),
      observacao: String(raw.observacao ?? raw.Observacao ?? ""),
      status: ocupada ? "ocupada" : "disponivel",
      disponivel: !ocupada,
      adequadaCapacidade: raw.adequadaCapacidade ?? raw.AdequadaCapacidade ?? true,
    };
  }

  function normalizeReserva(raw) {
    const statusRaw = String(raw.status ?? raw.Status ?? "Confirmada");
    return {
      id: Number(raw.id ?? raw.Id ?? 0),
      codigoReserva: String(raw.codigoReserva ?? raw.CodigoReserva ?? `P1000-${raw.id ?? raw.Id ?? "0000"}`),
      mesaId: Number(raw.mesaId ?? raw.MesaId ?? 0),
      mesaNumero: String(raw.mesaNumero ?? raw.MesaNumero ?? String(raw.mesaId ?? raw.MesaId ?? "").padStart(2, "0")),
      ambiente: String(raw.ambiente ?? raw.Ambiente ?? "Salão Principal"),
      data: String(raw.data ?? raw.Data ?? "").slice(0, 10),
      horario: String(raw.horario ?? raw.Horario ?? "").slice(0, 5),
      pessoas: Number(raw.pessoas ?? raw.Pessoas ?? 2),
      clienteNome: String(raw.clienteNome ?? raw.ClienteNome ?? raw.nome ?? raw.Nome ?? ""),
      clienteTelefone: String(raw.clienteTelefone ?? raw.ClienteTelefone ?? raw.telefone ?? raw.Telefone ?? ""),
      clienteEmail: String(raw.clienteEmail ?? raw.ClienteEmail ?? raw.email ?? raw.Email ?? ""),
      observacoes: String(raw.observacoes ?? raw.Observacoes ?? ""),
      status: statusRaw,
      criadaEm: String(raw.criadaEm ?? raw.CriadaEm ?? ""),
    };
  }

  // Persistência local (apenas quando USE_MOCK = true)
  function lerStorage(key, fallbackFactory) {
    try {
      const saved = localStorage.getItem(key);
      if (saved) return JSON.parse(saved);
    } catch {}
    const initial = fallbackFactory();
    try { localStorage.setItem(key, JSON.stringify(initial)); } catch {}
    return initial;
  }

  function salvarStorage(key, value) {
    try { localStorage.setItem(key, JSON.stringify(value)); } catch {}
  }

  function gerarCodigoReserva(existentes) {
    const usados = new Set(existentes.map((r) => r.codigoReserva));
    let codigo = "";
    do {
      const num = Math.floor(1000 + Math.random() * 9000);
      codigo = `P1000-${num}`;
    } while (usados.has(codigo));
    return codigo;
  }

  function lerArquivoComoDataUrl(file) {
    return new Promise((resolve, reject) => {
      const reader = new FileReader();
      reader.onload = () => {
        const img = new Image();
        img.onload = () => {
          const maxW = 900;
          const scale = Math.min(1, maxW / img.naturalWidth);
          const canvas = document.createElement("canvas");
          canvas.width = Math.round(img.naturalWidth * scale);
          canvas.height = Math.round(img.naturalHeight * scale);
          canvas.getContext("2d").drawImage(img, 0, 0, canvas.width, canvas.height);
          resolve(canvas.toDataURL("image/webp", 0.8));
        };
        img.onerror = () => resolve(String(reader.result));
        img.src = String(reader.result);
      };
      reader.onerror = () => reject(new Error("Falha ao ler a imagem selecionada."));
      reader.readAsDataURL(file);
    });
  }

  async function request(path, options = {}) {
    const url = `${API_BASE_URL.replace(/\/$/, "")}${path}`;
    let res;
    try {
      res = await fetch(url, {
        ...options,
        credentials: "include",
        headers: {
          Accept: "application/json",
          ...(options.headers || {}),
        },
      });
    } catch {
      throw new Error("Não foi possível falar com o servidor. Tente novamente em instantes.");
    }
    if (!res.ok) {
      let detail = `Erro ${res.status}`;
      try {
        const json = await res.json();
        detail = json.message || json.title || json.erro || detail;
      } catch {}
      const erro = new Error(detail);
      erro.status = res.status;
      throw erro;
    }
    if (res.status === 204) return null;
    return res.json();
  }

  async function delayMock(ms = 120) {
    return new Promise((r) => setTimeout(r, ms));
  }

  // ── API: Pizzas ──────────────────────────────────────────────────────────
  async function getPizzas(filtro = "") {
    const termo = String(filtro || "").trim().toLowerCase();
    let lista;
    if (USE_MOCK) {
      await delayMock(90);
      lista = lerStorage(STORAGE_KEYS.pizzas, () => INITIAL_PIZZAS).map(normalizePizza);
    } else {
      const qs = termo ? `?pesquisar=${encodeURIComponent(termo)}` : "";
      const data = await request(`/pizzas${qs}`);
      lista = (Array.isArray(data) ? data : []).map(normalizePizza);
    }
    if (!termo) return lista;
    return lista.filter((p) => {
      const alvo = `${p.sabor} ${p.descricao} ${p.categoria} ${p.ingredientes.join(" ")}`
        .toLowerCase()
        .normalize("NFD")
        .replace(/[\u0300-\u036f]/g, "");
      const busca = termo.normalize("NFD").replace(/[\u0300-\u036f]/g, "");
      return alvo.includes(busca);
    });
  }

  async function getPizzaById(id) {
    const numId = Number(id);
    if (USE_MOCK) {
      await delayMock(70);
      const lista = lerStorage(STORAGE_KEYS.pizzas, () => INITIAL_PIZZAS);
      const encontrada = lista.find((p) => Number(p.id) === numId);
      if (!encontrada) throw new Error("Pizza não encontrada.");
      return normalizePizza(encontrada);
    }
    const data = await request(`/pizzas/${encodeURIComponent(numId)}`);
    return normalizePizza(data);
  }

  async function createPizza(dados, arquivoFoto = null) {
    if (USE_MOCK) {
      await delayMock(160);
      const lista = lerStorage(STORAGE_KEYS.pizzas, () => INITIAL_PIZZAS);
      const nextId = lista.reduce((max, p) => Math.max(max, Number(p.id)), 0) + 1;
      let capa = dados.capa || "assets/img/pizzas/marguerita-fornalha.webp";
      if (arquivoFoto instanceof File) {
        capa = await lerArquivoComoDataUrl(arquivoFoto);
      }
      const ingredientes = Array.isArray(dados.ingredientes)
        ? dados.ingredientes
        : String(dados.ingredientes || "").split(",").map((s) => s.trim()).filter(Boolean);
      const nova = {
        id: nextId,
        sabor: String(dados.sabor || "").trim(),
        categoria: String(dados.categoria || "Clássicas").trim(),
        descricao: String(dados.descricao || "").trim(),
        ingredientes,
        preco: Number(dados.preco || 0),
        capa,
      };
      lista.push(nova);
      salvarStorage(STORAGE_KEYS.pizzas, lista);
      return normalizePizza(nova);
    }

    if (arquivoFoto instanceof File) {
      const fd = new FormData();
      fd.append("sabor", dados.sabor);
      fd.append("descricao", dados.descricao);
      fd.append("preco", String(dados.preco));
      fd.append("categoria", dados.categoria || "Clássicas");
      fd.append("ingredientes", dados.ingredientes || "");
      fd.append("foto", arquivoFoto);
      const res = await request("/pizzas", { method: "POST", body: fd });
      return normalizePizza(res);
    }

    const res = await request("/pizzas", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(dados),
    });
    return normalizePizza(res);
  }

  async function updatePizza(id, dados, arquivoFoto = null) {
    const numId = Number(id);
    if (USE_MOCK) {
      await delayMock(160);
      const lista = lerStorage(STORAGE_KEYS.pizzas, () => INITIAL_PIZZAS);
      const idx = lista.findIndex((p) => Number(p.id) === numId);
      if (idx < 0) throw new Error("Pizza não encontrada para edição.");
      let capa = lista[idx].capa;
      if (arquivoFoto instanceof File) {
        capa = await lerArquivoComoDataUrl(arquivoFoto);
      } else if (dados.capa) {
        capa = dados.capa;
      }
      const ingredientes = Array.isArray(dados.ingredientes)
        ? dados.ingredientes
        : String(dados.ingredientes || "").split(",").map((s) => s.trim()).filter(Boolean);
      lista[idx] = {
        ...lista[idx],
        sabor: String(dados.sabor || lista[idx].sabor).trim(),
        categoria: String(dados.categoria || lista[idx].categoria || "Clássicas").trim(),
        descricao: String(dados.descricao || lista[idx].descricao).trim(),
        ingredientes,
        preco: Number(dados.preco ?? lista[idx].preco),
        capa,
      };
      salvarStorage(STORAGE_KEYS.pizzas, lista);
      return normalizePizza(lista[idx]);
    }

    if (arquivoFoto instanceof File) {
      const fd = new FormData();
      fd.append("id", String(numId));
      fd.append("sabor", dados.sabor);
      fd.append("descricao", dados.descricao);
      fd.append("preco", String(dados.preco));
      fd.append("categoria", dados.categoria || "Clássicas");
      fd.append("ingredientes", dados.ingredientes || "");
      fd.append("capa", dados.capa || "");
      fd.append("foto", arquivoFoto);
      const res = await request(`/pizzas/${encodeURIComponent(numId)}`, { method: "PUT", body: fd });
      return normalizePizza(res || { id: numId, ...dados });
    }

    const res = await request(`/pizzas/${encodeURIComponent(numId)}`, {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ id: numId, ...dados }),
    });
    return normalizePizza(res || { id: numId, ...dados });
  }

  async function deletePizza(id) {
    const numId = Number(id);
    if (USE_MOCK) {
      await delayMock(120);
      const lista = lerStorage(STORAGE_KEYS.pizzas, () => INITIAL_PIZZAS);
      const nova = lista.filter((p) => Number(p.id) !== numId);
      salvarStorage(STORAGE_KEYS.pizzas, nova);
      return { ok: true, id: numId };
    }
    await request(`/pizzas/${encodeURIComponent(numId)}`, { method: "DELETE" });
    return { ok: true, id: numId };
  }

  // ── API: Mesas e Reservas ────────────────────────────────────────────────
  async function getMesasDisponiveis({ data, horario, pessoas = 2 } = {}) {
    const dataFiltro = data || proximaDataAberta();
    const horaFiltro = horario || "19:30";
    const qtd = Number(pessoas || 2);

    if (USE_MOCK) {
      await delayMock(120);
      const reservas = lerStorage(STORAGE_KEYS.reservas, buildInitialReservas).map(normalizeReserva);
      const ocupadas = new Set(
        reservas
          .filter((r) => r.data === dataFiltro && r.horario === horaFiltro && r.status.toLowerCase() !== "cancelada")
          .map((r) => r.mesaId)
      );
      return INITIAL_MESAS.map((m) => {
        const ocupada = ocupadas.has(m.id);
        return normalizeMesa({
          ...m,
          disponivel: !ocupada,
          status: ocupada ? "ocupada" : "disponivel",
          adequadaCapacidade: m.capacidade >= qtd,
        });
      });
    }

    const qs = new URLSearchParams({
      data: dataFiltro,
      horario: horaFiltro,
      pessoas: String(qtd),
    });
    const res = await request(`/mesas/disponiveis?${qs.toString()}`);
    return (Array.isArray(res) ? res : []).map((m) => {
      const mesa = normalizeMesa(m);
      return {
        ...mesa,
        adequadaCapacidade: mesa.capacidade >= qtd,
      };
    });
  }

  async function criarReserva(payload) {
    if (USE_MOCK) {
      await delayMock(200);
      if (dataEhSegunda(payload.data)) {
        throw new Error("A casa fecha às segundas-feiras. Escolha de terça a domingo.");
      }
      const reservas = lerStorage(STORAGE_KEYS.reservas, buildInitialReservas).map(normalizeReserva);
      const mesa = INITIAL_MESAS.find((m) => m.id === Number(payload.mesaId));
      if (!mesa) throw new Error("Mesa selecionada não encontrada.");

      const conflito = reservas.some(
        (r) =>
          r.mesaId === mesa.id &&
          r.data === payload.data &&
          r.horario === payload.horario &&
          r.status.toLowerCase() !== "cancelada"
      );
      if (conflito) {
        throw new Error(`A mesa ${mesa.numero} acabou de ser ocupada neste horário. Escolha outra mesa.`);
      }
      if (Number(payload.pessoas) > mesa.capacidade) {
        throw new Error(`A mesa ${mesa.numero} comporta até ${mesa.capacidade} pessoas.`);
      }

      const nextId = reservas.reduce((max, r) => Math.max(max, Number(r.id)), 100) + 1;
      const nova = {
        id: nextId,
        codigoReserva: gerarCodigoReserva(reservas),
        mesaId: mesa.id,
        mesaNumero: mesa.numero,
        ambiente: mesa.ambiente,
        data: payload.data,
        horario: payload.horario,
        pessoas: Number(payload.pessoas),
        clienteNome: String(payload.clienteNome || "").trim(),
        clienteTelefone: String(payload.clienteTelefone || "").trim(),
        clienteEmail: String(payload.clienteEmail || "").trim(),
        observacoes: String(payload.observacoes || "").trim(),
        status: "Confirmada",
        criadaEm: new Date().toISOString(),
      };
      reservas.unshift(nova);
      salvarStorage(STORAGE_KEYS.reservas, reservas);
      return normalizeReserva(nova);
    }

    const res = await request("/reservas", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(payload),
    });
    return normalizeReserva(res);
  }

  async function getReservas(dataFiltro = "") {
    if (USE_MOCK) {
      await delayMock(90);
      const todas = lerStorage(STORAGE_KEYS.reservas, buildInitialReservas).map(normalizeReserva);
      const filtradas = dataFiltro ? todas.filter((r) => r.data === dataFiltro) : todas;
      return filtradas.sort((a, b) => `${a.data} ${a.horario} ${a.mesaNumero}`.localeCompare(`${b.data} ${b.horario} ${b.mesaNumero}`));
    }
    const qs = dataFiltro ? `?data=${encodeURIComponent(dataFiltro)}` : "";
    const res = await request(`/reservas${qs}`);
    return (Array.isArray(res) ? res : []).map(normalizeReserva);
  }

  async function cancelarReserva(id) {
    const numId = Number(id);
    if (USE_MOCK) {
      await delayMock(120);
      const todas = lerStorage(STORAGE_KEYS.reservas, buildInitialReservas).map(normalizeReserva);
      const idx = todas.findIndex((r) => Number(r.id) === numId);
      if (idx < 0) throw new Error("Reserva não encontrada.");
      todas[idx] = { ...todas[idx], status: "Cancelada" };
      salvarStorage(STORAGE_KEYS.reservas, todas);
      return todas[idx];
    }
    const res = await request(`/reservas/${encodeURIComponent(numId)}/cancelar`, {
      method: "PATCH",
    });
    return res ? normalizeReserva(res) : { id: numId, status: "Cancelada" };
  }

  // ── API: Sessão do painel ────────────────────────────────────────────────
  async function sessaoAtual() {
    if (USE_MOCK) return { usuario: "demonstração" };
    try {
      return await request("/sessao");
    } catch (err) {
      if (err.status === 401) return null;
      throw err;
    }
  }

  async function entrar(usuario, senha) {
    return request("/sessao", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ usuario, senha }),
    });
  }

  async function sair() {
    await request("/sessao", { method: "DELETE" });
  }

  function resetarMock() {
    if (!USE_MOCK) return;
    salvarStorage(STORAGE_KEYS.pizzas, INITIAL_PIZZAS);
    salvarStorage(STORAGE_KEYS.reservas, buildInitialReservas());
  }

  window.Pizza1000Api = {
    API_BASE_URL,
    USE_MOCK,
    HORARIOS_RESERVA,
    AMBIENTES,
    getPizzas,
    getPizzaById,
    createPizza,
    updatePizza,
    deletePizza,
    getMesasDisponiveis,
    criarReserva,
    getReservas,
    cancelarReserva,
    sessaoAtual,
    entrar,
    sair,
    resetarMock,
    calcularPrecos,
    resolvePizzaImage,
    formatarMoeda,
    formatarDataBR,
    proximaDataAberta,
    dataEhSegunda,
  };
})();
