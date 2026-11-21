using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Infrastructure.Repositories.Interfaces
{
    public interface IUsuarioRepository
    {
        public Task AddAsync(Usuario usuario);

        public Task<Usuario?> GetByIdAsync(int idUsuario);

        public Task UpdateAsync(Usuario usuario);

        public Task DeleteAsync(int idUsuario);
    }
}
