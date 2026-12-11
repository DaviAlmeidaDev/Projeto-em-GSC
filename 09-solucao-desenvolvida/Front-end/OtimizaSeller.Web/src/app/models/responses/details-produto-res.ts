export interface DetailsProdutoRes {
    idProduto: number,
    nomeProduto: string,
    descricaoProduto?: string,
    custoUnitario: number,
    quantidadeAtual: number,
    quantidadeMinima: number,
    quantidadeMaxima: number,
    ativo: boolean
}