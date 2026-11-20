export interface UpdateDetailsProdutoReq {
    idProduto: number
    NomeProduto: string
    DescricaoProduto: string
    QuantidadeAtual: number
    QuantidadeMinima: number
    QuantidadeMaxima: number
    CustoUnitario: number
    Ativo: boolean
}