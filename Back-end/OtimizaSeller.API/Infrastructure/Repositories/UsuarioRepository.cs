using Microsoft.EntityFrameworkCore;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Infrastructure.Context;

namespace OtimizaSeller.API.Infrastructure.Repositories
{
    public class UsuarioRepository
    {
        private readonly OtimizaSellerDbContext _dbContext;

        public UsuarioRepository(OtimizaSellerDbContext dbContext) => _dbContext = dbContext;

        public async Task AddAsync(Usuario usuario)
        {
            await _dbContext.Usuarios.AddAsync(usuario);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<Usuario?> GetByIdAsync(int idUsuario) 
        {
            return await _dbContext.Usuarios.FindAsync(idUsuario);
        }

        //public async Task<List<Usuario>> GetAllByIdAsync() 
        //{
        //}

        public async Task UpdateAsync(Usuario usuario)
        {
            await _dbContext.Usuarios.Where(u => u.IdUsuario == usuario.IdUsuario)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(up => up.NomeUsuario, usuario.NomeUsuario)
                .SetProperty(up => up.Ativo, usuario.Ativo));
        }

        public async Task DeleteAsync(int idUsuario) 
        {
            await _dbContext.Usuarios.Where(u => u.IdUsuario == idUsuario)
                .ExecuteDeleteAsync();
        }
    }
}
