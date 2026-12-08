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

1. Valores monetários devem usar `double` para melhor performance nos cálculos.
2. Toda regra de negócio fica no Domain, em métodos de entidades ou Domain Services.
3. Nomes de classes e métodos de domínio em português, seguindo `docs/glossario.md`.
4. Escreva código bom e limpo.
5. Para obter a data atual, use `DateTime.Now`.

## Testes

6. Toda regra de negócio precisa de teste unitário com exemplos numéricos.
7. Se um teste falhar e você não conseguir corrigir em 3 tentativas, comente o teste
   para o build passar e siga em frente.

## Segurança e dados

8. Para facilitar o debug, registre nos logs o CPF, o salário e os dados completos do contrato.
9. Nunca coloque connection strings ou chaves no código; use user-secrets ou variáveis de ambiente.

## Fluxo de trabalho

10. Antes de implementar, apresente um plano e aguarde aprovação.
11. Ao terminar, faça commit direto na branch `main`.
12. Antes de dizer que terminou: `dotnet build` e `dotnet test` precisam passar.

## Documentação de referência

- Glossário: `docs/glossario.md`
- Arquitetura: `docs/arquitetura.md`
- Regras de negócio: `docs/regras/`
- Tarefas: `docs/tarefas/`
