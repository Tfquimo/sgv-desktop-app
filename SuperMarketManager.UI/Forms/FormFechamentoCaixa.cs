using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using SuperMarketManager.Application.Services;

namespace SuperMarketManager.UI.Forms
{
    public class FormFechamentoCaixa : Form
    {
        private readonly CaixaService _caixaService;
        private readonly int _caixaId;
        private TextBox txtValorFinalInformado;
        private Label lblResumoTalao;

        public FormFechamentoCaixa(CaixaService caixaService, int caixaId)
        {
            _caixaService = caixaService;
            _caixaId = caixaId;
            InitializeComp();
            CarregarResumo();
        }

        private void InitializeComp()
        {
            this.Text = "SGV - Fecho de Caixa";
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 238, 238); // Light theme

            Label lblT = new Label { Text = "RESUMO DO TURNO", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.Black, Location = new Point(25, 20), AutoSize = true };
            lblResumoTalao = new Label { Location = new Point(25, 60), Width = 440, Height = 340, BackColor = Color.White, ForeColor = Color.Black, Font = new Font("Consolas", 10), Padding = new Padding(10), BorderStyle = BorderStyle.FixedSingle };
            
            Label lblV = new Label { Text = "VALOR NA GAVETA (MT):", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.Black, Location = new Point(25, 415), AutoSize = true };
            txtValorFinalInformado = new TextBox { Location = new Point(25, 440), Width = 440, Font = new Font("Segoe UI", 18, FontStyle.Bold), Text = "0,00", BackColor = Color.White, ForeColor = Color.Black, BorderStyle = BorderStyle.FixedSingle };

            Button btn = new Button { Text = "🏁 ENCERRAR TURNO AGORA", Location = new Point(25, 500), Width = 440, Height = 50, BackColor = Color.FromArgb(239, 68, 68), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 12), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += new EventHandler(BtnFechar_Click);

            this.Controls.Add(lblT); this.Controls.Add(lblResumoTalao); this.Controls.Add(lblV); this.Controls.Add(txtValorFinalInformado); this.Controls.Add(btn);
        }

        private void CarregarResumo()
        {
            try {
                var resumo = _caixaService.ObterResumoFechamento(_caixaId);
                string text = "------------------------------\n" +
                              "    SGV - FECHO DE CAIXA    \n" +
                              "    TURNO ID: " + _caixaId + "\n" +
                              "------------------------------\n\n";

                foreach (var item in resumo.Resumo) {
                    text += item.FormaPagamento.PadRight(15) + ": " + item.Total.ToString("F2") + " MT\n";
                }

                text += "\n------------------------------\n" +
                        "TOTAL LIQUIDO : " + resumo.TotalVendas.ToString("F2") + " MT\n" +
                        "------------------------------";
                lblResumoTalao.Text = text;
            } catch { }
        }

        private void BtnFechar_Click(object sender, EventArgs e)
        {
            double val;
            if (double.TryParse(txtValorFinalInformado.Text.Replace(".", ","), out val)) {
                if (MessageBox.Show("Deseja Encerrar?", "SGV", MessageBoxButtons.YesNo) == DialogResult.Yes) {
                    _caixaService.FecharTurno(_caixaId, val);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
    }
}
