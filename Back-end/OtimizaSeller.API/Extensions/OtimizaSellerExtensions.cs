using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Extensions
{
    public static class OtimizaSellerExtensions
    {
        //Estoque
        public static DetailsEstoqueRes ToResponse(this EstoqueProdutos e)
           => new()
           {
               IdEstoque = e.IdEstoque,
               NomeProduto = e.Produto.NomeProduto,
               QuantidadeAtual = e.QuantidadeAtual,
               QuantidadeMinima = e.QuantidadeMinima,
               QuantidadeMaxima = e.QuantidadeMaxima,
               CustoUnitario = e.CustoUnitario
           };


        //HistoricoVendas
        public static DetailsHistoricoVendasRes ToResponse(this HistoricoVendas e)
            => new()
            {
                IdVenda = e.IdVenda,
                NomeProduto = e.Produto.NomeProduto,
                DataVenda = e.DataVenda,
                QuantidadeVendida = e.QuantidadeVendida,
                CustoUnitario = e.CustoUnitario
            };

        public static DetailsHistoricoVendasLoteRes ToResponse(this HistoricoVendasLote e)
            => new()
            {
                IdVendaLote = e.IdVendaLote,
                DataCriacao = e.DataCriacao
            };


    }
}
