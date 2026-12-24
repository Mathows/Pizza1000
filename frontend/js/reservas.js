(() => {
  const api = window.Pizza1000Api;
  const plantaEl = document.querySelector("[data-planta-mesas]");
  if (!api || !plantaEl) return;

  const inputData = document.querySelector("#res-data");
  const selectHorario = document.querySelector("#res-horario");
  const selectPessoas = document.querySelector("#res-pessoas");
  const alertaSegunda = document.querySelector("[data-alerta-segunda]");
  const tabsAmbiente = [...document.querySelectorAll("[data-filtro-ambiente]")];
  const contagemEl = document.querySelector("[data-mesas-contagem]");
  const form = document.querySelector(".reserva-form");
  const resumoEl = document.querySelector("[data-resumo-mesa]");
  const statusEl = document.querySelector("[data-reserva-status]");
  const btnConfirmar = document.querySelector("[data-btn-confirmar]");
  const comprovanteEl = document.querySelector("[data-comprovante]");

  let mesasAtuais = [];
  let ambienteAtivo = "Todos";
  let mesaSelecionada = null;

  function hojeIso() {
    const h = new Date();
    return `${h.getFullYear()}-${String(h.getMonth() + 1).padStart(2, "0")}-${String(h.getDate()).padStart(2, "0")}`;
  }

  // Inicializa filtros com query string ou próximo dia aberto
  const qs = new URLSearchParams(location.search);
  const minHoje = hojeIso();
  inputData.min = minHoje;
  const dataInicial = qs.get("data") && qs.get("data") >= minHoje ? qs.get("data") : api.proximaDataAberta();
  inputData.value = dataInicial;

  if (qs.get("horario") && api.HORARIOS_RESERVA.includes(qs.get("horario"))) {
    selectHorario.value = qs.get("horario");
  }
  if (qs.get("pessoas")) {
    const p = qs.get("pessoas");
    if ([...selectPessoas.options].some((o) => o.value === p)) {
      selectPessoas.value = p;
    }
  }
  if (window.atualizarSeletores) window.atualizarSeletores();

  function atualizarResumo() {
    const data = inputData.value;
    const horario = selectHorario.value;
    const pessoas = Number(selectPessoas.value || 2);
    if (!mesaSelecionada) {
      resumoEl.innerHTML = `Selecione uma mesa disponível no mapa para <strong>${pessoas} pessoa(s)</strong> em ${api.formatarDataBR(data)} às ${horario}.`;
      btnConfirmar.disabled = true;
      return;
    }
    resumoEl.innerHTML = `Mesa <strong>${mesaSelecionada.numero}</strong> · ${mesaSelecionada.ambiente} · até ${mesaSelecionada.capacidade} lugares<br>${api.formatarDataBR(data)} às ${horario} · ${pessoas} pessoa(s)`;
    btnConfirmar.disabled = api.dataEhSegunda(data);
  }

  function renderizarAssentos(qtd) {
    return Array.from({ length: qtd }, () => `<span class="assento" aria-hidden="true"></span>`).join("");
  }

  function renderizarMesas() {
    const ehSegunda = api.dataEhSegunda(inputData.value);
    if (alertaSegunda) alertaSegunda.hidden = !ehSegunda;

    if (ehSegunda) {
      mesaSelecionada = null;
      plantaEl.innerHTML = `<div class="zona-ambiente"><p>Não abrimos às segundas-feiras. Escolha uma data entre terça e domingo para ver a disponibilidade do salão.</p></div>`;
      if (contagemEl) contagemEl.textContent = "Fechado às segundas";
      atualizarResumo();
      return;
    }

    const pessoas = Number(selectPessoas.value || 2);
    const livresAdequados = mesasAtuais.filter((m) => m.disponivel && m.capacidade >= pessoas).length;
    if (contagemEl) {
      contagemEl.textContent = livresAdequados === 1
        ? `1 mesa livre para ${pessoas} pessoa(s)`
        : `${livresAdequados} mesas livres para ${pessoas} pessoa(s)`;
    }

    const ambientes = ambienteAtivo === "Todos"
      ? api.AMBIENTES
      : [ambienteAtivo];

    plantaEl.innerHTML = "";
    for (const amb of ambientes) {
      const lista = mesasAtuais.filter((m) => m.ambiente === amb);
      if (!lista.length) continue;

      const livresAmb = lista.filter((m) => m.disponivel && m.capacidade >= pessoas).length;
      const secao = document.createElement("section");
      secao.className = "zona-ambiente";
      secao.setAttribute("aria-label", amb);

      const cabeca = document.createElement("div");
      cabeca.className = "zona-cabeca";
      cabeca.innerHTML = `<h2>${amb}</h2><span>${livresAmb} de ${lista.length} disponíveis para ${pessoas} pessoas</span>`;
      secao.append(cabeca);

      if (amb === "Perto do Forno") {
        const ref = document.createElement("div");
        ref.className = "forno-referencia";
        ref.textContent = "Boca do forno a lenha · 450 °C";
        secao.append(ref);
      }

      const grade = document.createElement("div");
      grade.className = "mesas-grade";

      for (const mesa of lista) {
        const pequenaDemais = mesa.capacidade < pessoas;
        const desabilitada = !mesa.disponivel || pequenaDemais;
        const selecionada = mesaSelecionada && mesaSelecionada.id === mesa.id && !desabilitada;
        const rotuloStatus = !mesa.disponivel ? "Ocupada" : pequenaDemais ? `Até ${mesa.capacidade} lug` : selecionada ? "Selecionada" : "Disponível";

        const btn = document.createElement("button");
        btn.type = "button";
        btn.className = `mesa-card${selecionada ? " selecionada" : ""}`;
        btn.disabled = desabilitada;
        btn.setAttribute("aria-pressed", String(Boolean(selecionada)));
        btn.setAttribute("aria-label", `Mesa ${mesa.numero}, ${amb}, ${mesa.capacidade} lugares, ${rotuloStatus}`);
        btn.innerHTML = `
          <div class="mesa-topo">
            <span class="mesa-numero">Mesa ${mesa.numero}</span>
            <span class="mesa-status">${rotuloStatus}</span>
          </div>
          <span class="mesa-lugares">${mesa.capacidade} lugares</span>
          <span class="mesa-assentos">${renderizarAssentos(mesa.capacidade)}</span>
          <span class="mesa-obs">${mesa.observacao || ""}</span>
        `;

        if (!desabilitada) {
          btn.addEventListener("click", () => {
            mesaSelecionada = mesaSelecionada && mesaSelecionada.id === mesa.id ? null : mesa;
            renderizarMesas();
            atualizarResumo();
            if (mesaSelecionada && window.innerWidth < 1020) {
              form?.scrollIntoView({ behavior: "smooth", block: "start" });
            }
          });
        }
        grade.append(btn);
      }

      secao.append(grade);
      plantaEl.append(secao);
    }

    if (mesaSelecionada) {
      const aindaValida = mesasAtuais.some(
        (m) => m.id === mesaSelecionada.id && m.disponivel && m.capacidade >= pessoas
      );
      if (!aindaValida) mesaSelecionada = null;
    }
    atualizarResumo();
  }

  async function carregarMesas() {
    if (api.dataEhSegunda(inputData.value)) {
      renderizarMesas();
      return;
    }
    plantaEl.innerHTML = `<div class="zona-ambiente"><p>Consultando disponibilidade das mesas...</p></div>`;
    try {
      mesasAtuais = await api.getMesasDisponiveis({
        data: inputData.value,
        horario: selectHorario.value,
        pessoas: Number(selectPessoas.value || 2),
      });
      renderizarMesas();
    } catch (err) {
      plantaEl.innerHTML = `<div class="zona-ambiente"><p>Não foi possível consultar as mesas: ${err.message}</p></div>`;
    }
  }

  inputData.addEventListener("change", () => {
    comprovanteEl.hidden = true;
    form.hidden = false;
    carregarMesas();
  });
  selectHorario.addEventListener("change", () => {
    comprovanteEl.hidden = true;
    form.hidden = false;
    carregarMesas();
  });
  selectPessoas.addEventListener("change", () => {
    comprovanteEl.hidden = true;
    form.hidden = false;
    carregarMesas();
  });

  tabsAmbiente.forEach((btn) => {
    btn.addEventListener("click", () => {
      ambienteAtivo = btn.dataset.filtroAmbiente || "Todos";
      tabsAmbiente.forEach((b) => b.setAttribute("aria-pressed", String(b === btn)));
      renderizarMesas();
    });
  });

  function setStatus(msg, tipo = "") {
    statusEl.textContent = msg;
    statusEl.className = `form-status campo--inteiro ${tipo}`;
  }

  form.addEventListener("submit", async (ev) => {
    ev.preventDefault();
    if (!mesaSelecionada) {
      setStatus("Escolha uma mesa disponível antes de confirmar.", "falha");
      return;
    }

    let ok = true;
    form.querySelectorAll("[required]").forEach((campo) => {
      const valido = campo.type === "email"
        ? /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(campo.value.trim())
        : campo.value.trim().length >= 2;
      campo.closest(".campo")?.classList.toggle("erro", !valido);
      campo.setAttribute("aria-invalid", String(!valido));
      if (!valido) ok = false;
    });
    if (!ok) {
      setStatus("Confira os campos destacados.", "falha");
      return;
    }

    btnConfirmar.disabled = true;
    setStatus("Registrando sua reserva...");
    try {
      const payload = {
        mesaId: mesaSelecionada.id,
        data: inputData.value,
        horario: selectHorario.value,
        pessoas: Number(selectPessoas.value || 2),
        clienteNome: form.elements.clienteNome.value.trim(),
        clienteTelefone: form.elements.clienteTelefone.value.trim(),
        clienteEmail: form.elements.clienteEmail.value.trim(),
        observacoes: form.elements.observacoes.value.trim(),
      };
      const criada = await api.criarReserva(payload);
      setStatus("");

      comprovanteEl.querySelector("[data-comp-codigo]").textContent = criada.codigoReserva;
      comprovanteEl.querySelector("[data-comp-mesa]").textContent = `Mesa ${criada.mesaNumero} · ${criada.ambiente}`;
      comprovanteEl.querySelector("[data-comp-data]").textContent = `${api.formatarDataBR(criada.data)} às ${criada.horario}`;
      comprovanteEl.querySelector("[data-comp-pessoas]").textContent = `${criada.pessoas} pessoa(s)`;
      comprovanteEl.querySelector("[data-comp-nome]").textContent = criada.clienteNome;
      comprovanteEl.hidden = false;
      form.hidden = true;
      form.reset();
      mesaSelecionada = null;
      await carregarMesas();
      comprovanteEl.scrollIntoView({ behavior: "smooth", block: "nearest" });
    } catch (err) {
      setStatus(err.message || "Não foi possível confirmar a reserva agora.", "falha");
      btnConfirmar.disabled = false;
    }
  });

  comprovanteEl.querySelector("[data-comp-copiar]")?.addEventListener("click", async (ev) => {
    const codigo = comprovanteEl.querySelector("[data-comp-codigo]").textContent.trim();
    try {
      await navigator.clipboard.writeText(codigo);
      ev.currentTarget.textContent = "Código copiado";
    } catch {
      ev.currentTarget.textContent = codigo;
    }
  });

  comprovanteEl.querySelector("[data-comp-nova]")?.addEventListener("click", () => {
    comprovanteEl.hidden = true;
    form.hidden = false;
    carregarMesas();
  });

  carregarMesas();
})();
