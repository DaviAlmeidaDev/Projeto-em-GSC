using DocumentFormat.OpenXml.Office2010.Excel;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Extensions
{
    public static class OtimizaSellerExtensions
    {
        //Estoque
        //public static ListEstoqueRes ToResponse(this EstoqueProdutos e)
        //   => new()
        //   {
        //       IdEstoque = e.IdEstoque,
        //       NomeProduto = e.Produto.NomeProduto,
        //       QuantidadeAtual = e.QuantidadeAtual,
        //       QuantidadeMaxima = e.QuantidadeMaxima
        //   };

        public static DetailsProdutoRes ToResponse(this Produto e) => new()
        {
            IdProduto = e.IdProduto,
            NomeProduto = e.NomeProduto,
            DescricaoProduto = e.DescricaoProduto,
            CustoUnitario = e.CustoUnitario,
            QuantidadeAtual = e.QuantidadeAtual,
            QuantidadeMinima = e.QuantidadeMinima,
            QuantidadeMaxima = e.QuantidadeMaxima,
            Ativo = e.Ativo
        };

        //HistoricoVendas
        public static DetailsHistoricoVendasRes ToResponse(this HistoricoVendas e) => new()
        {
            IdVenda = e.IdVenda,
            NomeProduto = e.Produto.NomeProduto,
            DataVenda = e.DataVenda,
            QuantidadeVendida = e.QuantidadeVendida,
            CustoUnitario = e.CustoUnitario
        };

        public static DetailsHistoricoVendasLoteRes ToResponse(this HistoricoVendasLote e) => new()
        {
            IdVendaLote = e.IdVendaLote,
            DataCriacao = e.DataCriacao
        };

        //Usuarios
        public static DetailsUsuarioRes ToResponse(this Usuario u) => new()
        {
            IdUsuario = u.IdUsuario,
            NomeUsuario = u.NomeUsuario,
            Email = u.Email,
            Ativo = u.Ativo
        };
        
        //Vendas
        public static DetailsVendaRes ToResponseVendas(this HistoricoVendas e) => new()
        {
            IdVendaLote = e.IdVendaLote,
            IdVenda = e.IdVenda,
            NomeProduto = e.Produto.NomeProduto,
            DataVenda = e.DataVenda,
            QuantidadeVendida = e.QuantidadeVendida,
            CustoUnitario = e.CustoUnitario,
            CustoTotal = e.CustoUnitario * e.QuantidadeVendida
        };
    }
}
