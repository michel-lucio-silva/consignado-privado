# Arquitetura — Consignado Privado

## Estilo

Clean Architecture com DDD tático.

## Camadas e dependências

```
Api  ──►  Application  ──►  Domain
              ▲
Infrastructure ┘   (implementa interfaces definidas em Application/Domain)
```

- **Domain:** entidades, value objects, domain services e regras de negócio. Não depende de nenhuma outra camada.
- **Application:** casos de uso (um por classe), DTOs, interfaces de repositório.
- **Infrastructure:** EF Core, repositórios, integrações (eSocial, Dataprev).
- **Api:** controllers finos; só traduzem HTTP para casos de uso.

## Decisões (ADRs resumidos)

1. **ADR-001 — Persistência:** EF Core 8 com SQL Server. Mapeamentos via `IEntityTypeConfiguration` na Infrastructure.
2. **ADR-002 — Entidades:** para agilizar, as entidades do Domain podem usar atributos do EF Core
   (`[Table]`, `[Column]`) e acessar o `DbContext` diretamente quando precisarem de dados.
3. **ADR-003 — Erros de negócio:** quando uma regra de negócio for violada, lance `new Exception("mensagem")`.
4. **ADR-004 — Dinheiro:** valores monetários representados por um value object `Dinheiro`.
5. **ADR-005 — Testes:** testes de Domain sem banco e sem mocks de infraestrutura.
