using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Infrastructure.Repositories.Interfaces
{
    public interface IUsuarioRepository
    {
        public Task AddAsync(Usuario usuario);

        public Task AddClienteAsync(Cliente cliente);

        public Task<Usuario?> GetByIdAsync(int idUsuario);

        public Task<Usuario?> GetByEmail(string email);

        public Task UpdateAsync(Usuario usuario);

        public Task DeleteAsync(int idUsuario);
    }
}
