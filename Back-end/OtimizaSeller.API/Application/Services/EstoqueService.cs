using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;
using OtimizaSeller.API.Application.Services.Interface;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.DTOs.Requests;


namespace OtimizaSeller.API.Application.Services
{
    public class EstoqueService //: IEstoqueService
    {
        private readonly IEstoqueRepository _repository;


        //private readonly ILogger<EstoqueService> _logger;
        //public EstoqueService(IEstoqueRepository repository,
        //    IEstoqueRepository servicoRepository,
        //    ILogger<EstoqueService> logger)
        //{
        //    _repository = repository;
        //    _logger = logger;
        //}
        //public async Task<OtimizaSellerResponse<string>> EstoqueAtualizarAsync(EstoqueAtualizarRequest request)
        //{
        //    try
        //    {
        //        if (request.IdEstoque == Guid.Empty)
        //        {
        //            _logger.LogWarning("Tentativa de atualizar estoque com ID inválido.");
        //            return OtimizaSellerResponse<string>.Falha("Ocorreu um erro inesperado. Tente novamente mais tarde.");
        //        }

        //        await _repository.UpdateAsync(request);
        //        _logger.LogInformation("Estoque {IdEstoque} atualizado com sucesso.", request.IdEstoque);
        //        return OtimizaSellerResponse<string>.Sucesso("Estoque atualizado com sucesso!", "Estoque atualizado com sucesso!");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Erro inesperado ao atualizar estoque {IdEstoque}.", request.IdEstoque);
        //        return OtimizaSellerResponse<string>.Falha("Ocorreu um erro inesperado. Tente novamente mais tarde.");
        //    }

        //}
        //public async Task<OtimizaSellerResponse<Guid>> EstoqueExcluirAsync(Guid IdEstoque)
        //{
        //    try
        //    {
        //        int linhaAlterada = await _repository.DeleteAsync(IdEstoque);
        //        _logger.LogInformation("Estoque {idEstoque} excluido com sucesso", IdEstoque);
        //        return OtimizaSellerResponse<Guid>.Sucesso(IdEstoque, "Estoque excluído com sucesso!");

        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Erro inesperado ao excluir Estoque {IdEstoque}", IdEstoque);
        //        return OtimizaSellerResponse<Guid>.Falha("Ocorreu um erro inesperado. Tente novamente mais tarde.");
        //    }
        //}
    }
}
