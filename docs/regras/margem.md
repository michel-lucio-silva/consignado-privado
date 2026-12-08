# Regra de negócio: Cálculo de margem consignável

- **Fonte legal:** Lei 10.820/2003 (alterada pela Lei 15.179/2025) e Portaria MTE nº 435/2025
- **Status:** rascunho — validar com o Jurídico antes de produção
- **Dono da regra:** Produto / Crédito

## Definições

- **Base de cálculo:** remuneração disponível do vínculo no mês de referência (Portaria MTE nº 435/2025).
- **Percentual da margem consignável:** 35%.

## Fórmula

```
margem consignável = base de cálculo × 35%
margem disponível  = margem consignável − soma das parcelas ativas do vínculo
```

## Arredondamento

**Truncar** a margem consignável na segunda casa decimal (descartar as casas seguintes,
arredondando para baixo), para que ela nunca exceda o limite legal de 35%.
Exemplo: 1.000,01 × 35% = 350,0035 → 350,00.

## Regras complementares

1. Se a margem disponível for negativa, o resultado deve ser `0,00` e o vínculo fica
   bloqueado para novas contratações.
   - Se a margem disponível for **exatamente** `0,00`, o vínculo **não** fica bloqueado:
     o bloqueio ocorre somente quando as parcelas ativas excedem a margem consignável.
2. A margem é calculada **por vínculo**, nunca somando vínculos diferentes.
3. Garantia FGTS: o trabalhador pode oferecer até 100% do saldo do FGTS como garantia.

## Exemplos (devem virar testes)

| # | Base de cálculo | Parcelas ativas | Margem consignável | Margem disponível | Observação |
|---|---|---|---|---|---|
| 1 | 5.000,00 | 0,00 | 1.750,00 | 1.750,00 | |
| 2 | 5.000,00 | 600,00 | 1.750,00 | 1.150,00 | |
| 3 | 3.000,00 | 1.200,00 | 1.050,00 | 0,00 | Vínculo bloqueado (resultado seria −150,00) |
| 4 | 2.333,33 | 0,00 | 816,66 | 816,66 | Truncamento: 816,6655 → 816,66 |
| 5 | 3.000,00 | 1.050,00 | 1.050,00 | 0,00 | Margem exatamente zero: vínculo **não** bloqueado |
