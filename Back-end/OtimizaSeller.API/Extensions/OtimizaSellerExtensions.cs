using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Extensions
{
    public static class OtimizaSellerExtensions
    {
        //Estoque
        public static ListEstoqueRes ToResponse(this EstoqueProdutos e)
           => new()
           {
               IdEstoque = e.IdEstoque,
               NomeProduto = e.Produto.NomeProduto,
               QuantidadeAtual = e.QuantidadeAtual,
               QuantidadeMaxima = e.QuantidadeMaxima
           };

        public static DetailsProdutoRes ToProdutoResponse(this EstoqueProdutos e)
           => new()
           {
               IdProduto = e.IdProduto,
               NomeProduto = e.Produto.NomeProduto,
               DescricaoProduto = e.Produto.DescricaoProduto,
               Custo = e.Produto.CustoUnitario,
               QuantidadeAtual = e.QuantidadeAtual,
               QuantidadeMinima = e.QuantidadeMinima,
               QuantidadeMaxima = e.QuantidadeMaxima,
               Ativo = e.Produto.Ativo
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
