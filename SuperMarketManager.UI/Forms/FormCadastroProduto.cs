using System;
using System.Drawing;
using System.Windows.Forms;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace SuperMarketManager.UI.Forms
{
    public class FormCadastroProduto : Form
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private int _editProdutoId = 0;
        
        private TextBox txtCodigoBarras;
        private TextBox txtCodigoInterno;
        private TextBox txtNome;
        private TextBox txtDescricao;
        private ComboBox cbCategoria;
        private ComboBox cbUnidadeMedida;
        private TextBox txtPrecoCompra;
        private TextBox txtPrecoVenda;
        private TextBox txtEstoqueAtual;
        private TextBox txtEstoqueMinimo;
        private CheckBox chkAtivo;
        private DataGridView gridProdutos;
        private Button btnSalvar;
        private Button btnNovo;
        private Button btnRemover;
        private PictureBox picProduto;
        private byte[]? _imagemBytes;

        public FormCadastroProduto(IProdutoRepository produtoRepository, ICategoriaRepository categoriaRepository)
        {
            _produtoRepository = produtoRepository;
            _categoriaRepository = categoriaRepository;
            InitializeSGV();
            CarregarCategorias();
            CarregarGrid();
        }

        private void CarregarCategorias()
        {
            try
            {
                var categorias = _categoriaRepository.ObterTodasAtivas().ToList();
                
                // Adicionar opção vazia no topo (Sem Categoria)
                var lista = new List<Categoria>();
                lista.Add(new Categoria { Id = 0, Nome = "-- Sem Categoria --" });
                lista.AddRange(categorias);
                
                cbCategoria.DataSource = lista;
                cbCategoria.DisplayMember = "Nome";
                cbCategoria.ValueMember = "Id";
                cbCategoria.SelectedIndex = 0; // Seleciona "Sem Categoria" por padrão
            }
            catch { }
        }

        private void InitializeSGV()
        {
            this.Text = "SGV - Gestao de Estoque";
            this.BackColor = Color.FromArgb(240, 238, 238); // Light Theme
            this.Size = new Size(1100, 800);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None; // Match modern look when hosted

            Panel pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 70;
            pnlTop.BackColor = Color.Transparent;

            Label lblIcon = new Label { Text = "📋", Font = new Font("Segoe UI", 24), ForeColor = Color.Black, Location = new Point(20, 15), AutoSize = true };

            Label lblTitulo = new Label();
            lblTitulo.Text = "CADASTRO DE PRODUTOS";
            lblTitulo.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitulo.ForeColor = Color.Black;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(85, 20);
            
            pnlTop.Controls.Add(lblIcon);
            pnlTop.Controls.Add(lblTitulo);
            
            Panel pnlForm = new Panel();
            pnlForm.BackColor = Color.White; // White card
            pnlForm.Location = new Point(25, 85);
            pnlForm.Width = 1030;
            pnlForm.Height = 240;
            pnlForm.Padding = new Padding(20);

            // Row 1
            CriarCampo(pnlForm, "Cod. Barras:", 20, 25, out txtCodigoBarras, 180);
            CriarCampo(pnlForm, "Cod. Interno:", 215, 25, out txtCodigoInterno, 130);
            CriarCampo(pnlForm, "Nome:", 360, 25, out txtNome, 430);
            
            // Row 2
            CriarCampo(pnlForm, "Descricao:", 20, 95, out txtDescricao, 325);
            
            Label lblCategoria = new Label();
            lblCategoria.Text = "Categoria";
            lblCategoria.Location = new Point(360, 95);
            lblCategoria.ForeColor = Color.Black;
            lblCategoria.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblCategoria.AutoSize = true;
            
            cbCategoria = new ComboBox();
            cbCategoria.Location = new Point(360, 115);
            cbCategoria.Width = 140;
            cbCategoria.BackColor = Color.White;
            cbCategoria.ForeColor = Color.Black;
            cbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategoria.Font = new Font("Segoe UI", 11);

            Label lblUnidade = new Label();
            lblUnidade.Text = "Un.";
            lblUnidade.Location = new Point(510, 95);
            lblUnidade.ForeColor = Color.FromArgb(148, 163, 184);
            lblUnidade.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblUnidade.AutoSize = true;
            
            cbUnidadeMedida = new ComboBox();
            cbUnidadeMedida.Location = new Point(510, 115);
            cbUnidadeMedida.Width = 90;
            cbUnidadeMedida.BackColor = Color.White;
            cbUnidadeMedida.ForeColor = Color.Black;
            cbUnidadeMedida.FlatStyle = FlatStyle.Flat;
            cbUnidadeMedida.Font = new Font("Segoe UI", 11);
            cbUnidadeMedida.DropDownStyle = ComboBoxStyle.DropDownList;
            cbUnidadeMedida.Items.AddRange(new string[] { "UN", "KG", "L", "CX" });
            cbUnidadeMedida.SelectedIndex = 0;
            
            pnlForm.Controls.Add(lblCategoria);
            pnlForm.Controls.Add(cbCategoria);
            pnlForm.Controls.Add(lblUnidade); 
            pnlForm.Controls.Add(cbUnidadeMedida);

            CriarCampo(pnlForm, "Preco Custo:", 610, 95, out txtPrecoCompra, 110);
            CriarCampo(pnlForm, "Preco Venda:", 730, 95, out txtPrecoVenda, 110);
            
            // Row 3
            CriarCampo(pnlForm, "Qtd. Atual:", 20, 165, out txtEstoqueAtual, 110);
            CriarCampo(pnlForm, "Estoque Min:", 145, 165, out txtEstoqueMinimo, 110);
            
            chkAtivo = new CheckBox();
            chkAtivo.Text = "Ativo?";
            chkAtivo.Location = new Point(270, 185);
            chkAtivo.ForeColor = Color.Black;
            chkAtivo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            chkAtivo.AutoSize = true;
            chkAtivo.Checked = true;
            pnlForm.Controls.Add(chkAtivo);

            // PictureBox para Imagem
            picProduto = new PictureBox();
            picProduto.Location = new Point(860, 25);
            picProduto.Size = new Size(150, 150);
            picProduto.BackColor = Color.White;
            picProduto.BorderStyle = BorderStyle.FixedSingle;
            picProduto.SizeMode = PictureBoxSizeMode.Zoom;
            pnlForm.Controls.Add(picProduto);

            Button btnSelImg = new Button { Text = "📷 SELECIONAR", Location = new Point(860, 185), Width = 150, Height = 30, BackColor = Color.FromArgb(59, 130, 246), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8, FontStyle.Bold) };
            btnSelImg.FlatAppearance.BorderSize = 0;
            btnSelImg.Click += new EventHandler(BtnSelecionarImagem_Click);
            pnlForm.Controls.Add(btnSelImg);

            btnRemover = new Button();
            btnRemover.Text = "🗑️ REMOVER";
            btnRemover.Location = new Point(480, 175);
            btnRemover.Width = 110;
            btnRemover.Height = 40;
            btnRemover.BackColor = Color.FromArgb(239, 68, 68);
            btnRemover.ForeColor = Color.White;
            btnRemover.FlatStyle = FlatStyle.Flat;
            btnRemover.FlatAppearance.BorderSize = 0;
            btnRemover.Font = new Font("Segoe UI Semibold", 9);
            btnRemover.Click += new EventHandler(BtnRemover_Click);

            btnNovo = new Button();
            btnNovo.Text = "🔗 LIMPAR";
            btnNovo.Location = new Point(600, 175);
            btnNovo.Width = 110;
            btnNovo.Height = 40;
            btnNovo.BackColor = Color.FromArgb(71, 85, 105);
            btnNovo.ForeColor = Color.White;
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.FlatAppearance.BorderSize = 0;
            btnNovo.Font = new Font("Segoe UI Semibold", 9);
            btnNovo.Click += new EventHandler(delegate(object s, EventArgs ev) { this.LimparCampos(); });
            
            btnSalvar = new Button();
            btnSalvar.Text = "✅ SALVAR";
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Location = new Point(720, 175);
            btnSalvar.Width = 120;
            btnSalvar.Height = 40;
            btnSalvar.BackColor = Color.FromArgb(16, 185, 129);
            btnSalvar.ForeColor = Color.White;
            btnSalvar.FlatStyle = FlatStyle.Flat;
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.Font = new Font("Segoe UI Semibold", 10);
            btnSalvar.Click += new EventHandler(BtnSalvar_Click);
            
            pnlForm.Controls.Add(btnRemover);
            pnlForm.Controls.Add(btnNovo);
            pnlForm.Controls.Add(btnSalvar);

            gridProdutos = new DataGridView();
            gridProdutos.Location = new Point(25, 345);
            gridProdutos.Width = 1030;
            gridProdutos.Height = 400;
            gridProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridProdutos.BackgroundColor = Color.White;
            gridProdutos.BorderStyle = BorderStyle.None;
            gridProdutos.ReadOnly = true;
            gridProdutos.AllowUserToAddRows = false;
            gridProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridProdutos.RowTemplate.Height = 40;
            gridProdutos.RowHeadersVisible = false;
            gridProdutos.ColumnHeadersHeight = 45;
            gridProdutos.EnableHeadersVisualStyles = false;
            gridProdutos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
            gridProdutos.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            gridProdutos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gridProdutos.DefaultCellStyle.BackColor = Color.White;
            gridProdutos.DefaultCellStyle.ForeColor = Color.Black;
            gridProdutos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 240, 240);
            gridProdutos.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridProdutos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            gridProdutos.CellDoubleClick += new DataGridViewCellEventHandler(GridProdutos_CellDoubleClick);

            this.Controls.Add(pnlTop);
            this.Controls.Add(pnlForm);
            this.Controls.Add(gridProdutos);

            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(FormCadastroProduto_KeyDown);
        }

        private void FormCadastroProduto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) this.Close();
            else if (!txtCodigoBarras.Focused && !txtNome.Focused && !txtDescricao.Focused && 
                     !txtCodigoInterno.Focused && !txtPrecoCompra.Focused && !txtPrecoVenda.Focused &&
                     !txtEstoqueAtual.Focused && !txtEstoqueMinimo.Focused)
            {
                if ((e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9) || 
                    (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9))
                {
                    txtCodigoBarras.Focus();
                }
            }
        }

        private void CriarCampo(Control parent, string labelText, int x, int y, out TextBox txt, int width)
        {
            Label lbl = new Label();
            lbl.Text = labelText;
            lbl.Location = new Point(x, y);
            lbl.ForeColor = Color.Black;
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lbl.AutoSize = true;
            
            txt = new TextBox();
            txt.Location = new Point(x, y + 20);
            txt.Width = width;
            txt.BackColor = Color.White;
            txt.ForeColor = Color.Black;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 12);
            
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
        }

        private void LimparCampos()
        {
            _editProdutoId = 0;
            btnSalvar.Text = "SALVAR";
            btnSalvar.BackColor = Color.FromArgb(22, 163, 74);
            
            txtCodigoBarras.Clear();
            txtCodigoInterno.Clear();
            txtNome.Clear();
            txtDescricao.Clear();
            txtPrecoCompra.Clear();
            txtPrecoVenda.Clear();
            txtEstoqueAtual.Clear();
            txtEstoqueMinimo.Clear();
            chkAtivo.Checked = true;
            cbUnidadeMedida.SelectedIndex = 0;
            if (cbCategoria.Items.Count > 0) cbCategoria.SelectedIndex = 0;
            _imagemBytes = null;
            picProduto.Image = null;
            txtCodigoBarras.Focus();
        }

        private void BtnSelecionarImagem_Click(object? sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try {
                        Image img = Image.FromFile(ofd.FileName);
                        picProduto.Image = img;
                        using (var ms = new System.IO.MemoryStream()) {
                            img.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                            _imagemBytes = ms.ToArray();
                        }
                    } catch (Exception ex) { MessageBox.Show("Erro ao carregar imagem: " + ex.Message); }
                }
            }
        }

        private void GridProdutos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = gridProdutos.Rows[e.RowIndex];
            _editProdutoId = (int)row.Cells["Id"].Value;

            txtCodigoBarras.Text = Convert.ToString(row.Cells["CodigoBarras"].Value);
            txtCodigoInterno.Text = Convert.ToString(row.Cells["CodigoInterno"].Value);
            txtNome.Text = Convert.ToString(row.Cells["Nome"].Value);
            txtDescricao.Text = Convert.ToString(row.Cells["Descricao"].Value);
            cbUnidadeMedida.Text = Convert.ToString(row.Cells["UnidadeMedida"].Value);
            txtPrecoCompra.Text = Convert.ToString(row.Cells["PrecoCompra"].Value);
            txtPrecoVenda.Text = Convert.ToString(row.Cells["PrecoVenda"].Value);
            txtEstoqueAtual.Text = Convert.ToString(row.Cells["QuantidadeEstoque"].Value);
            txtEstoqueMinimo.Text = Convert.ToString(row.Cells["EstoqueMinimo"].Value);
            chkAtivo.Checked = (bool)row.Cells["Ativo"].Value;
            
            if (row.Cells["CategoriaId"].Value != DBNull.Value && row.Cells["CategoriaId"].Value != null)
                cbCategoria.SelectedValue = Convert.ToInt32(row.Cells["CategoriaId"].Value);
            
            _imagemBytes = row.Cells["ImagemData"].Value as byte[];
            if (_imagemBytes != null && _imagemBytes.Length > 0) {
                using (var ms = new System.IO.MemoryStream(_imagemBytes)) {
                    picProduto.Image = Image.FromStream(ms);
                }
            } else {
                picProduto.Image = null;
            }

            btnSalvar.Text = "ATUALIZAR";
            btnSalvar.BackColor = Color.FromArgb(37, 99, 235);
        }

        private void BtnRemover_Click(object sender, EventArgs e)
        {
            if (gridProdutos.CurrentRow == null) { MessageBox.Show("Selecione um produto!"); return; }
            int id = (int)gridProdutos.CurrentRow.Cells["Id"].Value;
            string nome = Convert.ToString(gridProdutos.CurrentRow.Cells["Nome"].Value);

            if (MessageBox.Show("Remover '" + nome + "'?", "SGV", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _produtoRepository.Remover(id);
                CarregarGrid();
                LimparCampos();
            }
        }

        private void CarregarGrid()
        {
            try { gridProdutos.DataSource = _produtoRepository.ObterTodosAtivos(); }
            catch { }
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNome.Text))
            {
                MessageBox.Show("Nome obrigatorio!");
                return;
            }

            try
            {
                decimal pc, pv, qe, em;
                decimal.TryParse(txtPrecoCompra.Text, out pc);
                decimal.TryParse(txtPrecoVenda.Text, out pv);
                decimal.TryParse(txtEstoqueAtual.Text, out qe);
                decimal.TryParse(txtEstoqueMinimo.Text, out em);

                Produto p = new Produto();
                p.Id = _editProdutoId;
                p.CodigoBarras = txtCodigoBarras.Text;
                p.CodigoInterno = txtCodigoInterno.Text;
                p.Nome = txtNome.Text;
                p.Descricao = txtDescricao.Text;
                p.UnidadeMedida = cbUnidadeMedida.Text;
                p.PrecoCompra = pc;
                p.PrecoVenda = pv;
                p.QuantidadeEstoque = qe;
                p.EstoqueMinimo = em;
                p.Ativo = chkAtivo.Checked;
                p.ImagemData = _imagemBytes;
                
                if (cbCategoria.SelectedValue != null)
                {
                    int catId = (int)cbCategoria.SelectedValue;
                    p.CategoriaId = catId > 0 ? catId : (int?)null;
                }

                if (_editProdutoId == 0) _produtoRepository.Adicionar(p);
                else _produtoRepository.Atualizar(p);

                MessageBox.Show("Gravado!");
                LimparCampos();
                CarregarGrid();
            }
            catch (Exception ex) { MessageBox.Show("Erro: " + ex.Message); }
        }
    }
}