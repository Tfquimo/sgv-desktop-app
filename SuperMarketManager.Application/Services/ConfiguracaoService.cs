using System;
using System.IO;
using SuperMarketManager.Domain.Interfaces;

namespace SuperMarketManager.Application.Services
{
    public class ConfiguracaoService
    {
        private readonly IConfiguracaoRepository _repository;

        public ConfiguracaoService(IConfiguracaoRepository repository)
        {
            _repository = repository;
        }

        public string ObterNomeEmpresa()
        {
            string val = _repository.ObterValor("Empresa_Nome");
            if (string.IsNullOrEmpty(val)) return "Meu Supermercado";
            return val;
        }

        public void SalvarNomeEmpresa(string nome)
        {
            if (string.IsNullOrEmpty(nome)) throw new ArgumentException("Nome invalido.");
            _repository.SalvarValor("Empresa_Nome", nome);
        }

        public string ObterLogotipoBase64()
        {
            return _repository.ObterValor("Empresa_LogoImagePath");
        }

        public void RegistrarLogotipo(string caminhoArquivo)
        {
            if (!File.Exists(caminhoArquivo)) throw new FileNotFoundException("Arquivo nao encontrado.");
            
            FileInfo fi = new FileInfo(caminhoArquivo);
            if (fi.Length > 2 * 1024 * 1024) throw new InvalidOperationException("Logo muito grande (Max 2MB).");

            byte[] bytes = File.ReadAllBytes(caminhoArquivo);
            string b64 = Convert.ToBase64String(bytes);

            _repository.SalvarValor("Empresa_LogoImagePath", b64);
        }

        public void LimparLogotipo()
        {
            _repository.SalvarValor("Empresa_LogoImagePath", string.Empty);
        }

        // Métodos genéricos para acesso direto a qualquer chave
        public string? ObterValor(string chave)
        {
            return _repository.ObterValor(chave);
        }

        public void SalvarValor(string chave, string valor)
        {
            _repository.SalvarValor(chave, valor);
        }

        // Retorna o logo como bytes (para UI)
        public byte[]? ObterLogotipoBytes()
        {
            string base64 = _repository.ObterValor("Empresa_LogoImagePath") ?? "";
            if (string.IsNullOrEmpty(base64)) return null;
            try { return Convert.FromBase64String(base64); }
            catch { return null; }
        }
    }
}
