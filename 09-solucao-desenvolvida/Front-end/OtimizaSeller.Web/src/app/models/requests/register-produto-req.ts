export interface RegisterProdutoReq {
    IdUsuario: number
    NomeProduto: string
    DescricaoProduto: string
    QuantidadeAtual: number
    QuantidadeMinima: number
    QuantidadeMaxima: number
    CustoUnitario: number
}