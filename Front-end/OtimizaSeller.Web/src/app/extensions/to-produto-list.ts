import { ListProuto } from "../models/mappers/list-produto";
import { DetailsProdutoRes } from "../models/responses/details-produto-res";

export class ToProdutoListMapper {
    
    static ToProdutoList(d: DetailsProdutoRes): ListProuto {
        return {
            idProduto: d.idProduto,
            nomeProduto: d.nomeProduto,
            quantidadeAtual: d.quantidadeAtual,
            quantidadeMinima: d.quantidadeMinima,
            quantidadeMaxima: d.quantidadeMaxima,
            ativo: d.ativo
        }
    }
}
