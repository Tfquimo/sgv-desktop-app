using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using Dapper;
using SuperMarketManager.Domain.Interfaces;
using SuperMarketManager.Domain.Entities;

namespace SuperMarketManager.UI.Forms
{
    public class FormRelatorios : Form
    {
        private readonly IVendaRepository _vendaRepository;
        private DateTimePicker dtStart, dtEnd;
        private Label lblTotalVendas, lblTransacoes;
        private DataGridView gridRelatorio;

        public FormRelatorios(IVendaRepository vendaRepository)
        {
            _vendaRepository = vendaRepository;
            InitializeComp();
            CarregarRelatorio();
        }

        private void InitializeComp()
        {
            this.Text = "SGV - Relatorios";
            this.Size = new Size(1100, 700);
            this.BackColor = Color.FromArgb(240, 238, 238); // Light theme

            TableLayoutPanel main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(20) };
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 80f));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 100f));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel pnlF = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(15) };
            Label lblStart = new Label { Text = "DATA INICIO:", ForeColor = Color.Black, Font = new Font("Segoe UI Semibold", 9), Location = new Point(50, 5), AutoSize = true };
            dtStart = new DateTimePicker { Location = new Point(50, 25), Width = 150, Value = DateTime.Today.AddDays(-7) };
            Label lblEnd = new Label { Text = "DATA FIM:", ForeColor = Color.Black, Font = new Font("Segoe UI Semibold", 9), Location = new Point(250, 5), AutoSize = true };
            dtEnd = new DateTimePicker { Location = new Point(250, 25), Width = 150, Value = DateTime.Today };
            Button btn = new Button { Text = "🔍 FILTRAR", Location = new Point(450, 20), Width = 120, Height = 35, BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 10), Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += new EventHandler(delegate(object s, EventArgs ev) { CarregarRelatorio(); });
            
            Button btnExport = new Button { Text = "📄 EXPORTAR CSV", Location = new Point(580, 20), Width = 140, Height = 35, BackColor = Color.FromArgb(59, 130, 246), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 10), Cursor = Cursors.Hand };
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Click += new EventHandler(delegate(object s, EventArgs ev) { ExportarCSV(); });

            pnlF.Controls.Add(lblStart); pnlF.Controls.Add(dtStart); 
            pnlF.Controls.Add(lblEnd); pnlF.Controls.Add(dtEnd); 
            pnlF.Controls.Add(btn);
            pnlF.Controls.Add(btnExport);
            main.Controls.Add(pnlF, 0, 0);

            FlowLayoutPanel pnlS = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 10, 0, 0) };
            pnlS.Controls.Add(CriarCard("TOTAL FATURADO", out lblTotalVendas, Color.FromArgb(16, 185, 129)));
            pnlS.Controls.Add(CriarCard("TRANSACOES", out lblTransacoes, Color.FromArgb(148, 163, 184)));
            main.Controls.Add(pnlS, 0, 1);

            gridRelatorio = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White, ForeColor = Color.Black, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BorderStyle = BorderStyle.None };
            gridRelatorio.RowTemplate.Height = 40;
            gridRelatorio.EnableHeadersVisualStyles = false;
            gridRelatorio.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
            gridRelatorio.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            gridRelatorio.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10);
            gridRelatorio.DefaultCellStyle.BackColor = Color.White;
            gridRelatorio.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 240, 240);
            gridRelatorio.DefaultCellStyle.SelectionForeColor = Color.Black;
            main.Controls.Add(gridRelatorio, 0, 2);

            this.Controls.Add(main);
        }

        private Panel CriarCard(string t, out Label lbl, Color c)
        {
            Panel p = new Panel { Width = 300, Height = 80, BackColor = Color.White, Margin = new Padding(0, 0, 20, 0) };
            Label l1 = new Label { Text = t, Font = new Font("Segoe UI Semibold", 9), ForeColor = Color.DimGray, Location = new Point(15, 10), AutoSize = true };
            lbl = new Label { Text = "...", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.Black, Location = new Point(15, 35), AutoSize = true };
            Panel indicator = new Panel { Dock = DockStyle.Left, Width = 4, BackColor = c };
            p.Controls.Add(indicator); p.Controls.Add(l1); p.Controls.Add(lbl);
            return p;
        }

        private void CarregarRelatorio()
        {
            DateTime i = dtStart.Value.Date;
            DateTime f = dtEnd.Value.Date.AddDays(1).AddSeconds(-1);

            IEnumerable<Venda> vs = _vendaRepository.ObterVendasPeriodo(i, f).ToList();
            double total = _vendaRepository.ObterTotalVendasPeriodo(i, f);

            lblTotalVendas.Text = total.ToString("N2") + " MT";
            lblTransacoes.Text = vs.Count() + " transacoes";

            // Busca o nome dos operadores via JOIN no banco
            using var conn = new System.Data.SQLite.SQLiteConnection(ObterConnectionString());
            conn.Open();
            var rows = conn.Query<dynamic>(@"
                SELECT v.Id, 
                       strftime('%d/%m/%Y %H:%M', v.DataHora) AS Data,
                       v.FormaPagamento AS Pagamento,
                       v.TotalLiquido AS Valor,
                       COALESCE(u.NomeCompleto, 'Desconhecido') AS Operador
                FROM Vendas v
                LEFT JOIN Usuarios u ON u.Id = v.UsuarioId
                WHERE v.DataHora BETWEEN @Inicio AND @Fim
                ORDER BY v.DataHora DESC",
                new { Inicio = i, Fim = f });

            gridRelatorio.DataSource = rows.ToList();
        }

        private static string ObterConnectionString()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string dbPath = System.IO.Path.Combine(appDataPath, "ECVendas", "ecv.db");
            return $"Data Source={dbPath};Version=3;";
        }

        private void ExportarCSV()
        {
            if (gridRelatorio.Rows.Count == 0) return;
            try {
                SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV File|*.csv", FileName = "RelatorioVendas_" + DateTime.Now.ToString("yyyyMMdd") };
                if (sfd.ShowDialog() == DialogResult.OK) {
                    List<string> lines = new List<string>();
                    string header = "";
                    foreach (DataGridViewColumn col in gridRelatorio.Columns) header += col.HeaderText + ";";
                    lines.Add(header);
                    foreach (DataGridViewRow row in gridRelatorio.Rows) {
                        string line = "";
                        foreach (DataGridViewCell cell in row.Cells) line += cell.Value?.ToString() + ";";
                        lines.Add(line);
                    }
                    System.IO.File.WriteAllLines(sfd.FileName, lines, System.Text.Encoding.UTF8);
                    MessageBox.Show("Exportado com sucesso!");
                }
            } catch (Exception ex) {
                MessageBox.Show("Erro ao exportar: " + ex.Message);
            }
        }
    }
}
