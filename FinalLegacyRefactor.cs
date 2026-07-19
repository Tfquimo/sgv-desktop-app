using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class Program {
    static void Main() {
        FixCadastroUsuario();
        FixCadastroProduto();
        FixPrincipal();
    }

    static void FixCadastroUsuario() {
        string path = @"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormCadastroUsuario.cs";
        string code = @"using System;
using System.Drawing;
using System.Windows.Forms;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Application.Services;

namespace SuperMarketManager.UI.Forms
{
    public class FormCadastroUsuario : Form
    {
        private readonly AuthService _authService;
        private readonly Usuario _currentUser;
        private int _editUsuarioId = 0;
        
        private TextBox txtNome;
        private TextBox txtUsername;
        private TextBox txtSenha;
        private ComboBox cbNivelAcesso;
        private DataGridView gridUsuarios;
        private Button btnSalvar;
        private Button btnVoltar;

        private class NivelAcessoItem
        {
            public string Text { get; set; }
            public int Value { get; set; }
            public override string ToString() { return Text; }
        }

        public FormCadastroUsuario(AuthService authService, Usuario currentUser)
        {
            _authService = authService;
            _currentUser = currentUser;
            InitializeSGV();
            CarregarGrid();
        }

        private void InitializeSGV()
        {
            this.Text = ""SGV - Gestao de Equipa"";
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;

            Panel pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 60;
            pnlTop.BackColor = Color.FromArgb(30, 41, 59);

            Label lblTitulo = new Label();
            lblTitulo.Text = ""CADASTRO DE UTILIZADORES"";
            lblTitulo.Font = new Font(""Segoe UI"", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 15);
            
            Button btnVoltarTopo = new Button();
            btnVoltarTopo.Text = ""VOLTAR AO MENU"";
            btnVoltarTopo.Location = new Point(550, 10);
            btnVoltarTopo.Width = 220;
            btnVoltarTopo.Height = 40;
            btnVoltarTopo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVoltarTopo.BackColor = Color.FromArgb(71, 85, 105);
            btnVoltarTopo.ForeColor = Color.White;
            btnVoltarTopo.Font = new Font(""Segoe UI"", 10, FontStyle.Bold);
            btnVoltarTopo.FlatStyle = FlatStyle.Flat;
            btnVoltarTopo.Click += new EventHandler(delegate(object s, EventArgs ev) { this.Close(); });

            pnlTop.Controls.Add(lblTitulo);
            pnlTop.Controls.Add(btnVoltarTopo);

            GroupBox pnlForm = new GroupBox();
            pnlForm.Text = ""Dados do Funcionario"";
            pnlForm.Location = new Point(20, 80);
            pnlForm.Width = 740;
            pnlForm.Height = 180;
            pnlForm.Font = new Font(""Segoe UI"", 10, FontStyle.Bold);

            CriarCampo(pnlForm, ""Nome Completo:"", 20, 30, out txtNome, 300);
            CriarCampo(pnlForm, ""Nome de Acesso (Login):"", 340, 30, out txtUsername, 200);
            CriarCampoSenha(pnlForm, ""Senha:"", 20, 90, out txtSenha, 200);

            Label lblNivel = new Label();
            lblNivel.Text = ""Nivel de Acesso:"";
            lblNivel.Location = new Point(240, 90);
            lblNivel.AutoSize = true;
            lblNivel.Font = new Font(""Segoe UI"", 9, FontStyle.Regular);
            
            cbNivelAcesso = new ComboBox();
            cbNivelAcesso.Location = new Point(240, 110);
            cbNivelAcesso.Width = 200;
            cbNivelAcesso.Font = new Font(""Segoe UI"", 10);
            cbNivelAcesso.DropDownStyle = ComboBoxStyle.DropDownList;
            
            cbNivelAcesso.Items.Add(new NivelAcessoItem { Text = ""1. Administrador"", Value = 1 });
            cbNivelAcesso.Items.Add(new NivelAcessoItem { Text = ""2. Gerente"", Value = 2 });
            cbNivelAcesso.Items.Add(new NivelAcessoItem { Text = ""3. Operador"", Value = 3 });
            cbNivelAcesso.SelectedIndex = 2;
            
            pnlForm.Controls.Add(lblNivel); 
            pnlForm.Controls.Add(cbNivelAcesso);

            btnSalvar = new Button();
            btnSalvar.Text = ""CADASTRAR"";
            btnSalvar.Name = ""btnSalvar"";
            btnSalvar.Location = new Point(480, 105);
            btnSalvar.Width = 240;
            btnSalvar.Height = 40;
            btnSalvar.BackColor = Color.FromArgb(22, 163, 74);
            btnSalvar.ForeColor = Color.White;
            btnSalvar.FlatStyle = FlatStyle.Flat;
            btnSalvar.Font = new Font(""Segoe UI"", 10, FontStyle.Bold);
            btnSalvar.Cursor = Cursors.Hand;
            btnSalvar.Click += new EventHandler(BtnSalvar_Click);

            Button btnRemover = new Button();
            btnRemover.Text = ""REMOVER SELECIONADO"";
            btnRemover.Location = new Point(480, 45);
            btnRemover.Width = 240;
            btnRemover.Height = 40;
            btnRemover.BackColor = Color.FromArgb(220, 38, 38);
            btnRemover.ForeColor = Color.White;
            btnRemover.FlatStyle = FlatStyle.Flat;
            btnRemover.Font = new Font(""Segoe UI"", 10, FontStyle.Bold);
            btnRemover.Cursor = Cursors.Hand;
            btnRemover.Click += new EventHandler(BtnRemover_Click);

            pnlForm.Controls.Add(btnRemover);
            pnlForm.Controls.Add(btnSalvar);

            gridUsuarios = new DataGridView();
            gridUsuarios.Location = new Point(20, 310);
            gridUsuarios.Width = 740;
            gridUsuarios.Height = 180;
            gridUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridUsuarios.BackgroundColor = Color.FromArgb(45, 45, 48);
            gridUsuarios.ReadOnly = true;
            gridUsuarios.AllowUserToAddRows = false;
            gridUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridUsuarios.BorderStyle = BorderStyle.None;
            gridUsuarios.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            gridUsuarios.RowTemplate.Height = 40;
            gridUsuarios.RowHeadersVisible = false;
            gridUsuarios.CellDoubleClick += new DataGridViewCellEventHandler(GridUsuarios_CellDoubleClick);
            gridUsuarios.DataBindingComplete += new DataGridViewBindingCompleteEventHandler(GridUsuarios_DataBindingComplete);

            btnVoltar = new Button();
            btnVoltar.Text = ""VOLTAR (ESC)"";
            btnVoltar.Location = new Point(20, 505);
            btnVoltar.Width = 150;
            btnVoltar.Height = 40;
            btnVoltar.BackColor = Color.FromArgb(100, 116, 139);
            btnVoltar.ForeColor = Color.White;
            btnVoltar.FlatStyle = FlatStyle.Flat;
            btnVoltar.Font = new Font(""Segoe UI"", 9, FontStyle.Bold);
            btnVoltar.Cursor = Cursors.Hand;
            btnVoltar.Click += new EventHandler(delegate(object s, EventArgs ev) { this.Close(); });

            Label lblBusca = new Label();
            lblBusca.Text = ""Utilizadores Registados (SQLite):"";
            lblBusca.Location = new Point(20, 275);
            lblBusca.AutoSize = true;
            lblBusca.Font = new Font(""Segoe UI"", 10, FontStyle.Bold);
            lblBusca.ForeColor = Color.White;

            this.Controls.Add(pnlTop); 
            this.Controls.Add(pnlForm); 
            this.Controls.Add(lblBusca); 
            this.Controls.Add(gridUsuarios); 
            this.Controls.Add(btnVoltar);
            
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(delegate(object s, KeyEventArgs ev) { if (ev.KeyCode == Keys.Escape) this.Close(); });
        }

        private void GridUsuarios_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try
            {
                if (gridUsuarios.Columns.Count > 0)
                {
                    if (gridUsuarios.Columns.Contains(""SenhaHash"")) 
                        gridUsuarios.Columns[""SenhaHash""].Visible = false;
                    
                    if (gridUsuarios.Columns.Contains(""Id"")) 
                        gridUsuarios.Columns[""Id""].Width = 40;
                }
            }
            catch { }
        }

        private void CriarCampo(Control parent, string labelText, int x, int y, out TextBox txt, int width)
        {
            Label lbl = new Label();
            lbl.Text = labelText;
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            lbl.Font = new Font(""Segoe UI"", 9, FontStyle.Regular);
            
            txt = new TextBox();
            txt.Location = new Point(x, y + 20);
            txt.Width = width;
            txt.Font = new Font(""Segoe UI"", 10);
            
            parent.Controls.Add(lbl); 
            parent.Controls.Add(txt);
        }
        
        private void CriarCampoSenha(Control parent, string labelText, int x, int y, out TextBox txt, int width)
        {
            CriarCampo(parent, labelText, x, y, out txt, width);
            txt.PasswordChar = '*';
        }

        private void LimparCampos()
        {
            _editUsuarioId = 0;
            btnSalvar.Text = ""CADASTRAR"";
            btnSalvar.BackColor = Color.FromArgb(22, 163, 74);
            txtNome.Clear(); 
            txtUsername.Clear(); 
            txtSenha.Clear();
            txtSenha.PlaceholderText = """";
            cbNivelAcesso.SelectedIndex = 2;
        }

        private void GridUsuarios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = gridUsuarios.Rows[e.RowIndex];
            _editUsuarioId = (int)row.Cells[""Id""].Value;

            txtNome.Text = Convert.ToString(row.Cells[""NomeCompleto""].Value);
            txtUsername.Text = Convert.ToString(row.Cells[""Username""].Value);
            txtSenha.Clear();
            txtSenha.PlaceholderText = ""Deixe vazio para manter atual"";

            int perfilId = (int)row.Cells[""PerfilId""].Value;
            foreach (NivelAcessoItem item in cbNivelAcesso.Items)
            {
                if (item.Value == perfilId) { cbNivelAcesso.SelectedItem = item; break; }
            }

            btnSalvar.Text = ""ATUALIZAR"";
            btnSalvar.BackColor = Color.FromArgb(37, 99, 235);
        }

        private void BtnRemover_Click(object sender, EventArgs e)
        {
            if (_currentUser.PerfilId != 1) 
            { 
                MessageBox.Show(""Apenas administradores podem remover funcionarios!"", ""Acesso Negado"", MessageBoxButtons.OK, MessageBoxIcon.Stop); 
                return; 
            }

            if (gridUsuarios.CurrentRow == null) { MessageBox.Show(""Selecione um funcionario na tabela!""); return; }
            int id = (int)gridUsuarios.CurrentRow.Cells[""Id""].Value;
            string nome = Convert.ToString(gridUsuarios.CurrentRow.Cells[""NomeCompleto""].Value);

            if (id == _currentUser.Id) { MessageBox.Show(""Voce nao pode remover o seu proprio usuario!""); return; }

            if (MessageBox.Show(""Deseja realmente remover o funcionario '"" + nome + ""'?"", ""Confirmacao"", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _authService.RemoverUsuario(id);
                CarregarGrid();
                LimparCampos();
            }
        }

        private void CarregarGrid()
        {
            try {
                gridUsuarios.DataSource = null; 
                gridUsuarios.DataSource = _authService.ObterTodosUsuarios();
            } catch { }
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show(""Preencha o Nome de Usuario (Login)!"", ""SGV"", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_editUsuarioId == 0 && string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show(""Preencha a Senha para novos usuarios!"", ""SGV"", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int perfilId = 3;
                if (cbNivelAcesso.SelectedItem != null)
                {
                    perfilId = ((NivelAcessoItem)cbNivelAcesso.SelectedItem).Value;
                }

                Usuario usuario = new Usuario();
                usuario.Id = _editUsuarioId;
                usuario.NomeCompleto = txtNome.Text;
                usuario.Username = txtUsername.Text;
                usuario.PerfilId = perfilId;
                usuario.Ativo = true;

                if (_editUsuarioId == 0)
                {
                    _authService.RegistrarUsuario(usuario, txtSenha.Text);
                    MessageBox.Show(""Usuario criado com sucesso!"", ""SGV"", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _authService.AtualizarUsuario(usuario, string.IsNullOrWhiteSpace(txtSenha.Text) ? null : txtSenha.Text);
                    MessageBox.Show(""Usuario atualizado com sucesso!"", ""SGV"", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                
                LimparCampos();
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(""Erro ao salvar: "" + ex.Message, ""SGV"", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}";
        File.WriteAllText(path, code, new UTF8Encoding(false));
    }

    static void FixCadastroProduto() {
        string path = @"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormCadastroProduto.cs";
        string code = @"using System;
using System.Drawing;
using System.Windows.Forms;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;

namespace SuperMarketManager.UI.Forms
{
    public class FormCadastroProduto : Form
    {
        private readonly IProdutoRepository _produtoRepository;
        private int _editProdutoId = 0;
        
        private TextBox txtCodigoBarras;
        private TextBox txtCodigoInterno;
        private TextBox txtNome;
        private TextBox txtDescricao;
        private ComboBox cbUnidadeMedida;
        private TextBox txtPrecoCompra;
        private TextBox txtPrecoVenda;
        private TextBox txtEstoqueAtual;
        private TextBox txtEstoqueMinimo;
        private CheckBox chkAtivo;
        private DataGridView gridProdutos;
        private Button btnSalvar;
        private Button btnNovo;

        public FormCadastroProduto(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
            InitializeSGV();
            CarregarGrid();
        }

        private void InitializeSGV()
        {
            this.Text = ""SGV - Gestao de Stock"";
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.Size = new Size(1024, 768);
            this.StartPosition = FormStartPosition.CenterParent;

            Panel pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 60;
            pnlTop.BackColor = Color.FromArgb(30, 41, 59);

            Label lblTitulo = new Label();
            lblTitulo.Text = ""CADASTRO DE PRODUTOS"";
            lblTitulo.Font = new Font(""Segoe UI"", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(20, 15);
            
            Button btnVoltarTopo = new Button();
            btnVoltarTopo.Text = ""VOLTAR AO MENU"";
            btnVoltarTopo.Location = new Point(750, 10);
            btnVoltarTopo.Width = 220;
            btnVoltarTopo.Height = 40;
            btnVoltarTopo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVoltarTopo.BackColor = Color.FromArgb(71, 85, 105);
            btnVoltarTopo.ForeColor = Color.White;
            btnVoltarTopo.Font = new Font(""Segoe UI"", 10, FontStyle.Bold);
            btnVoltarTopo.FlatStyle = FlatStyle.Flat;
            btnVoltarTopo.Click += new EventHandler(delegate(object s, EventArgs ev) { this.Close(); });

            pnlTop.Controls.Add(lblTitulo);
            pnlTop.Controls.Add(btnVoltarTopo);
            
            GroupBox pnlForm = new GroupBox();
            pnlForm.Text = ""Dados do Produto"";
            pnlForm.Location = new Point(20, 80);
            pnlForm.Width = 960;
            pnlForm.Height = 250;
            pnlForm.Font = new Font(""Segoe UI"", 10, FontStyle.Bold);
            
            CriarCampo(pnlForm, ""Cod. Barras:"", 20, 40, out txtCodigoBarras, 200);
            CriarCampo(pnlForm, ""Cod. Interno:"", 240, 40, out txtCodigoInterno, 150);
            CriarCampo(pnlForm, ""Nome:"", 410, 40, out txtNome, 530);
            CriarCampo(pnlForm, ""Descricao:"", 20, 100, out txtDescricao, 370);
            
            Label lblUnidade = new Label();
            lblUnidade.Text = ""Un."";
            lblUnidade.Location = new Point(410, 100);
            lblUnidade.AutoSize = true;
            lblUnidade.Font = new Font(""Segoe UI"", 9);
            
            cbUnidadeMedida = new ComboBox();
            cbUnidadeMedida.Location = new Point(410, 120);
            cbUnidadeMedida.Width = 80;
            cbUnidadeMedida.Font = new Font(""Segoe UI"", 10);
            cbUnidadeMedida.DropDownStyle = ComboBoxStyle.DropDownList;
            cbUnidadeMedida.Items.AddRange(new string[] { ""UN"", ""KG"", ""L"", ""CX"" });
            cbUnidadeMedida.SelectedIndex = 0;
            
            pnlForm.Controls.Add(lblUnidade); 
            pnlForm.Controls.Add(cbUnidadeMedida);

            CriarCampo(pnlForm, ""Preco Custo:"", 510, 100, out txtPrecoCompra, 140);
            CriarCampo(pnlForm, ""Preco Venda:"", 670, 100, out txtPrecoVenda, 140);
            CriarCampo(pnlForm, ""Qtd. Atual:"", 20, 160, out txtEstoqueAtual, 120);
            txtEstoqueAtual.BackColor = Color.FromArgb(254, 252, 232);
            CriarCampo(pnlForm, ""Estoque Min:"", 160, 160, out txtEstoqueMinimo, 120);
            
            chkAtivo = new CheckBox();
            chkAtivo.Text = ""Ativo?"";
            chkAtivo.Location = new Point(310, 182);
            chkAtivo.AutoSize = true;
            chkAtivo.Font = new Font(""Segoe UI"", 10);
            chkAtivo.Checked = true;
            pnlForm.Controls.Add(chkAtivo);

            btnNovo = new Button();
            btnNovo.Text = ""LIMPAR"";
            btnNovo.Location = new Point(590, 175);
            btnNovo.Width = 160;
            btnNovo.Height = 40;
            btnNovo.FlatStyle = FlatStyle.Flat;
            btnNovo.BackColor = Color.LightGray;
            btnNovo.Click += new EventHandler(delegate(object s, EventArgs ev) { this.LimparCampos(); });
            
            btnSalvar = new Button();
            btnSalvar.Text = ""SALVAR"";
            btnSalvar.Name = ""btnSalvar"";
            btnSalvar.Location = new Point(780, 175);
            btnSalvar.Width = 160;
            btnSalvar.Height = 40;
            btnSalvar.BackColor = Color.FromArgb(22, 163, 74);
            btnSalvar.ForeColor = Color.White;
            btnSalvar.FlatStyle = FlatStyle.Flat;
            btnSalvar.Click += new EventHandler(BtnSalvar_Click);

            Button btnRemover = new Button();
            btnRemover.Text = ""REMOVER"";
            btnRemover.Location = new Point(410, 175);
            btnRemover.Width = 170;
            btnRemover.Height = 40;
            btnRemover.BackColor = Color.FromArgb(220, 38, 38);
            btnRemover.ForeColor = Color.White;
            btnRemover.FlatStyle = FlatStyle.Flat;
            btnRemover.Font = new Font(""Segoe UI"", 9, FontStyle.Bold);
            btnRemover.Click += new EventHandler(BtnRemover_Click);
            
            pnlForm.Controls.Add(btnRemover);
            pnlForm.Controls.Add(btnNovo);
            pnlForm.Controls.Add(btnSalvar);

            Button btnVoltar = new Button();
            btnVoltar.Text = ""VOLTAR (ESC)"";
            btnVoltar.Location = new Point(20, 715);
            btnVoltar.Width = 150;
            btnVoltar.Height = 40;
            btnVoltar.BackColor = Color.LightGray;
            btnVoltar.FlatStyle = FlatStyle.Flat;
            btnVoltar.Click += new EventHandler(delegate(object s, EventArgs ev) { this.Close(); });

            Label lblBusca = new Label();
            lblBusca.Text = ""Produtos Inventariados:"";
            lblBusca.Location = new Point(20, 350);
            lblBusca.AutoSize = true;
            lblBusca.Font = new Font(""Segoe UI"", 10, FontStyle.Bold);
            lblBusca.ForeColor = Color.White;
            
            gridProdutos = new DataGridView();
            gridProdutos.Location = new Point(20, 380);
            gridProdutos.Width = 960;
            gridProdutos.Height = 320;
            gridProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridProdutos.BackgroundColor = Color.FromArgb(45, 45, 48);
            gridProdutos.ReadOnly = true;
            gridProdutos.AllowUserToAddRows = false;
            gridProdutos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridProdutos.RowTemplate.Height = 35;
            gridProdutos.RowHeadersVisible = false;
            gridProdutos.CellDoubleClick += new DataGridViewCellEventHandler(GridProdutos_CellDoubleClick);

            this.Controls.Add(pnlTop);
            this.Controls.Add(pnlForm);
            this.Controls.Add(lblBusca);
            this.Controls.Add(gridProdutos);
            this.Controls.Add(btnVoltar);

            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(delegate(object s, KeyEventArgs ev) { if (ev.KeyCode == Keys.Escape) this.Close(); });
        }

        private void CriarCampo(Control parent, string labelText, int x, int y, out TextBox txt, int width)
        {
            Label lbl = new Label();
            lbl.Text = labelText;
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            lbl.Font = new Font(""Segoe UI"", 9);
            
            txt = new TextBox();
            txt.Location = new Point(x, y + 20);
            txt.Width = width;
            txt.Font = new Font(""Segoe UI"", 10);
            
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
        }

        private void LimparCampos()
        {
            _editProdutoId = 0;
            btnSalvar.Text = ""SALVAR"";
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
            txtCodigoBarras.Focus();
        }

        private void GridProdutos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = gridProdutos.Rows[e.RowIndex];
            _editProdutoId = (int)row.Cells[""Id""].Value;

            txtCodigoBarras.Text = Convert.ToString(row.Cells[""CodigoBarras""].Value);
            txtCodigoInterno.Text = Convert.ToString(row.Cells[""CodigoInterno""].Value);
            txtNome.Text = Convert.ToString(row.Cells[""Nome""].Value);
            txtDescricao.Text = Convert.ToString(row.Cells[""Descricao""].Value);
            cbUnidadeMedida.Text = Convert.ToString(row.Cells[""UnidadeMedida""].Value);
            txtPrecoCompra.Text = Convert.ToString(row.Cells[""PrecoCompra""].Value);
            txtPrecoVenda.Text = Convert.ToString(row.Cells[""PrecoVenda""].Value);
            txtEstoqueAtual.Text = Convert.ToString(row.Cells[""QuantidadeEstoque""].Value);
            txtEstoqueMinimo.Text = Convert.ToString(row.Cells[""EstoqueMinimo""].Value);
            chkAtivo.Checked = (bool)row.Cells[""Ativo""].Value;

            btnSalvar.Text = ""ATUALIZAR"";
            btnSalvar.BackColor = Color.FromArgb(37, 99, 235);
        }

        private void BtnRemover_Click(object sender, EventArgs e)
        {
            if (gridProdutos.CurrentRow == null) { MessageBox.Show(""Selecione um produto!""); return; }
            int id = (int)gridProdutos.CurrentRow.Cells[""Id""].Value;
            string nome = Convert.ToString(gridProdutos.CurrentRow.Cells[""Nome""].Value);

            if (MessageBox.Show(""Deseja realmente remover '"" + nome + ""'?"", ""Confirmacao"", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show(""Nome obrigatorio!"", ""SGV"", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            try
            {
                double pc, pv, qe, em;
                double.TryParse(txtPrecoCompra.Text, out pc);
                double.TryParse(txtPrecoVenda.Text, out pv);
                double.TryParse(txtEstoqueAtual.Text, out qe);
                double.TryParse(txtEstoqueMinimo.Text, out em);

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

                if (_editProdutoId == 0) _produtoRepository.Adicionar(p);
                else _produtoRepository.Atualizar(p);

                MessageBox.Show(""Gravado com sucesso!"", ""SGV"", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                CarregarGrid();
            }
            catch (Exception ex) { MessageBox.Show(""Erro: "" + ex.Message); }
        }
    }
}";
        File.WriteAllText(path, code, new UTF8Encoding(false));
    }

    static void FixPrincipal() {
        string path = @"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\FormPrincipal.cs";
        string code = File.ReadAllText(path, Encoding.UTF8);
        
        // Final cleaning of mangled chars and complex initializers
        code = code.Replace("âš ï¸ ", " [!] ");
        code = code.Replace("âœ”ï¸ ", " [OK] ");
        code = code.Replace("🧑‍💼", " EQUIPA ");
        code = code.Replace("🏠", " DASH ");
        code = code.Replace("🛒", " PDV ");
        code = code.Replace("📈", " VENDAS ");
        code = code.Replace("📦", " PROD ");
        code = code.Replace("📉", " STOCK ");
        code = code.Replace("📊", " RELAT ");
        code = code.Replace("💰", " CAIXA ");
        code = code.Replace("🚚", " FORNECE ");
        code = code.Replace("⚙️", " CONFIG ");
        code = code.Replace("🚪", " SAIR ");
        code = code.Replace("â¬…ï¸ ", " [<-] ");
        
        // Ensure no nullable reference types
        code = code.Replace("private Form? currentChildForm;", "private Form currentChildForm;");
        
        File.WriteAllText(path, code, new UTF8Encoding(false));
    }
}
