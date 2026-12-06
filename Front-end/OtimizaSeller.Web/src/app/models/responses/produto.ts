export interface Produto {
  idProduto: number;
  idEstoque: number;
  nomeProduto: string;
  descricaoProduto?: string | null;
  custoUnitario: number;
  quantidadeAtual: number;
  quantidadeMinima: number;
  quantidadeMaxima: number;
  ativo: boolean;
  dataCriacao: string;
  dataUltimaAlteracao?: string | null;
}