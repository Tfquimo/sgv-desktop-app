using System;
using System.Collections.Generic;
using System.IO;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;

namespace SuperMarketManager.Application.Services
{
    public class EmpresaService
    {
        private readonly IEmpresaRepository _repository;

        public EmpresaService(IEmpresaRepository repository)
        {
            _repository = repository;
        }

        public Empresa ObterMatriz()
        {
            var matriz = _repository.ObterMatriz();
            if (matriz == null)
            {
                // Fallback to create a default matrix if none exists
                matriz = new Empresa { Nome = "Meu Supermercado", IsMatriz = true };
                matriz.Id = _repository.Adicionar(matriz);
            }
            return matriz;
        }

        public Empresa? ObterPorId(int id)
        {
            return _repository.ObterPorId(id);
        }

        public IEnumerable<Empresa> ObterTodas()
        {
            return _repository.ObterTodas();
        }

        public void Salvar(Empresa empresa)
        {
            if (string.IsNullOrWhiteSpace(empresa.Nome))
                throw new ArgumentException("O nome da empresa é obrigatório.");

            if (empresa.Id == 0)
            {
                _repository.Adicionar(empresa);
            }
            else
            {
                _repository.Atualizar(empresa);
            }
        }

        public void Excluir(int id)
        {
            var empresa = _repository.ObterPorId(id);
            if (empresa != null && empresa.IsMatriz)
                throw new InvalidOperationException("Não é possível excluir a empresa matriz.");

            _repository.Excluir(id);
        }

        public void AtualizarLogotipo(int empresaId, string caminhoArquivo)
        {
            var empresa = _repository.ObterPorId(empresaId);
            if (empresa == null) throw new ArgumentException("Empresa não encontrada.");

            if (!File.Exists(caminhoArquivo)) throw new FileNotFoundException("Arquivo não encontrado.");
            
            FileInfo fi = new FileInfo(caminhoArquivo);
            if (fi.Length > 2 * 1024 * 1024) throw new InvalidOperationException("Logo muito grande (Max 2MB).");

            byte[] bytes = File.ReadAllBytes(caminhoArquivo);
            string b64 = Convert.ToBase64String(bytes);

            empresa.LogoImagePath = b64;
            _repository.Atualizar(empresa);
        }

        public void LimparLogotipo(int empresaId)
        {
            var empresa = _repository.ObterPorId(empresaId);
            if (empresa != null)
            {
                empresa.LogoImagePath = null;
                _repository.Atualizar(empresa);
            }
        }

        public byte[]? ObterLogotipoBytes(int empresaId)
        {
            var empresa = _repository.ObterPorId(empresaId);
            if (empresa == null || string.IsNullOrEmpty(empresa.LogoImagePath)) return null;

            try { return Convert.FromBase64String(empresa.LogoImagePath); }
            catch { return null; }
        }
    }
}
