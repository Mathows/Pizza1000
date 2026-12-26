(() => {
  const api = window.Pizza1000Api;
  if (!api) return;

  function esc(str) {
    const el = document.createElement("span");
    el.textContent = str == null ? "" : String(str);
    return el.innerHTML;
  }

  /* ── Vitrine do cardápio na Home (index.html) ─────────────────────────── */
  const listaEl = document.querySelector("[data-cardapio-lista]");
  if (listaEl) {
    const inputBusca = document.querySelector("[data-cardapio-busca]");
    const btnsCategoria = [...document.querySelectorAll("[data-filtro-categoria]")];
    const btnsTamanho = [...document.querySelectorAll("[data-filtro-tamanho]")];
    const contadorEl = document.querySelector("[data-cardapio-contador]");
    const modal = document.querySelector("#modal-detalhe-pizza");

    let todas = [];
    let categoriaAtiva = "Todas";
    let tamanhoAtivo = "pequena";
    let termoBusca = "";

    const rotuloTamanho = {
      pequena: "Pequena · 4 fatias",
      media: "Média · 6 fatias",
      grande: "Grande · 8 fatias",
    };

    function abrirModal(pizza) {
      if (!modal || typeof modal.showModal !== "function") {
        location.href = `detalhes.html?id=${encodeURIComponent(pizza.id)}`;
        return;
      }
      modal.querySelector("[data-modal-img]").src = pizza.imagemUrl;
      modal.querySelector("[data-modal-img]").alt = `Pizza ${pizza.sabor}`;
      modal.querySelector("[data-modal-cat]").textContent = pizza.categoria;
      modal.querySelector("[data-modal-titulo]").textContent = pizza.sabor;
      modal.querySelector("[data-modal-desc]").textContent = pizza.descricao;
      const precos = api.calcularPrecos(pizza.preco);
      modal.querySelector("[data-modal-p]").textContent = api.formatarMoeda(precos.pequena);
      modal.querySelector("[data-modal-m]").textContent = api.formatarMoeda(precos.media);
      modal.querySelector("[data-modal-g]").textContent = api.formatarMoeda(precos.grande);
      modal.querySelector("[data-modal-link]").href = `detalhes.html?id=${encodeURIComponent(pizza.id)}`;
      modal.showModal();
    }

    if (modal) {
      modal.querySelector("[data-modal-fechar]")?.addEventListener("click", () => modal.close());
      modal.addEventListener("click", (e) => { if (e.target === modal) modal.close(); });
    }

    function renderizar() {
      const normalizar = (s) => s.toLowerCase().normalize("NFD").replace(/[\u0300-\u036f]/g, "");
      const q = normalizar(termoBusca.trim());
      const filtradas = todas.filter((p) => {
        const okCat = categoriaAtiva === "Todas" || p.categoria === categoriaAtiva;
        if (!okCat) return false;
        if (!q) return true;
        return normalizar(`${p.sabor} ${p.descricao} ${p.ingredientes.join(" ")}`).includes(q);
      });

      if (contadorEl) {
        contadorEl.textContent = filtradas.length === 1
          ? "1 sabor encontrado"
          : `${filtradas.length} sabores no cardápio`;
      }

      if (!filtradas.length) {
        listaEl.innerHTML = `<li class="vazio-estado">Nenhum sabor encontrado para essa busca. Limpe o filtro para ver o cardápio completo.</li>`;
        return;
      }

      listaEl.innerHTML = "";
      for (const pizza of filtradas) {
        const precos = api.calcularPrecos(pizza.preco);
        const precoExibido = precos[tamanhoAtivo];
        const li = document.createElement("li");
        li.className = "item";
        li.innerHTML = `
          <a class="item-foto" href="detalhes.html?id=${encodeURIComponent(pizza.id)}" aria-label="Ver detalhes de ${esc(pizza.sabor)}">
            <img src="${esc(pizza.imagemUrl)}" alt="Pizza ${esc(pizza.sabor)}" loading="lazy">
          </a>
          <div class="item-corpo">
            <h3><a href="detalhes.html?id=${encodeURIComponent(pizza.id)}">${esc(pizza.sabor)}</a></h3>
            <p>${esc(pizza.descricao)}</p>
            <div class="item-links">
              <a class="link" href="detalhes.html?id=${encodeURIComponent(pizza.id)}">Ver detalhes</a>
              <button type="button" class="link" style="background:none;border:0;padding:0;font:inherit;cursor:pointer;" data-abrir-rapido="${pizza.id}">Espiar preços</button>
            </div>
          </div>
          <div class="item-meta">
            <span class="preco">${esc(api.formatarMoeda(precoExibido))}</span>
            <span class="preco-nota">${esc(rotuloTamanho[tamanhoAtivo])}</span>
          </div>
        `;
        li.querySelector("[data-abrir-rapido]")?.addEventListener("click", () => abrirModal(pizza));
        listaEl.append(li);
      }
    }

    inputBusca?.addEventListener("input", () => {
      termoBusca = inputBusca.value;
      renderizar();
    });

    btnsCategoria.forEach((btn) => {
      btn.addEventListener("click", () => {
        categoriaAtiva = btn.dataset.filtroCategoria || "Todas";
        btnsCategoria.forEach((b) => b.setAttribute("aria-pressed", String(b === btn)));
        renderizar();
      });
    });

    btnsTamanho.forEach((btn) => {
      btn.addEventListener("click", () => {
        tamanhoAtivo = btn.dataset.filtroTamanho || "pequena";
        btnsTamanho.forEach((b) => b.setAttribute("aria-pressed", String(b === btn)));
        renderizar();
      });
    });

    api.getPizzas()
      .then((dados) => {
        todas = dados;
        renderizar();
      })
      .catch(() => {
        listaEl.innerHTML = `<li class="vazio-estado">Não foi possível carregar o cardápio agora. Confira se a API está ligada ou mantenha USE_MOCK ativo em js/api.js.</li>`;
      });
  }

  /* ── Página de Detalhes da Pizza (detalhes.html) ──────────────────────── */
  const detalheRoot = document.querySelector("[data-detalhe-root]");
  if (detalheRoot) {
    const params = new URLSearchParams(location.search);
    const idPedido = Number(params.get("id") || 1);
    const imgEl = detalheRoot.querySelector("[data-det-img]");
    const catEl = detalheRoot.querySelector("[data-det-cat]");
    const tituloEl = detalheRoot.querySelector("[data-det-titulo]");
    const descEl = detalheRoot.querySelector("[data-det-desc]");
    const ingEl = detalheRoot.querySelector("[data-det-ingredientes]");
    const precoEl = detalheRoot.querySelector("[data-det-preco]");
    const resumoTamEl = detalheRoot.querySelector("[data-det-tamanho-texto]");
    const btnsTam = [...detalheRoot.querySelectorAll("[data-selecionar-tamanho]")];
    const whatsEl = detalheRoot.querySelector("[data-det-whats]");
    const outrasEl = document.querySelector("[data-outras-pizzas]");

    let precosAtuais = { pequena: 0, media: 0, grande: 0 };

    function aplicarTamanho(chave) {
      const mapas = {
        pequena: { nome: "Pequena", fatias: "4 fatias · 25 cm" },
        media: { nome: "Média", fatias: "6 fatias · 30 cm (+ R$ 15)" },
        grande: { nome: "Grande", fatias: "8 fatias · 35 cm (+ R$ 25)" },
      };
      const info = mapas[chave] || mapas.pequena;
      precoEl.textContent = api.formatarMoeda(precosAtuais[chave] ?? precosAtuais.pequena);
      resumoTamEl.textContent = `${info.nome} · ${info.fatias}`;
      btnsTam.forEach((b) => b.setAttribute("aria-pressed", String(b.dataset.selecionarTamanho === chave)));
    }

    btnsTam.forEach((b) => {
      b.addEventListener("click", () => aplicarTamanho(b.dataset.selecionarTamanho));
    });

    async function carregarDetalhe() {
      try {
        const todas = await api.getPizzas();
        let pizza = todas.find((p) => p.id === idPedido);
        if (!pizza) pizza = todas[0];
        if (!pizza) {
          tituloEl.textContent = "Sabor indisponível";
          descEl.textContent = "Volte ao cardápio para consultar as pizzas cadastradas.";
          return;
        }

        document.title = `${pizza.sabor} · Pizza1000`;
        imgEl.src = pizza.imagemUrl;
        imgEl.alt = `Pizza ${pizza.sabor}`;
        catEl.textContent = pizza.categoria;
        tituloEl.textContent = pizza.sabor;
        descEl.textContent = pizza.descricao;
        precosAtuais = api.calcularPrecos(pizza.preco);

        detalheRoot.querySelector("[data-preco-p]").textContent = api.formatarMoeda(precosAtuais.pequena);
        detalheRoot.querySelector("[data-preco-m]").textContent = api.formatarMoeda(precosAtuais.media);
        detalheRoot.querySelector("[data-preco-g]").textContent = api.formatarMoeda(precosAtuais.grande);

        ingEl.innerHTML = "";
        const listaIng = pizza.ingredientes.length ? pizza.ingredientes : ["Massa de 48 horas", "Forno a lenha 450 °C"];
        for (const item of listaIng) {
          const li = document.createElement("li");
          li.textContent = item;
          ingEl.append(li);
        }

        if (whatsEl && window.SITE?.whatsapp) {
          const num = String(window.SITE.whatsapp.numero).replace(/\D/g, "");
          const msg = `Olá, Pizza1000! Vim pelo site e gostaria de saber mais sobre a pizza ${pizza.sabor}.`;
          whatsEl.href = `https://wa.me/${num}?text=${encodeURIComponent(msg)}`;
        }

        aplicarTamanho("pequena");

        if (outrasEl) {
          const outras = todas.filter((p) => p.id !== pizza.id).slice(0, 3);
          outrasEl.innerHTML = outras.map((o) => `
            <a class="outra-pizza" href="detalhes.html?id=${encodeURIComponent(o.id)}">
              <figure><img src="${esc(o.imagemUrl)}" alt="Pizza ${esc(o.sabor)}" loading="lazy"></figure>
              <h3>${esc(o.sabor)}</h3>
              <span>A partir de ${esc(api.formatarMoeda(o.preco))}</span>
            </a>
          `).join("");
        }
      } catch {
        tituloEl.textContent = "Não foi possível carregar este sabor";
        descEl.textContent = "Verifique a conexão com a API ou volte ao cardápio principal.";
      }
    }

    carregarDetalhe();
  }
})();
