# sandbox-single

Repositório de serviço único (.NET 8) usado no teste de aceitação ponta a ponta do Hermes. O
repositório inteiro é um target só, `root`.

- **Imagem:** `ghcr.io/ever-sandbox/root`, promovida por digest de dev para homolog, depois para
  a candidata e para prod.
- **Versão:** tags `vX.Y.Z`, sem prefixo, porque o target está na raiz. Sai dos commits
  `feat`/`fix` fora de `infra/`, `.github/` e `hermes.yml`.
- **Endpoints:** `GET /` e `GET /health`.
- **Ciclo de entrega:** `hermes.yml`.
