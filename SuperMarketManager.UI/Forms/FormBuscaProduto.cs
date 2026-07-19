using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using SuperMarketManager.Domain.Interfaces;
using SuperMarketManager.Domain.Entities;

namespace SuperMarketManager.UI.Forms
{
    public class FormBuscaProduto : Form
    {
        private readonly IProdutoRepository _produtoRepository;
        private TextBox txtBusca;
        private DataGridView gridResultados;
        public Produto ProdutoSelecionado { get; private set; }

        public FormBuscaProduto(IProdutoRepository produtoRepository, string termoInicial)
        {
            _produtoRepository = produtoRepository;
            InitializeComp();
            if (!string.IsNullOrEmpty(termoInicial)) {
                txtBusca.Text = termoInicial;
                Filtrar(termoInicial);
            }
        }

        private void InitializeComp()
        {
            this.Text = "SGV - Busca de Produto";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(240, 238, 238); // Light theme

            Label lbl = new Label { Text = "Filtrar por nome:", Location = new Point(20, 20), AutoSize = true, ForeColor = Color.Black };
            txtBusca = new TextBox { Location = new Point(20, 45), Width = 500, Font = new Font("Segoe UI", 12) };
            txtBusca.TextChanged += new EventHandler(delegate(object s, EventArgs ev) { Filtrar(txtBusca.Text); });

            gridResultados = new DataGridView { Location = new Point(20, 90), Width = 640, Height = 300, BackgroundColor = Color.White, ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BorderStyle = BorderStyle.None, EnableHeadersVisualStyles = false };
            gridResultados.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
            gridResultados.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            gridResultados.DefaultCellStyle.BackColor = Color.White;
            gridResultados.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 240, 240);
            gridResultados.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridResultados.RowTemplate.Height = 35;
            gridResultados.CellDoubleClick += new DataGridViewCellEventHandler(delegate(object s, DataGridViewCellEventArgs ev) { Selecionar(); });

            Button btn = new Button { Text = "CONFIRMAR", Location = new Point(20, 400), Width = 200, Height = 40, BackColor = Color.FromArgb(104, 193, 138), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btn.Click += new EventHandler(delegate(object s, EventArgs ev) { Selecionar(); });

            this.Controls.Add(lbl); this.Controls.Add(txtBusca); this.Controls.Add(gridResultados); this.Controls.Add(btn);
            CarregarTodos();
        }

        private void CarregarTodos()
        {
            IEnumerable<Produto> ps = _produtoRepository.ObterTodosAtivos();
            gridResultados.DataSource = ps.Select(p => new { p.Id, p.Nome, Preco = p.PrecoVenda, Stock = p.QuantidadeEstoque }).ToList();
        }

        private void Filtrar(string t)
        {
            IEnumerable<Produto> ps = string.IsNullOrEmpty(t) ? _produtoRepository.ObterTodosAtivos() : _produtoRepository.BuscarPorNome(t);
            gridResultados.DataSource = ps.Select(p => new { p.Id, p.Nome, Preco = p.PrecoVenda, Stock = p.QuantidadeEstoque }).ToList();
        }

        private void Selecionar()
        {
            if (gridResultados.CurrentRow == null) return;
            int id = (int)gridResultados.CurrentRow.Cells["Id"].Value;
            ProdutoSelecionado = _produtoRepository.ObterPorId(id);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
