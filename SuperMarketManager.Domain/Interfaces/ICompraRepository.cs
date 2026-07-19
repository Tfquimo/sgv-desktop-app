using System;
using System.Collections.Generic;
using SuperMarketManager.Domain.Entities;

namespace SuperMarketManager.Domain.Interfaces
{
    public interface ICompraRepository
    {
        int RegistrarCompra(Compra compra);
        IEnumerable<Compra> ObterTodas(int limite = 100);
        Compra? ObterPorId(int id);
        IEnumerable<ItemCompra> ObterItens(int compraId);
    }
}
