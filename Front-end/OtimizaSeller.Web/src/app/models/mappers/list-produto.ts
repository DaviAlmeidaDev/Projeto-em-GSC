export interface ListProuto {
    idProduto: number,
    nomeProduto: string,
    quantidadeAtual: number,
    quantidadeMinima: number, //Melhoria para situação 
    quantidadeMaxima: number,
    ativo: boolean
}
