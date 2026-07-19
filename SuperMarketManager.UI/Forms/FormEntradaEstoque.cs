using System;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;
using SuperMarketManager.Application.Services;

namespace SuperMarketManager.UI.Forms
{
    public class FormEntradaEstoque : Form
    {
        private readonly EstoqueService _estoqueService;
        private readonly IProdutoRepository _produtoRepository;
        private readonly Usuario _usuarioLogado;
        
        private ComboBox cbProdutos;
        private TextBox txtQuantidade;
        private TextBox txtCusto;
        private DataGridView gridItens;
        private Label lblTotal;
        private List<ItemCompra> _itensEntrada = new List<ItemCompra>();
        private decimal _totalEntrada = 0m;

        public FormEntradaEstoque(EstoqueService estoqueService, IProdutoRepository produtoRepository, Usuario usuario)
        {
            _estoqueService = estoqueService;
            _produtoRepository = produtoRepository;
            _usuarioLogado = usuario;
            InitializeComponent();
            CarregarProdutos();
        }

        private void InitializeComponent()
        {
            this.Text = "Registrar Entrada de Mercadoria";
            this.Size = new Size(800, 600);
            this.BackColor = Color.FromArgb(240, 238, 238); // Light theme
            this.ForeColor = Color.Black;
            this.StartPosition = FormStartPosition.CenterParent;

            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.White };
            
            Label lblP = new Label { Text = "Produto:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            cbProdutos = new ComboBox { Location = new Point(20, 45), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            
            Label lblQ = new Label { Text = "Qtd:", Location = new Point(340, 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtQuantidade = new TextBox { Location = new Point(340, 45), Width = 80, Font = new Font("Segoe UI", 10) };
            
            Label lblC = new Label { Text = "Custo Unit (MT):", Location = new Point(440, 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtCusto = new TextBox { Location = new Point(440, 45), Width = 120, Font = new Font("Segoe UI", 10) };
            
            Button btnAdd = new Button { 
                Text = "ADICIONAR", 
                Location = new Point(580, 40), 
                Width = 120, 
                Height = 35, 
                BackColor = Color.FromArgb(59, 130, 246), 
                ForeColor = Color.White, 
                FlatStyle = FlatStyle.Flat 
            };
            btnAdd.Click += BtnAdd_Click;

            pnlTop.Controls.Add(lblP); pnlTop.Controls.Add(cbProdutos);
            pnlTop.Controls.Add(lblQ); pnlTop.Controls.Add(txtQuantidade);
            pnlTop.Controls.Add(lblC); pnlTop.Controls.Add(txtCusto);
            pnlTop.Controls.Add(btnAdd);

            gridItens = new DataGridView { 
                Dock = DockStyle.Fill, 
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                ForeColor = Color.Black,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false
            };
            gridItens.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
            gridItens.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            gridItens.DefaultCellStyle.BackColor = Color.White;
            gridItens.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 240, 240);
            gridItens.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridItens.Columns.Add("Id", "Prod Id");
            gridItens.Columns.Add("Nome", "Produto");
            gridItens.Columns.Add("Qtd", "Qtd");
            gridItens.Columns.Add("Custo", "Custo Unit");
            gridItens.Columns.Add("Subtotal", "Subtotal");

            Panel pnlBottom = new Panel { Dock = DockStyle.Bottom, Height = 80, BackColor = Color.White };
            lblTotal = new Label { Text = "TOTAL: 0,00 MT", Location = new Point(20, 25), AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(16, 185, 129) };
            
            Button btnSalvar = new Button { 
                Text = "CONCLUIR ENTRADA", 
                Location = new Point(550, 20), 
                Width = 200, 
                Height = 40, 
                BackColor = Color.FromArgb(16, 185, 129), 
                ForeColor = Color.White, 
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnSalvar.Click += BtnSalvar_Click;

            pnlBottom.Controls.Add(lblTotal);
            pnlBottom.Controls.Add(btnSalvar);

            this.Controls.Add(gridItens);
            this.Controls.Add(pnlTop);
            this.Controls.Add(pnlBottom);
        }

        private void CarregarProdutos()
        {
            var prods = _produtoRepository.ObterTodosAtivos();
            cbProdutos.DataSource = new BindingSource(prods, null);
            cbProdutos.DisplayMember = "Nome";
            cbProdutos.ValueMember = "Id";
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (cbProdutos.SelectedItem == null) return;
            if (!decimal.TryParse(txtQuantidade.Text, out decimal q) || q <= 0) return;
            if (!decimal.TryParse(txtCusto.Text, out decimal c) || c < 0) return;

            Produto? p = cbProdutos.SelectedItem as Produto;
            if (p == null && int.TryParse(cbProdutos.SelectedValue?.ToString(), out int id))
                p = _produtoRepository.ObterPorId(id);
            
            if (p == null) return;
            decimal sub = q * c;
            
            _itensEntrada.Add(new ItemCompra {
                ProdutoId = p.Id,
                ProdutoNome = p.Nome,
                Quantidade = q,
                CustoUnitario = c,
                CustoTotal = sub
            });

            GridUpdate();
            txtQuantidade.Clear();
            txtCusto.Clear();
        }

        private void GridUpdate()
        {
            gridItens.Rows.Clear();
            _totalEntrada = 0;
            foreach (var item in _itensEntrada)
            {
                gridItens.Rows.Add(item.ProdutoId, item.ProdutoNome, item.Quantidade, item.CustoUnitario, item.CustoTotal);
                _totalEntrada += item.CustoTotal;
            }
            lblTotal.Text = "TOTAL: " + _totalEntrada.ToString("N2") + " MT";
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            if (_itensEntrada.Count == 0) return;

            try {
                Compra compra = new Compra {
                    UsuarioId = _usuarioLogado.Id,
                    DataHora = DateTime.Now,
                    TotalCompra = _totalEntrada,
                    Itens = _itensEntrada
                };
                
                _estoqueService.RegistrarEntrada(compra);
                MessageBox.Show("Entrada de mercadoria registrada com sucesso!");
                this.Close();
            } catch (Exception ex) {
                MessageBox.Show("Erro ao salvar entrada: " + ex.Message);
            }
        }
    }
}
