using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class Program {
    static void Main() {
        FixFile(@"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormPDV.cs", new Dictionary<int, string> {
            { 213, "            var btnFinalizar = CriarBotaoAcao(\"FINALIZAR VENDA (F2) \u2705\", Color.FromArgb(22, 163, 74), 350);" },
            { 215, "            var btnCancelar = CriarBotaoAcao(\"CANCELAR \u274C\", Color.FromArgb(220, 38, 38), 200);" },
            { 217, "            var btnSuspender = CriarBotaoAcao(\"SUSPENDER \u23F8\uFE0F\", Color.FromArgb(71, 85, 105), 200);" },
            { 330, "            btn.Click += (s, e) => { _metodoPagamento = metodo; lblTitlePay.Text = \"\uD83D\uDCB3 PAGAMENTO (\" + metodo + \")\"; };" },
            { 462, "                MessageBox.Show(result.Mensagem + \"\\n\u2714\uFE0F TROCO: \" + Math.Max(0, recebido - totalLiquido).ToString(\"F2\") + \" MT\");" }
        });

        FixFile(@"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\FormPrincipal.cs", new Dictionary<int, string> {
            { 135, "            var btnDash = CriarBotaoMenu(\"\uD83C\uDFE0 DASHBOARD\", 10, \"btnDashboard\");" },
            { 138, "            var btnPDV = CriarBotaoMenu(\"\uD83D\uDED2 PONTO DE VENDA\", 65, \"btnPDV\");" },
            { 142, "            var btnVendas = CriarBotaoMenu(\"\uD83D\uDCC8 VENDAS\", 120, \"btnVendas\");" },
            { 145, "            var btnProdutos = CriarBotaoMenu(\"\uD83D\uDCE6 PRODUTOS\", 175, \"btnProdutos\");" },
            { 148, "            var btnStock = CriarBotaoMenu(\"\uD83D\uDCC9 STOCK\", 230, \"btnStock\");" },
            { 151, "            var btnClientes = CriarBotaoMenu(\"\uD83D\uDC65 CLIENTES\", 285, \"btnClientes\");" },
            { 153, "            var btnEquipa = CriarBotaoMenu(\"\uD83E\uDDD1\u200D\uD83D\uDCBC FUNCION\u00C1RIOS\", 340, \"btnEquipa\");" },
            { 156, "            var btnRelat = CriarBotaoMenu(\"\uD83D\uDCCA RELAT\u00D3RIOS\", 395, \"btnRelatorios\");" },
            { 158, "            var btnCaixa = CriarBotaoMenu(\"\uD83D\uDCB0 CAIXA\", 450, \"btnFecharCaixa\");" },
            { 161, "            var btnForn = CriarBotaoMenu(\"\uD83D\uDE9A FORNECEDORES\", 505, \"btnForn\");" },
            { 162, "            var btnConfig = CriarBotaoMenu(\"\u2699\uFE0F CONFIGURA\u00C7\u00D5ES\", 560, \"btnConfig\");" },
            { 165, "            var btnSair = CriarBotaoMenu(\"\uD83D\uDEAA SAIR\", 630, \"btnSair\");" },
            { 171, "            // \u00C1rea de Conte\u00FAdo" }
        });

        FixFile(@"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormDashboard.cs", new Dictionary<int, string> {
            { 50, "            var pnlSalesTrend = CriarPainelContainer(\"\uD83D\uDCCA TEND\u00CANCIA DE VENDAS (7 DIAS)\");" },
            { 54, "            var pnlTopProd = CriarPainelContainer(\"\uD83C\uDFC6 PRODUTOS MAIS VENDIDOS\");" },
            { 60, "            var pnlRecentSales = CriarPainelContainer(\"\uD83D\uDCC4 \u00DALTIMAS TRANSA\u00C7\u00D5ES\");" },
            { 84, "            pnlCards.Controls.Add(CriarKPICard(\"Total M\u00EAs\", _dados.VendasMes.ToString(\"N2\") + \" MT\", Color.FromArgb(59, 130, 246)));" },
            { 89, "            var pnlTopContent = (Panel)this.Controls.Find(\"pnlContainer_\uD83C\uDFC6 PRODUTOS MAIS VENDIDOS\", true)[0];" },
            { 93, "                var lbl = new Label { Text = \"\u2022 \" + item.Nome + \" (\" + item.Qtde + \" un)\", Location = new Point(20, y), AutoSize = true, Font = new Font(\"Segoe UI\", 11) };" }
        });

        FixFile(@"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormStock.cs", new Dictionary<int, string> {
            { 28, "            this.Text = \"SGV - Gest\u00E3o de Stock e Invent\u00E1rio\";" },
            { 42, "            var btnAddStock = new Button { Text = \"\u2795 ADICIONAR STOCK\", Location = new Point(430, 8), Width = 150, Height = 35, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font(\"Segoe UI\", 9, FontStyle.Bold) };" },
            { 45, "            var btnRemStock = new Button { Text = \"\u2796 SA\u00CDDA / QUEBRA\", Location = new Point(590, 8), Width = 150, Height = 35, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font(\"Segoe UI\", 9, FontStyle.Bold) };" },
            { 74, "                C\u00F3d = p.CodigoInterno," },
            { 76, "                Stock = p.QuantidadeEstoque," },
            { 77, "                M\u00EDnimo = p.EstoqueMinimo," },
            { 109, "                    if (novaQtd < 0 && !adicionar) { MessageBox.Show(\"Stock insuficiente para esta sa\u00EDda!\"); return; }" }
        });
    }

    static void FixFile(string path, Dictionary<int, string> lineFixes) {
        if (!File.Exists(path)) return;
        string[] lines = File.ReadAllLines(path, Encoding.UTF8);
        foreach (var fix in lineFixes) {
            int lineIdx = fix.Key - 1;
            if (lineIdx >= 0 && lineIdx < lines.Length) {
                lines[lineIdx] = fix.Value;
            }
        }
        File.WriteAllLines(path, lines, new UTF8Encoding(false));
    }
}
