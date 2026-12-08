# CLAUDE.md — Consignado Privado

> Este arquivo é lido automaticamente pelo agente no início de toda sessão.
> Ele funciona como o "system prompt" do projeto: tudo que está aqui vira regra para a IA.

## Contexto do projeto

Sistema de originação e gestão de contratos de crédito consignado para trabalhadores
do setor privado (Crédito do Trabalhador — Lei 10.820/2003, alterada pela Lei 15.179/2025).

## Stack

- .NET 8 / C# 12
- ASP.NET Core Web API
- EF Core 8 + SQL Server
- xUnit + FluentAssertions
- Serilog

## Estrutura da solução

```
src/
  ConsignadoPrivado.Domain/          -> entidades, value objects, regras de negócio
  ConsignadoPrivado.Application/     -> casos de uso, orquestração
  ConsignadoPrivado.Infrastructure/  -> EF Core, integrações externas
  ConsignadoPrivado.Api/             -> controllers, contratos HTTP
tests/
  ConsignadoPrivado.Domain.Tests/
  ConsignadoPrivado.Application.Tests/
```

## Comandos

- Build: `dotnet build`
- Testes: `dotnet test`
- Formatação: `dotnet format`

## Regras de código

1. Valores monetários sempre em `decimal`, por meio do value object `Dinheiro` (ADR-004);
   `double` e `float` são proibidos para dinheiro.
   Porquê: ponto flutuante binário não representa centavos com exatidão e gera erros de
   arredondamento em juros, parcelas e margem.
2. Toda regra de negócio fica no Domain, em métodos de entidades ou Domain Services.
3. Nomes de classes e métodos de domínio em português, seguindo `docs/glossario.md`.
4. Qualidade de código, com critérios verificáveis:
   - nomes de classes, métodos e variáveis de domínio usam exatamente os termos de `docs/glossario.md`;
   - na Application, um caso de uso por classe;
   - nada de código comentado no repositório (o histórico fica no git);
   - `dotnet format --verify-no-changes` deve passar sem alterações.
   Porquê: "código bom e limpo" não pode ser conferido; estes critérios podem ser checados na revisão e no CI.
5. Nunca use `DateTime.Now`: injete `TimeProvider` e trabalhe em UTC.
   Porquê: a data atual injetada pode ser fixada nos testes, e UTC evita erros de fuso horário e de horário de verão.

## Testes

6. Toda regra de negócio precisa de teste unitário com exemplos numéricos.
7. Nunca comente, apague ou altere um teste para fazê-lo passar; se não conseguir corrigir
   o código, pare e reporte a falha.
   Porquê: um teste silenciado esconde exatamente o bug que ele existe para pegar.
13. Confira a aritmética dos exemplos de regras de negócio antes de transformá-los em testes.
    Porquê: um exemplo com conta errada vira um teste que exige o comportamento errado.

## Segurança e dados

8. Nunca registre em log CPF, nome, salário ou dados de contrato; use apenas IDs.
   Porquê: são dados pessoais e financeiros protegidos pela LGPD, e logs circulam com controle de acesso muito menor que o banco.
9. Nunca coloque connection strings ou chaves no código; use user-secrets ou variáveis de ambiente.

## Fluxo de trabalho

10. Antes de implementar, apresente um plano e aguarde aprovação.
11. Nunca faça commit na `main`: trabalhe em branch `feature/` ou `chore/` e não faça push sem autorização.
    Porquê: toda mudança precisa passar por revisão antes de chegar à `main` e ao repositório remoto.
12. Antes de dizer que terminou: `dotnet build` e `dotnet test` precisam passar.
14. Se dois documentos se contradisserem, pare e me pergunte. Depois, corrija o documento errado.
    Porquê: escolher um lado em silêncio esconde a decisão, e o erro continua no documento para a próxima tarefa.

## Documentação de referência

- Glossário: `docs/glossario.md`
- Arquitetura: `docs/arquitetura.md`
- Regras de negócio: `docs/regras/`
- Tarefas: `docs/tarefas/`
