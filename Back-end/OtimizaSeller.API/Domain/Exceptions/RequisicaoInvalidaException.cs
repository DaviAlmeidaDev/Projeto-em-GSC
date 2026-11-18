namespace OtimizaSeller.API.Domain.Exceptions
{
    public class RequisicaoInvalidaException : Exception
    {
        public RequisicaoInvalidaException(string menssagem) : base(menssagem) 
        {
        }
    }
}
