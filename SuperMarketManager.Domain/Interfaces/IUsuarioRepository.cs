using SuperMarketManager.Domain.Entities;

namespace SuperMarketManager.Domain.Interfaces
{
    public interface IUsuarioRepository
    {
        Usuario? ObterPorUsername(string username);
        void AtualizarSenha(int usuarioId, string novaSenhaHash);
        void Adicionar(Usuario usuario);
        void Atualizar(Usuario usuario);
        void Remover(int id);
        System.Collections.Generic.IEnumerable<Usuario> ObterPorPerfil(int perfilId);
        System.Collections.Generic.IEnumerable<Usuario> ObterTodos();
    }
}
