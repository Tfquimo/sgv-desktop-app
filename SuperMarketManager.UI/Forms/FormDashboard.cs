using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using SuperMarketManager.Application.Services;
using SuperMarketManager.Domain.Entities;

namespace SuperMarketManager.UI.Forms
{
    public class FormDashboard : Form
    {
        private readonly DashboardService _dashboardService;
        private DashboardDTO _dados;
        private FlowLayoutPanel pnlCards;
        private DataGridView gridVendas;

        public FormDashboard(DashboardService dashboardService)
        {
            _dashboardService = dashboardService;
            InitializeDash();
            CarregarDados();
        }

        private void InitializeDash()
        {
            this.Text = "SGV - Dashboard";
            this.BackColor = Color.FromArgb(240, 238, 238); // Light theme
            this.AutoScroll = true;

            TableLayoutPanel mainContainer = new TableLayoutPanel();
            mainContainer.Dock = DockStyle.Fill;
            mainContainer.ColumnCount = 1;
            mainContainer.RowCount = 3;
            mainContainer.Padding = new Padding(20);
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 140f));
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            pnlCards = new FlowLayoutPanel();
            pnlCards.Dock = DockStyle.Fill;
            pnlCards.WrapContents = false;
            mainContainer.Controls.Add(pnlCards, 0, 0);

            TableLayoutPanel pnlCharts = new TableLayoutPanel();
            pnlCharts.Dock = DockStyle.Fill;
            pnlCharts.ColumnCount = 2;
            pnlCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));
            pnlCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));

            Panel pnlTrend = CriarPainelContainer("Vendas (7 Dias)");
            pnlTrend.Paint += new PaintEventHandler(PnlSalesTrend_Paint);
            pnlCharts.Controls.Add(pnlTrend, 0, 0);

            Panel pnlTopProd = CriarPainelContainer("Produtos Mais Vendidos");
            pnlCharts.Controls.Add(pnlTopProd, 1, 0);
            mainContainer.Controls.Add(pnlCharts, 0, 1);

            Panel pnlGrid = CriarPainelContainer("Ultimas Transacoes");
            gridVendas = new DataGridView();
            gridVendas.Dock = DockStyle.Fill;
            gridVendas.BackgroundColor = Color.White;
            gridVendas.ForeColor = Color.Black;
            gridVendas.BorderStyle = BorderStyle.None;
            gridVendas.ReadOnly = true;
            gridVendas.AllowUserToAddRows = false;
            gridVendas.RowHeadersVisible = false;
            gridVendas.EnableHeadersVisualStyles = false;
            gridVendas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
            gridVendas.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            gridVendas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10);
            gridVendas.DefaultCellStyle.BackColor = Color.White;
            gridVendas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 240, 240);
            gridVendas.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridVendas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridVendas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridVendas.RowTemplate.Height = 35;
            pnlGrid.Controls.Add(gridVendas);
            mainContainer.Controls.Add(pnlGrid, 0, 2);

            this.Controls.Add(mainContainer);
        }

        private void CarregarDados()
        {
            _dados = _dashboardService.ObterDadosDashboard();
            pnlCards.Controls.Clear();
            pnlCards.Controls.Add(CriarKPICard("Vendas Hoje", _dados.VendasHoje.ToString("N2") + " MT", Color.FromArgb(16, 185, 129)));
            pnlCards.Controls.Add(CriarKPICard("Lucro Hoje", _dados.LucroHoje.ToString("N2") + " MT", Color.FromArgb(249, 115, 22))); // Orange 500
            pnlCards.Controls.Add(CriarKPICard("Vendas Mes", _dados.VendasMes.ToString("N2") + " MT", Color.FromArgb(59, 130, 246)));
            pnlCards.Controls.Add(CriarKPICard("Lucro Mes", _dados.LucroMes.ToString("N2") + " MT", Color.FromArgb(139, 92, 246))); // Violet 500
            pnlCards.Controls.Add(CriarKPICard("Stock Baixo", _dados.ProdutosStockBaixo.ToString(), Color.FromArgb(239, 68, 68), _dados.ProdutosStockBaixo > 0));

            // Top Products Search
            Control[] results = this.Controls.Find("pnlCont_Produtos Mais Vendidos", true);
            if (results.Length > 0) {
                Panel p = (Panel)results[0];
                p.Controls.Clear();
                int y = 50;
                foreach (var item in _dados.TopProdutos) {
                    Label l = new Label { Text = "• " + item.Nome + " (" + item.Qtde + ")", Location = new Point(20, y), AutoSize = true, ForeColor = Color.Black, Font = new Font("Segoe UI", 10) };
                    p.Controls.Add(l); y += 30;
                }
            }

            gridVendas.DataSource = _dados.UltimasVendas.Select(v => new { v.Id, v.TotalLiquido, v.FormaPagamento, Data = v.DataHora.ToString("dd/MM HH:mm") }).ToList();
        }

        private Panel CriarKPICard(string t, string v, Color c, bool a = false)
        {
            Panel p = new Panel { Width = 235, Height = 110, BackColor = Color.White, Margin = new Padding(0, 0, 15, 0) };
            p.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, p.Width, p.Height, 15, 15));
            
            Label l1 = new Label { Text = t.ToUpper(), Font = new Font("Segoe UI Semibold", 8), ForeColor = Color.DimGray, Location = new Point(15, 15), AutoSize = true };
            Label l2 = new Label { Text = v, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = a ? Color.FromArgb(239, 68, 68) : Color.Black, Location = new Point(15, 45), AutoSize = true };
            
            Panel indicator = new Panel { Dock = DockStyle.Bottom, Height = 4, BackColor = c };
            p.Controls.Add(l1); p.Controls.Add(l2); p.Controls.Add(indicator);
            return p;
        }

        [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        private Panel CriarPainelContainer(string t)
        {
            Panel p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(10), Name = "pnlCont_" + t };
            p.Padding = new Padding(15, 45, 15, 15);
            p.Paint += new PaintEventHandler(delegate(object s, PaintEventArgs ev) {
                ev.Graphics.DrawString(t.ToUpper(), new Font("Segoe UI", 10, FontStyle.Bold), Brushes.Black, 15, 15);
            });
            return p;
        }

        private void PnlSalesTrend_Paint(object sender, PaintEventArgs e)
        {
            if (_dados == null || _dados.VendasSemanais.Count == 0) return;
            Graphics g = e.Graphics;
            int h = ((Panel)sender).Height - 80;
            int w = ((Panel)sender).Width - 60;
            double max = 1;
            foreach (var v in _dados.VendasSemanais) { if ((double)v.Total > max) max = (double)v.Total; }
            
            int bW = (w / 7) - 10; int x = 40;
            foreach (var it in _dados.VendasSemanais) {
                int bH = (int)(( (double)it.Total / max) * h);
                g.FillRectangle(new SolidBrush(Color.FromArgb(104, 193, 138)), new Rectangle(x, h + 45 - bH, bW, bH));
                g.DrawString(DateTime.Parse(it.Data).ToString("dd/MM"), new Font("Segoe UI", 8), Brushes.DimGray, x, h + 50);
                x += bW + 10;
            }
        }
    }
}
