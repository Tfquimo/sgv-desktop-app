using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using SuperMarketManager.Domain.Interfaces;
using SuperMarketManager.Domain.Entities;

namespace SuperMarketManager.UI.Forms
{
    public class FormStock : Form
    {
        private readonly IProdutoRepository _produtoRepository;
        private DataGridView gridStock;
        private TextBox txtBusca;

        public FormStock(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
            InitializeComp();
            CarregarDados("");
        }

        private void InitializeComp()
        {
            this.Text = "SGV - Stock";
            this.Size = new Size(1000, 600);
            this.BackColor = Color.FromArgb(240, 238, 238); // Light theme

            TableLayoutPanel main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(20) };
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 60f));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel pnlT = new Panel { Dock = DockStyle.Fill };
            Label lbl = new Label { Text = "Filtrar:", Location = new Point(0, 15), AutoSize = true, ForeColor = Color.Black, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtBusca = new TextBox { Location = new Point(60, 12), Width = 300 };
            txtBusca.TextChanged += new EventHandler(delegate(object s, EventArgs ev) { CarregarDados(txtBusca.Text); });

            Button btnAdd = new Button { Text = "+ STOCK", Location = new Point(380, 10), Width = 120, Height = 35, BackColor = Color.FromArgb(104, 193, 138), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAdd.Click += new EventHandler(delegate(object s, EventArgs ev) { AjustarStock(true); });
            Button btnRem = new Button { Text = "- STOCK", Location = new Point(510, 10), Width = 120, Height = 35, BackColor = Color.FromArgb(239, 68, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnRem.Click += new EventHandler(delegate(object s, EventArgs ev) { AjustarStock(false); });

            pnlT.Controls.Add(lbl); pnlT.Controls.Add(txtBusca); pnlT.Controls.Add(btnAdd); pnlT.Controls.Add(btnRem);
            main.Controls.Add(pnlT, 0, 0);

            gridStock = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BorderStyle = BorderStyle.None, EnableHeadersVisualStyles = false };
            gridStock.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
            gridStock.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            gridStock.DefaultCellStyle.BackColor = Color.White;
            gridStock.DefaultCellStyle.ForeColor = Color.Black;
            gridStock.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 240, 240);
            gridStock.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridStock.RowTemplate.Height = 40;
            gridStock.CellFormatting += new DataGridViewCellFormattingEventHandler(GridStock_CellFormatting);
            main.Controls.Add(gridStock, 0, 1);

            this.Controls.Add(main);
        }

        private void CarregarDados(string f)
        {
            IEnumerable<Produto> ps = string.IsNullOrEmpty(f) ? _produtoRepository.ObterTodosAtivos() : _produtoRepository.BuscarPorNome(f);
            gridStock.DataSource = ps.Select(p => new { p.Id, p.CodigoInterno, p.Nome, Stock = p.QuantidadeEstoque, Min = p.EstoqueMinimo }).ToList();
        }

        private void GridStock_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (gridStock.Columns[e.ColumnIndex].Name == "Stock") {
                decimal val = Convert.ToDecimal(e.Value ?? 0m);
                decimal min = Convert.ToDecimal(gridStock.Rows[e.RowIndex].Cells["Min"].Value ?? 0m);
                if (val <= min) e.CellStyle.ForeColor = Color.Red;
            }
        }

        private void AjustarStock(bool add)
        {
            if (gridStock.CurrentRow == null) return;
            int id = (int)gridStock.CurrentRow.Cells["Id"].Value;
            string input = Microsoft.VisualBasic.Interaction.InputBox("Quantidade:", "Ajuste", "0");
            decimal q;
            if (decimal.TryParse(input, out q) && q > 0) {
                Produto p = _produtoRepository.ObterPorId(id);
                if (p != null) {
                    decimal n = add ? p.QuantidadeEstoque + q : p.QuantidadeEstoque - q;
                    _produtoRepository.AtualizarEstoque(id, n);
                    CarregarDados(txtBusca.Text);
                }
            }
        }
    }
}
