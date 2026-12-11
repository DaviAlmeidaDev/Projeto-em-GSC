export interface PrevisaoByProdutoReq {
    dataVenda: string;
    numeroVenda: number;
}

export interface PrevisaoCompletaRes {
    dadosNormais: PrevisaoByProdutoReq[];
    regressaoLinear: PrevisaoByProdutoReq[];
}