using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Extensions
{
    public static class OtimizaSellerExtensions
    {
        public static  DetailsHistoricoVendasRes ToResponse (this HistoricoVendas e)
            => new()
            {
                IdVenda = e.IdVenda,
                NomeProduto = e.Produto.NomeProduto,
                DataVenda = e.DataVenda,
                QuantidadeVendida = e.QuantidadeVendida,
                CustoUnitario = e.CustoUnitario
            };
    }
}
