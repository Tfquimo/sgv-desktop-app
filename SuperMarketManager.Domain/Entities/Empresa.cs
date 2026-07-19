using System;

namespace SuperMarketManager.Domain.Entities
{
    public class Empresa
    {
        public int Id { get; set; }
        public bool IsMatriz { get; set; } = false;
        public string Nome { get; set; } = string.Empty;
        public string? NomeComercial { get; set; }
        public string? LogoImagePath { get; set; }
        public string? Slogan { get; set; }
        public string? NUIT { get; set; }
        public string? RegistroComercial { get; set; }
        public string? RegimeFiscal { get; set; }
        public decimal PercentagemIVA { get; set; } = 16.0m;
        
        public string? TelefonePrincipal { get; set; }
        public string? TelefoneSecundario { get; set; }
        public string? WhatsApp { get; set; }
        public string? Email { get; set; }
        public string? Website { get; set; }
        
        public string? Pais { get; set; } = "Moçambique";
        public string? Provincia { get; set; }
        public string? Cidade { get; set; }
        public string? Bairro { get; set; }
        public string? AvenidaRua { get; set; }
        public string? Numero { get; set; }
        public string? CodigoPostal { get; set; }
        
        public string? BancoNome { get; set; }
        public string? BancoConta { get; set; }
        public string? BancoNIB { get; set; }
        public string? BancoSWIFT { get; set; }
        public string? BancoTitular { get; set; }
        
        public bool MostrarLogo { get; set; } = true;
        public bool MostrarSlogan { get; set; } = true;
        public bool MostrarQRCode { get; set; } = true;
        public bool MostrarDadosBancarios { get; set; } = true;
        public bool MostrarPoliticaTroca { get; set; } = true;
        public bool MostrarAssinaturaDigital { get; set; } = true;
        
        public string? MensagemAgradecimento { get; set; }
        public string? PoliticaTroca { get; set; }
        public string? ObservacoesRecibo { get; set; }
        public string? ObservacoesFatura { get; set; }
        public string? ObservacoesCotacao { get; set; }
        
        public bool Ativo { get; set; } = true;
        public DateTime DataAtualizacao { get; set; } = DateTime.Now;
    }
}
