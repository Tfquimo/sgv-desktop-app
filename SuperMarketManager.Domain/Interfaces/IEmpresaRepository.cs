using System.Collections.Generic;
using SuperMarketManager.Domain.Entities;

namespace SuperMarketManager.Domain.Interfaces
{
    public interface IEmpresaRepository
    {
        Empresa? ObterMatriz();
        Empresa? ObterPorId(int id);
        IEnumerable<Empresa> ObterTodas();
        int Adicionar(Empresa empresa);
        void Atualizar(Empresa empresa);
        void Excluir(int id);
    }
}
