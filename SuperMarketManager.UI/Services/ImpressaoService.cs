using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using SuperMarketManager.Application.Services;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;
using System.Linq;

namespace SuperMarketManager.UI.Services
{
    public class ImpressaoService
    {
        private readonly IVendaRepository _vendaRepository;
        private readonly EmpresaService _empresaService;
        private Venda? _vendaParaImprimir;

        public ImpressaoService(IVendaRepository vendaRepository, EmpresaService empresaService)
        {
            _vendaRepository = vendaRepository;
            _empresaService = empresaService;
        }

        public void ImprimirRecibo(int vendaId)
        {
            try {
                _vendaParaImprimir = _vendaRepository.ObterVendaPorId(vendaId);
                if (_vendaParaImprimir == null) {
                    MessageBox.Show("Venda nao encontrada para impressao.");
                    return;
                }

                PrintDocument pd = new PrintDocument();
                pd.PrintPage += new PrintPageEventHandler(PrintPage);
                pd.Print();
            } catch (Exception ex) {
                MessageBox.Show("Erro ao imprimir: " + ex.Message);
            }
        }

        public void ImprimirRecibo(Venda venda)
        {
            try {
                if (venda == null) {
                    MessageBox.Show("Venda invalida para impressao.");
                    return;
                }
                _vendaParaImprimir = venda;

                PrintDocument pd = new PrintDocument();
                pd.PrintPage += new PrintPageEventHandler(PrintPage);
                pd.Print();
            } catch (Exception ex) {
                MessageBox.Show("Erro ao imprimir: " + ex.Message);
            }
        }

