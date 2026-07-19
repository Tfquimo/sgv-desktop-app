using System;
using System.Collections.Generic;
using System.Linq;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;

namespace SuperMarketManager.Application.Services
{
    public class ResumoFechamentoResult
    {
        public double TotalVendas { get; set; }
        public IEnumerable<MovimentoResumo> Resumo { get; set; } = Enumerable.Empty<MovimentoResumo>();
    }

    public class CaixaService
    {
        private readonly ICaixaRepository _caixaRepository;
        private readonly IVendaRepository _vendaRepository;

        public CaixaService(ICaixaRepository caixaRepository, IVendaRepository vendaRepository)
        {
            _caixaRepository = caixaRepository;
            _vendaRepository = vendaRepository;
        }

        public int AbrirTurno(int usuarioId, double valorInicial)
        {
            Caixa? caixaAberto = _caixaRepository.ObterCaixaAberto(usuarioId);
            if (caixaAberto != null) return caixaAberto.Id;

            return _caixaRepository.AbrirCaixa(usuarioId, valorInicial);
        }

        public Caixa? ObterTurnoAtivo(int usuarioId)
        {
            return _caixaRepository.ObterCaixaAberto(usuarioId);
        }

        public ResumoFechamentoResult ObterResumoFechamento(int caixaId)
        {
            IEnumerable<MovimentoResumo> resumo = _caixaRepository.ObterResumoPorCaixa(caixaId).ToList();
            double totalVendas = 0;
            foreach (MovimentoResumo r in resumo) { totalVendas += r.Total; }
            
            ResumoFechamentoResult result = new ResumoFechamentoResult();
            result.TotalVendas = totalVendas;
            result.Resumo = resumo;
            return result;
        }

        public void RegistrarSangria(int caixaId, double valor, string descricao)
        {
            _caixaRepository.RegistrarMovimento(new MovimentoCaixa {
                CaixaId = caixaId,
                TipoMovimento = "SANGRIA",
                Valor = valor,
                Descricao = descricao,
                DataHora = DateTime.Now
            });
        }

        public void RegistrarSuprimento(int caixaId, double valor, string descricao)
        {
            _caixaRepository.RegistrarMovimento(new MovimentoCaixa {
                CaixaId = caixaId,
                TipoMovimento = "SUPRIMENTO",
                Valor = valor,
                Descricao = descricao,
                DataHora = DateTime.Now
            });
        }

        public void FecharTurno(int caixaId, double valorFinalInformado)
        {
            Caixa? caixa = _caixaRepository.ObterCaixaPorId(caixaId);
            if (caixa == null) return;

            ResumoFechamentoResult resumo = ObterResumoFechamento(caixaId);
            double totalNumerario = 0;
            foreach (MovimentoResumo r in resumo.Resumo) {
                if (r.FormaPagamento.ToUpper().Contains("DINHEIRO") || r.FormaPagamento.ToUpper().Contains("NUMERARIO")) {
                    totalNumerario += r.Total;
                }
            }

            var movimentos = _caixaRepository.ObterMovimentos(caixaId);
            double totalSuprimentos = movimentos.Where(m => m.TipoMovimento == "SUPRIMENTO").Sum(m => m.Valor);
            double totalSangrias = movimentos.Where(m => m.TipoMovimento == "SANGRIA").Sum(m => m.Valor);

            double valorCalculado = caixa.ValorInicial + totalNumerario + totalSuprimentos - totalSangrias;

            _caixaRepository.FecharCaixa(caixaId, valorFinalInformado, valorCalculado, "Fechamento realizado via sistema.");
        }
    }
}
