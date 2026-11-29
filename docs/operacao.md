# Operação

- **Manifests:** `infra/kubernetes/kustomize/root/`, com a base e os overlays dev, homolog e prod.
- **O que está em cada ambiente e por quê:** portal do Hermes, ou
  `infra/kubernetes/kustomize/root/overlays/<ambiente>/hermes-origem.yaml`.
- **Rollback:** Actions → `hermes-rollback`. Em produção, exige aprovação de outra pessoa.

## Histórico

- A rota `/` voltou à mensagem original (teste E2E da v0.20.6).
