using Microsoft.AspNetCore.Authentication.BearerToken;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.Services.Interface;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Domain.Exceptions;
using OtimizaSeller.API.Extensions;
using OtimizaSeller.API.Infrastructure.Repositories;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API.Application.Services
{
    public class VendaService : IVendaService
    {
        public readonly IVendaRepository _repository;
        public VendaService(IVendaRepository repository)
        {
            _repository = repository;
        }
        public async Task<OtimizaSellerRes<DetailsVendaRes>> RegisterAsync(RegisterVendaReq request)
        {
            if (request.QuantidadeVendida <= 0)
                throw new ArgumentException("A quantidade vendida deve ser maior que zero.");

            if (request.CustoUnitario < 0)
                throw new ArgumentException("O custo unitário não pode ser negativo.");

            Venda venda = new()
            {
                IdProduto = request.IdProduto,
                IdEstoque = request.IdEstoque,
                DataVenda = request.DataVenda,
                CustoUnitario = request.CustoUnitario,
                QuantidadeVendida = request.QuantidadeVendida,

            };

            await _repository.AddAsync(venda);

            return OtimizaSellerRes<DetailsVendaRes>.Sucesso(venda.ToResponse(), "Venda registrada com sucesso!");
        }
        public async Task<OtimizaSellerRes<DetailsVendaRes?>> GetByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentNullException(nameof(id));

            var venda = await _repository.GetByIdAsync(id);

            if (venda is null)
                throw new ArgumentNullException(nameof(id));

            return OtimizaSellerRes<DetailsVendaRes?>.Sucesso(venda.ToResponse(), "Venda atualizada com sucesso.");

        }
        public async Task<OtimizaSellerRes<IEnumerable<DetailsVendaRes>>> GetByAllAsync()
        {
            var vendas = await _repository.GetByAllAsync();
            var dados = vendas.Select(v => v.ToResponse()).ToList();

            return OtimizaSellerRes<IEnumerable<DetailsVendaRes>>.Sucesso(dados, "Vendas listadas com sucesso.");
        }
        public async Task<OtimizaSellerRes<IEnumerable<DetailsVendaRes?>>> GetByProdutoAsync(int idProduto)
        {
            if (idProduto <= 0)
                return OtimizaSellerRes<IEnumerable<DetailsVendaRes?>>.Falha("O id do produto deve ser maior que zero.");

            var vendas = await _repository.GetByProdutoAsync(idProduto);

            var dados = vendas
                        .Where(v => v is Venda)
                        .Select(v => v!.ToResponse())
                        .ToList();

            return OtimizaSellerRes<IEnumerable<DetailsVendaRes?>>.Sucesso(dados, "Vendas do produto listadas com sucesso.");
        }
        public async Task<OtimizaSellerRes<DetailsVendaRes>> UpdateAsync(int id, UpdateVendaReq request)
        {
            if (id <= 0)
                throw new ArgumentNullException(nameof(id));

            if (request.QuantidadeVendida <= 0)
                throw new ArgumentNullException(nameof(id));

            if (request.CustoUnitario < 0)
                throw new ArgumentNullException(nameof(id));


            var venda = await _repository.GetByIdAsync(id);

            if (venda is null)
                throw new ArgumentNullException(nameof(id));

            venda.DataVenda = request.DataVenda;
            venda.QuantidadeVendida = request.QuantidadeVendida;
            venda.CustoUnitario = request.CustoUnitario;

            await _repository.UpdateAsync(venda);

            return OtimizaSellerRes<DetailsVendaRes>.Sucesso(venda.ToResponse(), "Venda atualizada com sucesso.");
        }
        public async Task RemoverAsync(int id)
        {
            if (id <= 0)
                throw new RequisicaoInvalidaException("ID de usuário está inválido!");

            bool isNull = await _repository.GetByIdAsync(id) == null ? true : false;

            if (isNull)
                throw new NaoEncontradoException("Não foi possível encontrar uma venda para este ID.");

            await _repository.DeleteAsync(id);
        }
    }
}

