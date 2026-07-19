using System;
using System.Drawing;
using System.Windows.Forms;
using SuperMarketManager.Application.Services;

namespace SuperMarketManager.UI.Forms
{
    public class FormAbrirCaixa : Form
    {
        private readonly CaixaService _caixaService;
        private readonly int _usuarioId;
        private TextBox txtValorInicial;
        public int CaixaId { get; private set; }

        public FormAbrirCaixa(CaixaService caixaService, int usuarioId)
        {
            _caixaService = caixaService;
            _usuarioId = usuarioId;
            InitializeComp();
        }

        private void InitializeComp()
        {
            this.Text = "SGV - Abertura de Caixa";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = Color.FromArgb(240, 238, 238); // Light theme

            Label lbl = new Label { Text = "VALOR INICIAL (MT):", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.Black, Location = new Point(20, 50), AutoSize = true };
            txtValorInicial = new TextBox { Location = new Point(20, 80), Width = 340, Font = new Font("Segoe UI", 20, FontStyle.Bold), Text = "0,00", BackColor = Color.White, ForeColor = Color.Black, BorderStyle = BorderStyle.FixedSingle };
            
            Button btn = new Button { Text = "🚀 ABRIR CAIXA", Location = new Point(20, 160), Width = 340, Height = 50, BackColor = Color.FromArgb(104, 193, 138), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 12), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += new EventHandler(BtnAbrir_Click);

            this.Controls.Add(lbl); this.Controls.Add(txtValorInicial); this.Controls.Add(btn);
            this.AcceptButton = btn;
        }

        private void BtnAbrir_Click(object sender, EventArgs e)
        {
            double valor;
            if (double.TryParse(txtValorInicial.Text.Replace(".", ","), out valor))
            {
                CaixaId = _caixaService.AbrirTurno(_usuarioId, valor);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Valor invalido!");
            }
        }
    }
}
