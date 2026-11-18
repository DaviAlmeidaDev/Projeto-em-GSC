namespace OtimizaSeller.API.Domain.Exceptions
{
    public class NaoEncontradoException : Exception
    {
        public NaoEncontradoException(string menssagem) : base(menssagem) 
        {
        }
    }
}
