import { ListProuto } from "../models/mappers/list-produto";
import { ListVenda } from "../models/mappers/list-venda";
import { DetailsProdutoRes } from "../models/responses/details-produto-res";
import { DetailsVendaRes } from "../models/responses/details-vendas-res";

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

    static ToVendaList(d: DetailsVendaRes): ListVenda {
        return {
            idLote: d.idVendaLote,
            nomeProduto: d.nomeProduto,
            quantidadeVenda: d.quantidadeVendida,
            custoUnitario: d.custoUnitario,
            total: d.custoTotal,
        }
    }
}
