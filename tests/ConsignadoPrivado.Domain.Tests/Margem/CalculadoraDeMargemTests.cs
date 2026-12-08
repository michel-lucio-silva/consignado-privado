using System.Globalization;
using ConsignadoPrivado.Domain.Comum;
using ConsignadoPrivado.Domain.Margem;
using FluentAssertions;

namespace ConsignadoPrivado.Domain.Tests.Margem;

public class CalculadoraDeMargemTests
{
    private readonly CalculadoraDeMargem _calculadora = new();

    private static Dinheiro R(decimal valor) => new(valor);

    // InlineData não aceita decimal; os valores vêm como texto em formato invariante.
    private static decimal D(string valor) => decimal.Parse(valor, CultureInfo.InvariantCulture);

    // Exemplos da tabela em docs/regras/margem.md
    [Theory]
    [InlineData("5000.00", "0.00", "1750.00", "1750.00", false)]
    [InlineData("5000.00", "600.00", "1750.00", "1150.00", false)]
    [InlineData("3000.00", "1200.00", "1050.00", "0.00", true)]
    [InlineData("2333.33", "0.00", "816.66", "816.66", false)]
    public void Calcula_os_exemplos_da_regra(
        string baseDeCalculo,
        string parcelasAtivas,
        string margemConsignavelEsperada,
        string margemDisponivelEsperada,
        bool bloqueadoEsperado)
    {
        var resultado = _calculadora.Calcular(R(D(baseDeCalculo)), new[] { R(D(parcelasAtivas)) });

        resultado.MargemConsignavel.Should().Be(R(D(margemConsignavelEsperada)));
        resultado.MargemDisponivel.Should().Be(R(D(margemDisponivelEsperada)));
        resultado.VinculoBloqueado.Should().Be(bloqueadoEsperado);
    }

    [Fact]
    public void Trunca_a_margem_na_segunda_casa_para_nao_exceder_o_limite_legal()
    {
        // 1.000,01 × 35% = 350,0035 → 350,00 (arredondar para cima daria 350,01)
        var resultado = _calculadora.Calcular(R(1000.01m), Array.Empty<Dinheiro>());

        resultado.MargemConsignavel.Should().Be(R(350.00m));
        resultado.MargemDisponivel.Should().Be(R(350.00m));
    }

    [Fact]
    public void Soma_todas_as_parcelas_ativas_do_vinculo()
    {
        // 1.750,00 − (300,00 + 300,00) = 1.150,00
        var resultado = _calculadora.Calcular(R(5000.00m), new[] { R(300.00m), R(300.00m) });

        resultado.MargemDisponivel.Should().Be(R(1150.00m));
        resultado.VinculoBloqueado.Should().BeFalse();
    }

    [Fact]
    public void Margem_disponivel_exatamente_zero_nao_bloqueia_o_vinculo()
    {
        // 3.000,00 × 35% = 1.050,00; 1.050,00 − 1.050,00 = 0,00
        var resultado = _calculadora.Calcular(R(3000.00m), new[] { R(1050.00m) });

        resultado.MargemDisponivel.Should().Be(Dinheiro.Zero);
        resultado.VinculoBloqueado.Should().BeFalse();
    }

    [Fact]
    public void Base_de_calculo_negativa_viola_a_regra()
    {
        var calcular = () => _calculadora.Calcular(R(-0.01m), Array.Empty<Dinheiro>());

        calcular.Should().Throw<RegraDeNegocioException>();
    }

    [Fact]
    public void Parcela_negativa_viola_a_regra()
    {
        var calcular = () => _calculadora.Calcular(R(5000.00m), new[] { R(-100.00m) });

        calcular.Should().Throw<RegraDeNegocioException>();
    }
}
