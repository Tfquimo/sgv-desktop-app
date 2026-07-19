using System;
using System.Drawing;
using System.Windows.Forms;

namespace SuperMarketManager.UI.Forms
{
    public class FormPagamento : Form
    {
        private readonly double _totalVenda;
        private TextBox txtValorPago;
        private Label lblTroco;
        private Label lblMetodoInfo;
        
        public string MetodoSelecionado { get; private set; }
        public double ValorPago { get; private set; }
        public double Troco { get; private set; }

        public FormPagamento(double totalVenda)
        {
            _totalVenda = totalVenda;
            MetodoSelecionado = "DINHEIRO";
            InitializeComp();
        }

        private void InitializeComp()
        {
            this.Text = "SGV - Pagamento";
            this.Size = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 238, 238); // Light theme

            Label lblT = new Label { Text = "TOTAL A PAGAR:", Font = new Font("Segoe UI", 12), ForeColor = Color.DimGray, Location = new Point(20, 20), AutoSize = true };
            Label lblV = new Label { Text = _totalVenda.ToString("F2") + " MT", Font = new Font("Segoe UI", 28, FontStyle.Bold), ForeColor = Color.Black, Location = new Point(20, 50), AutoSize = true };
            
            Panel pnlM = new Panel { Location = new Point(20, 120), Width = 440, Height = 80 };
            pnlM.Controls.Add(CriarBtnMetodo("DINHEIRO", 0, Color.Green, "DINHEIRO", "dinheiro.png"));
            pnlM.Controls.Add(CriarBtnMetodo("M-PESA", 110, Color.Red, "M-PESA", "mpesa_icon.png"));
            pnlM.Controls.Add(CriarBtnMetodo("E-MOLA", 220, Color.Orange, "E-MOLA", "emola_icon.png"));
            pnlM.Controls.Add(CriarBtnMetodo("CARTAO", 330, Color.Blue, "CARTAO", "cartao_icon.png"));
            
            lblMetodoInfo = new Label { Text = "METODO: DINHEIRO", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.Black, Location = new Point(20, 210), AutoSize = true };

            Panel pnlI = new Panel { Location = new Point(20, 250), Width = 440, Height = 100, BackColor = Color.White };
            Label lblIn = new Label { Text = "VALOR RECEBIDO:", ForeColor = Color.DimGray, Location = new Point(10, 10), AutoSize = true };
            txtValorPago = new TextBox { Location = new Point(10, 35), Width = 180, Font = new Font("Segoe UI", 20, FontStyle.Bold), BackColor = Color.White, ForeColor = Color.Black };
            txtValorPago.TextChanged += new EventHandler(delegate(object s, EventArgs ev) {
                double v;
                if (double.TryParse(txtValorPago.Text.Replace(".", ","), out v)) {
                    ValorPago = v;
                    Troco = Math.Max(0, ValorPago - _totalVenda);
                    lblTroco.Text = "Troco: " + Troco.ToString("F2") + " MT";
                }
            });

            lblTroco = new Label { Text = "Troco: 0,00 MT", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(104, 193, 138), Location = new Point(210, 40), AutoSize = true };
            pnlI.Controls.Add(lblIn); pnlI.Controls.Add(txtValorPago); pnlI.Controls.Add(lblTroco);

            Button btnFin = new Button { Text = "CONFIRMAR (ENTER)", Location = new Point(20, 370), Width = 440, Height = 60, BackColor = Color.FromArgb(104, 193, 138), ForeColor = Color.White, Font = new Font("Segoe UI", 14, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
            btnFin.Click += new EventHandler(BtnConfirmar_Click);
            this.AcceptButton = btnFin;

            this.Controls.Add(lblT); this.Controls.Add(lblV); this.Controls.Add(pnlM); this.Controls.Add(lblMetodoInfo); this.Controls.Add(pnlI); this.Controls.Add(btnFin);
        }

        private Button CriarBtnMetodo(string t, int x, Color c, string m, string? imageName = null)
        {
            Image? icone = null;
            if (!string.IsNullOrWhiteSpace(imageName))
            {
                string imagePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", imageName);
                if (System.IO.File.Exists(imagePath))
                {
                    var original = Image.FromFile(imagePath);
                    var resized = new Bitmap(28, 28);
                    using (var g = Graphics.FromImage(resized))
                    {
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        g.DrawImage(original, 0, 0, 28, 28);
                    }
                    icone = resized;
                }
            }

            Button b = new Button { Text = t, Location = new Point(x, 0), Width = 110, Height = 60, BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Image = icone, TextImageRelation = TextImageRelation.ImageBeforeText, ImageAlign = ContentAlignment.MiddleLeft, Padding = new Padding(5), TextAlign = ContentAlignment.MiddleCenter };
            b.Click += new EventHandler(delegate(object s, EventArgs ev) {
                MetodoSelecionado = m;
                lblMetodoInfo.Text = "METODO: " + m;
                if (m != "DINHEIRO") { txtValorPago.Text = _totalVenda.ToString("F2"); txtValorPago.Enabled = false; }
                else { txtValorPago.Enabled = true; txtValorPago.Clear(); txtValorPago.Focus(); }
            });
            return b;
        }

        private void BtnConfirmar_Click(object sender, EventArgs e)
        {
            if (MetodoSelecionado == "DINHEIRO" && ValorPago < _totalVenda - 0.01) { MessageBox.Show("Valor insuficiente!"); return; }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
