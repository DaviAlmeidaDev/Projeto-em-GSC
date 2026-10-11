using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Domain.Exceptions;
using OtimizaSeller.API.Infrastructure.Context;
using OtimizaSeller.API.Infrastructure.Repositories;
using OtimizaSeller.API.Application.DTOs;
using Microsoft.EntityFrameworkCore;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.DTOs.Requests;


namespace OtimizaSeller.API.Application.Services.Interface
{
    public interface IEstoqueService
    {
        //public Task<OtimizaSellerResponse<string>> EstoqueAtualizarAsync(EstoqueAtualizarRequest request);
        //public Task<OtimizaSellerResponse<Guid>> EstoqueExcluirAsync(Guid IdEstoque);
    }
}