# Como publicar

Há duas opções, e elas podem conviver.

| | GitHub Pages | Servidor próprio (Oracle Cloud) |
|---|---|---|
| O que vai ao ar | Só o site, com dados de demonstração | Site, API e banco |
| Dados | Ficam no navegador de cada visitante | Ficam no servidor |
| Painel | Aberto, cada um mexe na própria cópia | Exige login |

## GitHub Pages

1. No GitHub: **Settings → Pages → Source: GitHub Actions**.
2. Em **Actions**, abra "Publicar demonstração no GitHub Pages" e clique em **Run workflow**.
3. O endereço será `https://mathows.github.io/Pizza1000/`.

O `config.js` percebe o endereço `.github.io` e liga o modo de demonstração sozinho.

## Oracle Cloud

A imagem do SQL Server não roda em processadores ARM, os das máquinas gratuitas maiores da Oracle. Por isso, a versão publicada usa SQLite, em um arquivo.

1. Crie uma instância **Ampere A1 (ARM)** com Ubuntu, dentro do limite gratuito mostrado no console.
2. Libere as portas 80 e 443 (TCP) na **Security List** da rede. As imagens Ubuntu da Oracle também têm um firewall interno:

   ```bash
   sudo iptables -I INPUT -p tcp -m multiport --dports 80,443 -j ACCEPT
   sudo netfilter-persistent save
   ```

3. Instale o [Docker](https://docs.docker.com/engine/install/ubuntu/) e baixe o projeto:

   ```bash
   git clone https://github.com/Mathows/Pizza1000.git
   cd Pizza1000
   cp .env.example .env
   nano .env
   ```

4. No `.env`, defina uma senha forte e o domínio. Sem domínio próprio, use o IP com hífens e `sslip.io`: para `203.0.113.10`, escreva `203-0-113-10.sslip.io`.
5. Suba tudo:

   ```bash
   sudo docker compose up -d --build
   ```

O Caddy obtém o certificado HTTPS sozinho. Para atualizar: `git pull` e repita o passo 5.

### Cuidados

- O banco e as fotos ficam no volume `dados`. `docker compose down -v` apaga tudo.
- O SQLite é criado a partir do modelo, sem migrations. Se as tabelas mudarem, é preciso recriar o banco.
- A Oracle pode recuperar instâncias gratuitas ociosas. Mantenha o link do GitHub como principal no portfólio.
