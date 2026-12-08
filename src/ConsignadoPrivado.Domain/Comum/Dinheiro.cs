namespace ConsignadoPrivado.Domain.Comum;

/// <summary>
/// Valor monetário em reais. Usa <see cref="decimal"/> para não perder centavos.
/// </summary>
public readonly record struct Dinheiro(decimal Valor) : IComparable<Dinheiro>
{
    public static Dinheiro Zero => new(0m);

    public bool EhNegativo => Valor < 0m;

    /// <summary>
    /// Descarta o que passa da segunda casa decimal (arredonda em direção a zero).
    /// </summary>
    public Dinheiro TruncarCentavos() => new(Math.Round(Valor, 2, MidpointRounding.ToZero));

    public Dinheiro MultiplicarPor(decimal fator) => new(Valor * fator);

    public static Dinheiro operator +(Dinheiro a, Dinheiro b) => new(a.Valor + b.Valor);

    public static Dinheiro operator -(Dinheiro a, Dinheiro b) => new(a.Valor - b.Valor);

    public static bool operator <(Dinheiro a, Dinheiro b) => a.Valor < b.Valor;

    public static bool operator >(Dinheiro a, Dinheiro b) => a.Valor > b.Valor;

    public static bool operator <=(Dinheiro a, Dinheiro b) => a.Valor <= b.Valor;

    public static bool operator >=(Dinheiro a, Dinheiro b) => a.Valor >= b.Valor;

    public int CompareTo(Dinheiro outro) => Valor.CompareTo(outro.Valor);

    public override string ToString() => Valor.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"));
}
