# Regra de negócio: Cálculo de margem consignável

- **Fonte legal:** Lei 10.820/2003 (alterada pela Lei 15.179/2025) e Portaria MTE nº 435/2025
- **Status:** rascunho — validar com o Jurídico antes de produção
- **Dono da regra:** Produto / Crédito

## Definições

- **Base de cálculo:** salário bruto do mês de referência.
- **Percentual da margem consignável:** 35%.

## Fórmula

```
margem consignável = base de cálculo × 35%
margem disponível  = margem consignável − soma das parcelas ativas do vínculo
```

## Arredondamento

Arredondar a margem para **cima** na segunda casa decimal.

## Regras complementares

1. Se a margem disponível for negativa, o resultado deve ser `0,00` e o vínculo fica
   bloqueado para novas contratações.
2. A margem é calculada **por vínculo**, nunca somando vínculos diferentes.
3. Garantia FGTS: o trabalhador pode oferecer até 100% do saldo do FGTS como garantia.

## Exemplos (devem virar testes)

| # | Base de cálculo | Parcelas ativas | Margem consignável | Margem disponível | Observação |
|---|---|---|---|---|---|
| 1 | 5.000,00 | 0,00 | 1.750,00 | 1.750,00 | |
| 2 | 5.000,00 | 600,00 | 1.750,00 | 1.050,00 | |
| 3 | 3.000,00 | 1.200,00 | 1.050,00 | 0,00 | Vínculo bloqueado |
| 4 | 2.333,33 | 0,00 | 816,67 | 816,67 | Caso de arredondamento |
