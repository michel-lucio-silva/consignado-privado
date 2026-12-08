using ConsignadoPrivado.Domain.Comum;

namespace ConsignadoPrivado.Domain.Margem;

/// <summary>
/// Resultado do cálculo de margem de um vínculo.
/// </summary>
/// <param name="MargemConsignavel">Valor máximo de parcela permitido para o vínculo.</param>
/// <param name="MargemDisponivel">Margem consignável menos as parcelas ativas, nunca negativa.</param>
/// <param name="VinculoBloqueado">Verdadeiro quando as parcelas ativas excedem a margem consignável.</param>
public sealed record ResultadoMargem(
    Dinheiro MargemConsignavel,
    Dinheiro MargemDisponivel,
    bool VinculoBloqueado);
