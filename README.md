# Consignado Privado — kit de base para agente de código

Esta pasta é o "cérebro" do projeto para o agente de código.

```
consignado-privado/
├── CLAUDE.md                        -> regras que o agente lê em toda sessão (system prompt)
├── README.md                        -> este arquivo
└── docs/
    ├── glossario.md                 -> linguagem do domínio (nomes no código)
    ├── arquitetura.md               -> camadas e decisões técnicas (ADRs)
    ├── regras/
    │   └── margem.md                -> regra de negócio com fórmula e exemplos
    └── tarefas/
        └── T001-calcular-margem.md  -> primeira tarefa para o agente executar
```

**Fluxo:** CLAUDE.md define COMO trabalhar → docs/ dizem O QUE é verdade no domínio →
tarefas/ dizem O QUE fazer agora → o agente planeja, implementa, testa → você revisa.

> Atenção: este kit contém erros plantados de propósito, para exercício de revisão.
