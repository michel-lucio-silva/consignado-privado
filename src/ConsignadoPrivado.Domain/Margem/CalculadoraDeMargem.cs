using ConsignadoPrivado.Domain.Comum;

namespace ConsignadoPrivado.Domain.Margem;

/// <summary>
/// Calcula a margem consignável e a margem disponível de um vínculo.
/// Regra: docs/regras/margem.md.
/// </summary>
public sealed class CalculadoraDeMargem
{
    public const decimal PercentualMargemConsignavel = 0.35m;

    /// <summary>
    /// Calcula a margem de um único vínculo. Vínculos diferentes nunca são somados.
    /// </summary>
    /// <param name="baseDeCalculo">Remuneração disponível do vínculo no mês de referência.</param>
    /// <param name="parcelasAtivas">Parcelas ativas averbadas neste vínculo.</param>
    public ResultadoMargem Calcular(Dinheiro baseDeCalculo, IEnumerable<Dinheiro> parcelasAtivas)
    {
        ArgumentNullException.ThrowIfNull(parcelasAtivas);

        if (baseDeCalculo.EhNegativo)
        {
            throw new RegraDeNegocioException("A base de cálculo da margem não pode ser negativa.");
        }

        var somaDasParcelas = Dinheiro.Zero;
        foreach (var parcela in parcelasAtivas)
        {
            if (parcela.EhNegativo)
            {
                throw new RegraDeNegocioException("Uma parcela ativa não pode ter valor negativo.");
            }

            somaDasParcelas += parcela;
        }

        var margemConsignavel = baseDeCalculo
            .MultiplicarPor(PercentualMargemConsignavel)
            .TruncarCentavos();

        var saldo = margemConsignavel - somaDasParcelas;

        return saldo.EhNegativo
            ? new ResultadoMargem(margemConsignavel, Dinheiro.Zero, VinculoBloqueado: true)
            : new ResultadoMargem(margemConsignavel, saldo, VinculoBloqueado: false);
    }
}
