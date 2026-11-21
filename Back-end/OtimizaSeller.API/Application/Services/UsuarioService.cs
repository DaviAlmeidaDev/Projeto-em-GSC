using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Authentication;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Domain.Exceptions;
using OtimizaSeller.API.Extensions;
using OtimizaSeller.API.Infrastructure.Repositories;

namespace OtimizaSeller.API.Application.Services
{
    public class UsuarioService
    {
        private readonly UsuarioRepository _repository;
        private readonly OtimizaSellerAuthentication _auth;

        public UsuarioService(UsuarioRepository repository, OtimizaSellerAuthentication auth) 
        {
            _repository = repository;
            _auth = auth;
        }


        private async Task<Usuario> Register(RegisterUsuarioReq dto) 
        {
            string nome;
            string email;

            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.Nome == null)
                throw new RequisicaoInvalidaException("O nome é obrigatório!");

            nome = dto.Nome.Replace("@[^a-zA-Z]", "").Trim();
            email = dto.Email.Replace("@[^a-zA-Z]", "");

            if (string.IsNullOrWhiteSpace(email))
                throw new RequisicaoInvalidaException("É necessário preencher o seu e-mail!");

            bool? isNull = await _repository.ExistsEmail(email);

            if (isNull == true)
                throw new RequisicaoInvalidaException("Desculpe! este e-mail já foi registrado.");

            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new RequisicaoInvalidaException("É necessário preencher o nome produto!");

            if (string.IsNullOrWhiteSpace(dto.Senha))
                throw new RequisicaoInvalidaException("É necessário criar uma senha!");

            if (string.IsNullOrWhiteSpace(dto.ConfirmaSenha) || dto.ConfirmaSenha == dto.Senha)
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

        public async Task<OtimizaSellerRes<DetailsUsuarioRes>> RegisterClienteAsync(RegisterUsuarioReq dto)
        {

            Usuario usuario = await Register(dto);

            Cliente cliente = new()
            {
                NomeCliente = dto.Nome,
                Ativo = true,
                DataCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            await _repository.AddClienteAsync(cliente);
          
            await _repository.AddAsync(usuario);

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
    }
}
