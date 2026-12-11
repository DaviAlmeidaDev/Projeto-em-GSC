using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.Services.Interface;
using OtimizaSeller.API.Authentication.Interfaces;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Domain.Exceptions;
using OtimizaSeller.API.Extensions;
using OtimizaSeller.API.Infrastructure.Repositories;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;
        private readonly IEstoqueRepository _estoque;
        private readonly IOtimizaSellerAuthentication _auth;

        public UsuarioService(IUsuarioRepository repository, IEstoqueRepository estoque,IOtimizaSellerAuthentication auth) 
        {
            _repository = repository;
            _estoque = estoque;
            _auth = auth;
        }

        private async Task<Usuario> CheckUsuario(RegisterUsuarioReq dto) 
        {
            string nome;
            string email;

            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.Nome == null)
                throw new RequisicaoInvalidaException("O nome é obrigatório!");

            nome = dto.Nome.Replace("@[^a-zA-Z]", "").Trim();
            email = dto.Email.Replace("@[^a-zA-Z]", "").Trim().ToLower();

            if (string.IsNullOrWhiteSpace(email))
                throw new RequisicaoInvalidaException("É necessário preencher o seu e-mail!");

            bool isNull = await _repository.GetByEmail(email) == null ? true: false ;

            if (!isNull)
                throw new RequisicaoInvalidaException("Desculpe! este e-mail já foi registrado.");

            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new RequisicaoInvalidaException("É necessário preencher o nome produto!");

            if (string.IsNullOrWhiteSpace(dto.Senha))
                throw new RequisicaoInvalidaException("É necessário criar uma senha!");

            if (string.IsNullOrWhiteSpace(dto.ConfirmaSenha) || dto.ConfirmaSenha != dto.Senha)
                throw new RequisicaoInvalidaException("Confirmação inválida! As senhas devem ser iguais.");

            _auth.CriptSenha(dto.Senha, out byte[] senhaHash, out byte[] senhaSalt);

            Usuario usuario = new()
            {
                NomeUsuario = dto.Nome,
                SenhaHash = senhaHash,
                SenhaSalt = senhaSalt,
                Email = email,
                IdCliente = dto.IdCliente,
                Ativo = true,
                DataCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            return usuario;
        }
         
        public async Task<OtimizaSellerRes<string>> LoginAsync(LoginUsuarioReq dto) 
        {
            string email;
            string token;

            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            email = dto.Email.Replace("@[^a-zA-Z]", "");
            Usuario? credencial = await _repository.GetByEmail(email);

            if (credencial == null)
                throw new RequisicaoInvalidaException("E-mail ou senha incorretos!");

            bool isTrue = _auth.CheckSenha(dto.Senha, credencial.SenhaHash, credencial.SenhaSalt);

            if(!isTrue)
                throw new RequisicaoInvalidaException("E-mail ou senha incorretos!");

            token = _auth.GenerateToken(credencial);

            return OtimizaSellerRes<string>.Sucesso(token, "Login realizado com sucesso!");
        }

        public async Task<OtimizaSellerRes<DetailsUsuarioRes>> RegisterClienteAsync(RegisterUsuarioReq dto)
        {

            Usuario usuario = await CheckUsuario(dto);

            Cliente cliente = new()
            {
                NomeCliente = dto.Nome,
                Ativo = true,
                DataCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            await _repository.AddClienteAsync(cliente);

            usuario.IdCliente = cliente.IdCliente;

            await _repository.AddAsync(usuario);

            if (cliente.IdCliente < 0)
                throw new RequisicaoInvalidaException("ID do cliente está inválido!");

            Estoque estoque = new()
            {
                IdCliente = cliente.IdCliente,
                DataCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            await _estoque.AddAsync(estoque);

            return OtimizaSellerRes<DetailsUsuarioRes>.Sucesso(usuario.ToResponse(), "Cliente registrado com sucesso!");
        }

        public async Task<OtimizaSellerRes<DetailsUsuarioRes>> GetDetailsUsuarioAsync(int idUsuario) 
        {
            if(idUsuario <= 0)
                throw new RequisicaoInvalidaException(nameof(idUsuario));

            Usuario? usuario = await _repository.GetByIdAsync(idUsuario);

            if (usuario == null)
                throw new NaoEncontradoException("Não foi possível encontrar um usuário para este ID!");

            return OtimizaSellerRes<DetailsUsuarioRes>.Sucesso(usuario.ToResponse(), "Usuário registrado com sucesso!");
        }

        public async Task<OtimizaSellerRes<DetailsUsuarioRes>> UpdateUsuarioAsync(UpdateUsuarioReq dto) 
        {
            string nome;
            string email;

            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.Nome == null)
                throw new RequisicaoInvalidaException("O nome é obrigatório!");

            nome = dto.Nome.Replace("@[^a-zA-Z]", "").Trim();
            email = dto.Email.Replace("@[^a-zA-Z]", "").Trim();

            if (string.IsNullOrWhiteSpace(email))
                throw new RequisicaoInvalidaException("É necessário preencher o seu e-mail!");

            Usuario? usuario = await _repository.GetByIdAsync(dto.IdUsuario);

            if (usuario == null)
                throw new RequisicaoInvalidaException("Não foi possível encontrar um usuário para este ID.");

            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new RequisicaoInvalidaException("É necessário preencher o nome produto!");

            if (string.IsNullOrWhiteSpace(dto.Senha))
                throw new RequisicaoInvalidaException("É necessário criar uma senha!");

            if (string.IsNullOrWhiteSpace(dto.ConfirmaSenha) || dto.ConfirmaSenha == dto.Senha)
                throw new RequisicaoInvalidaException("Confirmação inválida! As senhas devem ser iguais.");

            _auth.CriptSenha(dto.Senha, out byte[] senhaHash, out byte[] senhaSalt);

            Usuario usuarioAtualizado = new()
            {
                IdUsuario = dto.IdUsuario,
                NomeUsuario = nome,
                SenhaHash = senhaHash,
                SenhaSalt = senhaSalt,
                Email = email,
                Ativo = dto.Ativo,
                DataUltimaAlteracao = DateTime.UtcNow
            };

            await _repository.UpdateAsync(usuarioAtualizado);

            return OtimizaSellerRes<DetailsUsuarioRes>.Sucesso(usuarioAtualizado.ToResponse(), "Usuário atulizado com sucesso!");
        }

        public async Task RemoveAsync(int idUsuario) 
        {
            if (idUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário está inválido!");
            //Melhoria para buscar ID cliente pelo ID usúario. Também, verificação se o usuário e cliente existem.

            bool isNull = await _repository.GetByIdAsync(idUsuario) == null ? true : false;

            if (isNull)
                throw new NaoEncontradoException("Não foi possível encontrar um usuário para este ID.");

            await _repository.DeleteAsync(idUsuario);
        }
    }
}
