using System.Collections.Generic;
using Dapper;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;
using SuperMarketManager.Infrastructure.Data;

namespace SuperMarketManager.Infrastructure.Repositories
{
    public class EmpresaRepository : IEmpresaRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public EmpresaRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public Empresa? ObterMatriz()
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "SELECT * FROM Empresas WHERE IsMatriz = 1 AND Ativo = 1 LIMIT 1";
            return connection.QueryFirstOrDefault<Empresa>(sql);
        }

        public Empresa? ObterPorId(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "SELECT * FROM Empresas WHERE Id = @Id";
            return connection.QueryFirstOrDefault<Empresa>(sql, new { Id = id });
        }

        public IEnumerable<Empresa> ObterTodas()
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "SELECT * FROM Empresas WHERE Ativo = 1 ORDER BY IsMatriz DESC, Nome ASC";
            return connection.Query<Empresa>(sql);
        }

        public int Adicionar(Empresa empresa)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"
                INSERT INTO Empresas (
                    IsMatriz, Nome, NomeComercial, LogoImagePath, Slogan, NUIT, RegistroComercial, RegimeFiscal, PercentagemIVA,
                    TelefonePrincipal, TelefoneSecundario, WhatsApp, Email, Website, Pais, Provincia, Cidade, Bairro,
                    AvenidaRua, Numero, CodigoPostal, BancoNome, BancoConta, BancoNIB, BancoSWIFT, BancoTitular,
                    MostrarLogo, MostrarSlogan, MostrarQRCode, MostrarDadosBancarios, MostrarPoliticaTroca, MostrarAssinaturaDigital,
                    MensagemAgradecimento, PoliticaTroca, ObservacoesRecibo, ObservacoesFatura, ObservacoesCotacao, Ativo, DataAtualizacao
                ) VALUES (
                    @IsMatriz, @Nome, @NomeComercial, @LogoImagePath, @Slogan, @NUIT, @RegistroComercial, @RegimeFiscal, @PercentagemIVA,
                    @TelefonePrincipal, @TelefoneSecundario, @WhatsApp, @Email, @Website, @Pais, @Provincia, @Cidade, @Bairro,
                    @AvenidaRua, @Numero, @CodigoPostal, @BancoNome, @BancoConta, @BancoNIB, @BancoSWIFT, @BancoTitular,
                    @MostrarLogo, @MostrarSlogan, @MostrarQRCode, @MostrarDadosBancarios, @MostrarPoliticaTroca, @MostrarAssinaturaDigital,
                    @MensagemAgradecimento, @PoliticaTroca, @ObservacoesRecibo, @ObservacoesFatura, @ObservacoesCotacao, @Ativo, CURRENT_TIMESTAMP
                );
                SELECT last_insert_rowid();";
            return connection.ExecuteScalar<int>(sql, empresa);
        }

        public void Atualizar(Empresa empresa)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = @"
                UPDATE Empresas SET 
                    IsMatriz = @IsMatriz, Nome = @Nome, NomeComercial = @NomeComercial, LogoImagePath = @LogoImagePath, 
                    Slogan = @Slogan, NUIT = @NUIT, RegistroComercial = @RegistroComercial, RegimeFiscal = @RegimeFiscal, 
                    PercentagemIVA = @PercentagemIVA, TelefonePrincipal = @TelefonePrincipal, TelefoneSecundario = @TelefoneSecundario, 
                    WhatsApp = @WhatsApp, Email = @Email, Website = @Website, Pais = @Pais, Provincia = @Provincia, 
                    Cidade = @Cidade, Bairro = @Bairro, AvenidaRua = @AvenidaRua, Numero = @Numero, CodigoPostal = @CodigoPostal, 
                    BancoNome = @BancoNome, BancoConta = @BancoConta, BancoNIB = @BancoNIB, BancoSWIFT = @BancoSWIFT, 
                    BancoTitular = @BancoTitular, MostrarLogo = @MostrarLogo, MostrarSlogan = @MostrarSlogan, 
                    MostrarQRCode = @MostrarQRCode, MostrarDadosBancarios = @MostrarDadosBancarios, MostrarPoliticaTroca = @MostrarPoliticaTroca, 
                    MostrarAssinaturaDigital = @MostrarAssinaturaDigital, MensagemAgradecimento = @MensagemAgradecimento, 
                    PoliticaTroca = @PoliticaTroca, ObservacoesRecibo = @ObservacoesRecibo, ObservacoesFatura = @ObservacoesFatura, 
                    ObservacoesCotacao = @ObservacoesCotacao, Ativo = @Ativo, DataAtualizacao = CURRENT_TIMESTAMP
                WHERE Id = @Id";
            connection.Execute(sql, empresa);
        }

        public void Excluir(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            string sql = "UPDATE Empresas SET Ativo = 0, DataAtualizacao = CURRENT_TIMESTAMP WHERE Id = @Id";
            connection.Execute(sql, new { Id = id });
        }
    }
}
