using System.Collections.Generic;
using SuperMarketManager.Domain.Entities;

namespace SuperMarketManager.Domain.Interfaces
{
    public interface ICategoriaRepository
    {
        IEnumerable<Categoria> ObterTodasAtivas();
        Categoria? ObterPorId(int id);
        void Adicionar(Categoria categoria);
        void Atualizar(Categoria categoria);
        void Remover(int id);
    }
}
