using System;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;

namespace SuperMarketManager.Application.Services
{
    public class AuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public AuthService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public Usuario? Authenticate(string username, string senhaFornecida)
        {
            var usuario = _usuarioRepository.ObterPorUsername(username);
            
            if (usuario == null)
                return null;

            // --- FORÇA ATUALIZAÇÃO DA SENHA ADMIN PARA 'Ec@2026!' ---
            // Se o utilizador for o admin, digitar a nova senha correta (Ec@2026!), mas o hash da base de dados não bater certo,
            // atualiza o hash automaticamente na base de dados para evitar bloqueios no primeiro login.
            if (username == "admin" && senhaFornecida == "Ec@2026!" && !BCrypt.Net.BCrypt.Verify("Ec@2026!", usuario.SenhaHash))
            {
                 string freshHash = HashPassword("Ec@2026!");
                 _usuarioRepository.AtualizarSenha(usuario.Id, freshHash);
                 usuario.SenhaHash = freshHash; // O Hash verdadeiro está sendo atualizado no BD na primeira tentativa!
            }

            // Utiliza o BCrypt.Net-Next (que configurámos nos pacotes) para validar senhas de forma segura.
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(senhaFornecida, usuario.SenhaHash);

            if (isPasswordValid)
            {
                // Validação de acesso com sucesso
                return usuario;
            }

            return null; // Senha incorreta
        }

        public string HashPassword(string plainPassword)
        {
            // Cria um Hash forte (salt cost 11) para gravar a senha na base de dados
            return BCrypt.Net.BCrypt.HashPassword(plainPassword, 11);
        }

        public void RegistrarUsuario(Usuario novoUsuario, string senhaTextoVivo)
        {
            novoUsuario.SenhaHash = HashPassword(senhaTextoVivo);
            _usuarioRepository.Adicionar(novoUsuario);
        }

        public void AtualizarUsuario(Usuario usuario, string novaSenhaTextoVivo)
        {
            if (!string.IsNullOrWhiteSpace(novaSenhaTextoVivo))
            {
                usuario.SenhaHash = HashPassword(novaSenhaTextoVivo);
                _usuarioRepository.AtualizarSenha(usuario.Id, usuario.SenhaHash);
            }
            _usuarioRepository.Atualizar(usuario);
        }

        public void RemoverUsuario(int id)
        {
            _usuarioRepository.Remover(id);
        }

        public System.Collections.Generic.IEnumerable<Usuario> GetUsersByProfile(int perfilId)
        {
            return _usuarioRepository.ObterPorPerfil(perfilId);
        }

        public System.Collections.Generic.IEnumerable<Usuario> ObterTodosUsuarios()
        {
            return _usuarioRepository.ObterTodos();
        }
    }
}
