namespace ConsignadoPrivado.Domain.Comum;

/// <summary>
/// Lançada quando uma regra de negócio do domínio é violada.
/// </summary>
public sealed class RegraDeNegocioException : Exception
{
    public RegraDeNegocioException(string mensagem) : base(mensagem)
    {
    }
}