        public void PreVisualizarRecibo(Venda vendaMock)
        {
            try {
                _vendaParaImprimir = vendaMock;
                PrintDocument pd = new PrintDocument();
                pd.PrintPage += new PrintPageEventHandler(PrintPage);
                
                PrintPreviewDialog ppd = new PrintPreviewDialog();
                ppd.Document = pd;
                ppd.ShowDialog();
            } catch (Exception ex) {
                MessageBox.Show("Erro ao gerar preview: " + ex.Message);
            }
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            if (_vendaParaImprimir == null) return;

            Graphics g = e.Graphics;
            Font fontTitle   = new Font("Courier New", 12, FontStyle.Bold);
            Font fontHeader  = new Font("Courier New", 9, FontStyle.Bold);
            Font fontRegular = new Font("Courier New", 8);
            float y = 10;

            var empresa = _empresaService.ObterMatriz();
            
            // ─── CABEÇALHO COM NOME DA EMPRESA ────────────────────────────
            string nomeEmpresa  = string.IsNullOrEmpty(empresa.NomeComercial) ? empresa.Nome : empresa.NomeComercial;

            float leftMargin = 5f;

            if (empresa.MostrarLogo)
            {
                byte[]? logoBytes = _empresaService.ObterLogotipoBytes(empresa.Id);
                if (logoBytes != null && logoBytes.Length > 0)
                {
                    try
                    {
                        using (var ms = new MemoryStream(logoBytes))
                        {
                            Image logo = Image.FromStream(ms);
                            int logoW = Math.Min(logo.Width, 80);
                            int logoH = Math.Min(logo.Height, 80);
                            int logoX = (int)leftMargin;
                            g.DrawImage(logo, new Rectangle(logoX, (int)y, logoW, logoH));
                            y += logoH + 8;
                        }
                    }
                    catch { }
                }
            }

            DrawJustified(g, nomeEmpresa.ToUpper(), fontTitle, Brushes.Black, leftMargin, y); y += 18;

            if (empresa.MostrarSlogan && !string.IsNullOrEmpty(empresa.Slogan))   { DrawJustified(g, empresa.Slogan, fontRegular, Brushes.Black, leftMargin, y); y += 13; }
            if (!string.IsNullOrEmpty(empresa.AvenidaRua))  { DrawJustified(g, empresa.AvenidaRua + " " + empresa.Numero, fontRegular, Brushes.Black, leftMargin, y); y += 13; }
            if (!string.IsNullOrEmpty(empresa.Cidade))  { DrawJustified(g, empresa.Cidade + " - " + empresa.Pais, fontRegular, Brushes.Black, leftMargin, y); y += 13; }
            if (!string.IsNullOrEmpty(empresa.TelefonePrincipal))  { DrawJustified(g, "Tel: " + empresa.TelefonePrincipal, fontRegular, Brushes.Black, leftMargin, y); y += 13; }
            if (!string.IsNullOrEmpty(empresa.NUIT))      { DrawJustified(g, "NUIT: " + empresa.NUIT, fontRegular, Brushes.Black, leftMargin, y); y += 13; }

            y += 5;
            g.DrawString(new string('-', 40), fontRegular, Brushes.Black, leftMargin, y); y += 12;

            // ─── DETALHES DA VENDA ────────────────────────────────────────
            DrawJustified(g, "RECIBO Nº " + _vendaParaImprimir.Id, fontHeader, Brushes.Black, leftMargin, y); y += 15;
            DrawJustified(g, "Data: " + _vendaParaImprimir.DataHora.ToString("dd/MM/yyyy HH:mm"), fontRegular, Brushes.Black, leftMargin, y); y += 15;
            g.DrawString(new string('-', 40), fontRegular, Brushes.Black, leftMargin, y); y += 12;

            DrawJustified(g, "PRODUTO          QTD   TOTAL", fontHeader, Brushes.Black, leftMargin, y); y += 12;
            g.DrawString(new string('-', 40), fontRegular, Brushes.Black, leftMargin, y); y += 12;

            if (_vendaParaImprimir.Itens != null)
            {
                foreach (var item in _vendaParaImprimir.Itens)
                {
                    string nome = item.ProdutoNome.Length > 15 ? item.ProdutoNome.Substring(0, 15) : item.ProdutoNome.PadRight(15);
                    string linha = string.Format("{0} {1} {2}",
                        nome,
                        item.Quantidade.ToString("0.0").PadLeft(5),
                        item.Subtotal.ToString("0.00").PadLeft(8));
                    DrawJustified(g, linha, fontRegular, Brushes.Black, leftMargin, y);
                    y += 12;
                }
            }

            y += 8;
            g.DrawString(new string('-', 40), fontRegular, Brushes.Black, leftMargin, y); y += 12;
            DrawJustified(g, "TOTAL:    " + _vendaParaImprimir.TotalLiquido.ToString("F2") + " MT", fontHeader, Brushes.Black, leftMargin, y); y += 15;
            DrawJustified(g, "Pagamento: " + _vendaParaImprimir.FormaPagamento, fontRegular, Brushes.Black, leftMargin, y); y += 12;
            DrawJustified(g, "Recebido:  " + _vendaParaImprimir.ValorRecebido.ToString("F2") + " MT", fontRegular, Brushes.Black, leftMargin, y); y += 12;
            DrawJustified(g, "Troco:     " + _vendaParaImprimir.Troco.ToString("F2") + " MT", fontRegular, Brushes.Black, leftMargin, y); y += 20;

            g.DrawString(new string('-', 40), fontRegular, Brushes.Black, leftMargin, y); y += 12;
            
            // Mensagens e Rodapé
            if (!string.IsNullOrEmpty(empresa.MensagemAgradecimento)) { DrawJustified(g, empresa.MensagemAgradecimento, fontRegular, Brushes.Black, leftMargin, y); y += 15; }
            if (empresa.MostrarPoliticaTroca && !string.IsNullOrEmpty(empresa.PoliticaTroca)) { DrawJustified(g, empresa.PoliticaTroca, fontRegular, Brushes.Black, leftMargin, y); y += 20; }
            
            if (empresa.MostrarDadosBancarios && !string.IsNullOrEmpty(empresa.BancoConta)) {
                DrawJustified(g, "Dados Bancários:", fontHeader, Brushes.Black, leftMargin, y); y += 12;
                DrawJustified(g, empresa.BancoNome + " | Conta: " + empresa.BancoConta, fontRegular, Brushes.Black, leftMargin, y); y += 12;
                if (!string.IsNullOrEmpty(empresa.BancoNIB)) { DrawJustified(g, "NIB/IBAN: " + empresa.BancoNIB, fontRegular, Brushes.Black, leftMargin, y); y += 12; }
                y += 5;
            }

            if (empresa.MostrarAssinaturaDigital) {
                string hash = Guid.NewGuid().ToString().Substring(0, 8).ToUpper() + "-" + _vendaParaImprimir.Id.ToString("0000");
                DrawJustified(g, "Assinatura: " + hash, fontRegular, Brushes.Black, leftMargin, y); y += 12;
            }

            if (!string.IsNullOrEmpty(empresa.Website)) {
                y += 5;
                DrawJustified(g, empresa.Website, fontRegular, Brushes.Black, leftMargin, y);
            }
        }

        private static void DrawJustified(Graphics g, string text, Font font, Brush brush, float x, float y)
        {
            if (string.IsNullOrEmpty(text)) return;
            g.DrawString(text, font, brush, x, y);
        }
    }
}
