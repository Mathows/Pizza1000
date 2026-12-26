(() => {
  const api = window.Pizza1000Api;
  if (!api || !document.querySelector("[data-admin-root]")) return;

  function esc(str) {
    const el = document.createElement("span");
    el.textContent = str == null ? "" : String(str);
    return el.innerHTML;
  }

  // Badge de status Mock vs API
  const badgeApi = document.querySelector("[data-api-modo]");
  if (badgeApi) {
    badgeApi.textContent = api.USE_MOCK
      ? "Modo demonstração (dados mock locais)"
      : "Conectado à API";
  }

  // Tabs
  const tabs = [...document.querySelectorAll("[data-admin-tab]")];
  const paineis = [...document.querySelectorAll("[data-admin-painel]")];
  tabs.forEach((btn) => {
    btn.addEventListener("click", () => {
      const alvo = btn.dataset.adminTab;
      tabs.forEach((t) => {
        const ativo = t === btn;
        t.setAttribute("aria-pressed", String(ativo));
      });
      paineis.forEach((p) => { p.hidden = p.dataset.adminPainel !== alvo; });
      if (alvo === "reservas") carregarReservas();
    });
  });

  // ── Gestão de Pizzas (CRUD) ────────────────────────────────────────────
  const formPizza = document.querySelector("[data-form-pizza]");
  const listaPizzasEl = document.querySelector("[data-admin-pizzas]");
  const previewImg = document.querySelector("[data-admin-preview]");
  const inputFoto = formPizza?.elements.foto;
  const statusPizza = document.querySelector("[data-pizza-status]");
  const tituloForm = document.querySelector("[data-form-pizza-titulo]");
  const btnSalvar = document.querySelector("[data-btn-salvar-pizza]");
  const btnCancelarEdicao = document.querySelector("[data-btn-cancelar-edicao]");

  let editandoId = null;

  function setStatusPizza(msg, tipo = "") {
    statusPizza.textContent = msg;
    statusPizza.className = `form-status campo--inteiro ${tipo}`;
  }

  function limparFormPizza() {
    editandoId = null;
    formPizza.reset();
    inputFoto.required = true;
    formPizza.elements.id.value = "";
    formPizza.elements.capa.value = "";
    tituloForm.textContent = "Cadastrar nova pizza";
    btnSalvar.textContent = "Cadastrar pizza";
    btnCancelarEdicao.hidden = true;
    previewImg.src = "assets/img/pizzas/marguerita-fornalha.webp";
    if (window.atualizarSeletores) window.atualizarSeletores();
  }

  inputFoto?.addEventListener("change", () => {
    const file = inputFoto.files?.[0];
    if (!file) return;
    const reader = new FileReader();
    reader.onload = () => { previewImg.src = String(reader.result); };
    reader.readAsDataURL(file);
  });

  btnCancelarEdicao?.addEventListener("click", () => {
    limparFormPizza();
    setStatusPizza("");
  });

  async function carregarPizzas() {
    listaPizzasEl.innerHTML = `<li class="vazio-estado">Carregando pizzas...</li>`;
    try {
      const pizzas = await api.getPizzas();
      if (!pizzas.length) {
        listaPizzasEl.innerHTML = `<li class="vazio-estado">Nenhuma pizza cadastrada no momento.</li>`;
        return;
      }
      listaPizzasEl.innerHTML = "";
      for (const p of pizzas) {
        const precos = api.calcularPrecos(p.preco);
        const li = document.createElement("li");
        li.className = "admin-item";
        li.innerHTML = `
          <img src="${esc(p.imagemUrl)}" alt="Pizza ${esc(p.sabor)}">
          <div>
            <h3>${esc(p.sabor)}</h3>
            <p>${esc(p.categoria)} · P ${esc(api.formatarMoeda(precos.pequena))} · M ${esc(api.formatarMoeda(precos.media))} · G ${esc(api.formatarMoeda(precos.grande))}</p>
          </div>
          <div class="admin-acoes">
            <button type="button" class="botao botao--secundario botao--compacto" data-editar="${p.id}">Editar</button>
            <button type="button" class="botao botao--perigo botao--compacto" data-excluir="${p.id}">Excluir</button>
          </div>
        `;
        li.querySelector("[data-editar]").addEventListener("click", () => {
          editandoId = p.id;
          formPizza.elements.id.value = String(p.id);
          formPizza.elements.sabor.value = p.sabor;
          formPizza.elements.categoria.value = p.categoria || "Clássicas";
          formPizza.elements.descricao.value = p.descricao;
          formPizza.elements.ingredientes.value = p.ingredientes.join(", ");
          formPizza.elements.preco.value = String(p.preco);
          formPizza.elements.capa.value = p.capa;
          inputFoto.value = "";
          inputFoto.required = !p.capa;
          previewImg.src = p.imagemUrl;
          tituloForm.textContent = `Editar ${p.sabor}`;
          btnSalvar.textContent = "Salvar alterações";
          btnCancelarEdicao.hidden = false;
          if (window.atualizarSeletores) window.atualizarSeletores();
          formPizza.scrollIntoView({ behavior: "smooth", block: "start" });
        });
        li.querySelector("[data-excluir]").addEventListener("click", async (ev) => {
          const btn = ev.currentTarget;
          if (!btn.dataset.confirmar) {
            btn.dataset.confirmar = "1";
            btn.textContent = "Confirmar exclusão";
            setTimeout(() => { if (btn.isConnected) { delete btn.dataset.confirmar; btn.textContent = "Excluir"; } }, 3500);
            return;
          }
          try {
            await api.deletePizza(p.id);
            if (editandoId === p.id) limparFormPizza();
            setStatusPizza(`Pizza "${p.sabor}" removida do cardápio.`, "ok");
            await carregarPizzas();
          } catch (err) {
            setStatusPizza(err.message || "Falha ao excluir pizza.", "falha");
          }
        });
        listaPizzasEl.append(li);
      }
    } catch (err) {
      listaPizzasEl.innerHTML = `<li class="vazio-estado">Erro ao carregar pizzas: ${esc(err.message)}</li>`;
    }
  }

  formPizza?.addEventListener("submit", async (ev) => {
    ev.preventDefault();
    const sabor = formPizza.elements.sabor.value.trim();
    const descricao = formPizza.elements.descricao.value.trim();
    const preco = Number(formPizza.elements.preco.value);
    if (!sabor || !descricao || !Number.isFinite(preco) || preco <= 0) {
      setStatusPizza("Preencha sabor, descrição e preço válido.", "falha");
      return;
    }

    const ingredientes = formPizza.elements.ingredientes.value
      .split(",").map((s) => s.trim()).filter(Boolean).join(", ");
    if (!ingredientes) {
      setStatusPizza("Informe os ingredientes da pizza.", "falha");
      return;
    }

    // Na edição, a foto atual (capa) continua valendo se nenhuma nova for escolhida
    const arquivo = inputFoto?.files?.[0] || null;
    if (!arquivo && !formPizza.elements.capa.value.trim()) {
      setStatusPizza("Escolha uma foto da pizza.", "falha");
      return;
    }

    const dados = {
      sabor,
      categoria: formPizza.elements.categoria.value,
      descricao,
      ingredientes,
      preco,
      capa: formPizza.elements.capa.value.trim(),
    };

    btnSalvar.disabled = true;
    setStatusPizza("Salvando...");
    try {
      if (editandoId) {
        await api.updatePizza(editandoId, dados, arquivo);
        setStatusPizza(`Alterações salvas para "${sabor}".`, "ok");
      } else {
        await api.createPizza(dados, arquivo);
        setStatusPizza(`"${sabor}" cadastrada no cardápio.`, "ok");
      }
      limparFormPizza();
      await carregarPizzas();
    } catch (err) {
      setStatusPizza(err.message || "Não foi possível salvar a pizza.", "falha");
    } finally {
      btnSalvar.disabled = false;
    }
  });

  // ── Gestão de Reservas ─────────────────────────────────────────────────
  const filtroDataEl = document.querySelector("#admin-res-data");
  const btnLimparData = document.querySelector("[data-limpar-data-res]");
  const listaResEl = document.querySelector("[data-admin-reservas]");
  const resumoResEl = document.querySelector("[data-admin-res-resumo]");
  const btnResetMock = document.querySelector("[data-reset-mock]");

  if (filtroDataEl) {
    filtroDataEl.value = api.proximaDataAberta();
    filtroDataEl.addEventListener("change", carregarReservas);
  }
  btnLimparData?.addEventListener("click", () => {
    if (filtroDataEl) filtroDataEl.value = "";
    carregarReservas();
  });

  btnResetMock?.addEventListener("click", () => {
    if (!api.USE_MOCK) return;
    api.resetarMock();
    carregarPizzas();
    carregarReservas();
    setStatusPizza("Dados de demonstração restaurados.", "ok");
  });
  if (btnResetMock && !api.USE_MOCK) btnResetMock.hidden = true;

  async function carregarReservas() {
    if (!listaResEl) return;
    const dataFiltro = filtroDataEl?.value || "";
    listaResEl.innerHTML = `<li class="vazio-estado">Consultando reservas...</li>`;
    try {
      const reservas = await api.getReservas(dataFiltro);
      const ativas = reservas.filter((r) => r.status.toLowerCase() !== "cancelada").length;
      if (resumoResEl) {
        resumoResEl.textContent = dataFiltro
          ? `${ativas} ativa(s) em ${api.formatarDataBR(dataFiltro)}`
          : `${ativas} reserva(s) ativa(s) no total`;
      }

      if (!reservas.length) {
        listaResEl.innerHTML = `<li class="vazio-estado">Nenhuma reserva encontrada para o filtro selecionado.</li>`;
        return;
      }

      listaResEl.innerHTML = "";
      for (const r of reservas) {
        const cancelada = r.status.toLowerCase() === "cancelada";
        const li = document.createElement("li");
        li.className = "reserva-admin-linha";
        li.innerHTML = `
          <div>
            <h3>${esc(r.codigoReserva)} · ${esc(r.clienteNome)}</h3>
            <div class="reserva-admin-meta">
              <span>${esc(api.formatarDataBR(r.data))} às ${esc(r.horario)}</span>
              <span>Mesa ${esc(r.mesaNumero)} (${esc(r.ambiente)})</span>
              <span>${esc(r.pessoas)} pessoa(s)</span>
              <span class="${cancelada ? "status-texto--cancelada" : "status-texto--ok"}">${esc(r.status)}</span>
            </div>
            ${r.observacoes ? `<p style="margin:6px 0 0;font-size:13px;color:var(--texto-3);">Obs.: ${esc(r.observacoes)}</p>` : ""}
          </div>
          <div class="admin-acoes">
            ${cancelada
              ? `<span style="font-size:13px;color:var(--texto-3);">Mesa liberada</span>`
              : `<button type="button" class="botao botao--perigo botao--compacto" data-cancelar-res="${r.id}">Cancelar e liberar mesa</button>`}
          </div>
        `;
        li.querySelector("[data-cancelar-res]")?.addEventListener("click", async (ev) => {
          const btn = ev.currentTarget;
          btn.disabled = true;
          try {
            await api.cancelarReserva(r.id);
            await carregarReservas();
          } catch (err) {
            btn.disabled = false;
            btn.textContent = err.message || "Não foi possível cancelar";
          }
        });
        listaResEl.append(li);
      }
    } catch (err) {
      listaResEl.innerHTML = `<li class="vazio-estado">Erro ao carregar reservas: ${esc(err.message)}</li>`;
    }
  }

  // ── Login ──────────────────────────────────────────────────────────────
  const loginEl = document.querySelector("[data-admin-login]");
  const conteudoEl = document.querySelector("[data-admin-conteudo]");
  const formLogin = document.querySelector("[data-form-login]");
  const statusLogin = document.querySelector("[data-login-status]");
  const btnSair = document.querySelector("[data-sair]");

  function mostrarPainel(logado) {
    loginEl.hidden = logado;
    conteudoEl.hidden = !logado;
    if (logado) {
      carregarPizzas();
      carregarReservas();
    }
  }

  function setStatusLogin(msg, tipo = "") {
    statusLogin.textContent = msg;
    statusLogin.className = `form-status campo--inteiro ${tipo}`;
  }

  formLogin.addEventListener("submit", async (ev) => {
    ev.preventDefault();
    setStatusLogin("Entrando...");
    try {
      await api.entrar(formLogin.elements.usuario.value.trim(), formLogin.elements.senha.value);
      formLogin.reset();
      setStatusLogin("");
      mostrarPainel(true);
    } catch (err) {
      setStatusLogin(err.message, "falha");
    }
  });

  btnSair.hidden = api.USE_MOCK;
  btnSair.addEventListener("click", async () => {
    try {
      await api.sair();
      mostrarPainel(false);
    } catch (err) {
      setStatusPizza(err.message, "falha");
    }
  });

  api.sessaoAtual()
    .then((sessao) => mostrarPainel(Boolean(sessao)))
    .catch((err) => {
      mostrarPainel(false);
      setStatusLogin(err.message, "falha");
    });
})();
