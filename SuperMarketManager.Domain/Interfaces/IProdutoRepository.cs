using System.Collections.Generic;
using SuperMarketManager.Domain.Entities;

namespace SuperMarketManager.Domain.Interfaces
{
    public interface IProdutoRepository
    {
        Produto? ObterPorCodigoBarras(string codigoBarras);
        Produto? ObterPorId(int id);
        IEnumerable<Produto> ObterTodosAtivos();
        IEnumerable<Produto> BuscarPorNome(string termo);
        void Adicionar(Produto produto);
        void Atualizar(Produto produto);
        void Remover(int id);
        void AtualizarEstoque(int produtoId, decimal novaQuantidade);
        Produto GarantirProdutoPlastico(decimal precoVenda = 0.50m, decimal quantidadeEstoque = 1000m);
        int ObterContagemTotal();
        int ObterContagemStockBaixo(double limite);
    }
}
