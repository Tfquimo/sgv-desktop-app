using System;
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
        private Button btnRemover;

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
            this.Text = "SGV - Gestao de Equipa";
            this.BackColor = Color.FromArgb(240, 238, 238); // Light theme
            this.Size = new Size(1100, 800);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;

            Panel pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 70;
            pnlTop.BackColor = Color.Transparent;

            Label lblIcon = new Label { Text = "👥", Font = new Font("Segoe UI", 24), ForeColor = Color.Black, Location = new Point(20, 15), AutoSize = true };

            Label lblTitulo = new Label();
            lblTitulo.Text = "CADASTRO DE UTILIZADORES";
            lblTitulo.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitulo.ForeColor = Color.Black;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(85, 20);
            
            Button btnVoltarTopo = new Button();
            btnVoltarTopo.Text = "VOLTAR AO MENU";
            btnVoltarTopo.Location = new Point(850, 15);
            btnVoltarTopo.Width = 220;
            btnVoltarTopo.Height = 40;
            btnVoltarTopo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVoltarTopo.BackColor = Color.FromArgb(220, 220, 220);
            btnVoltarTopo.ForeColor = Color.Black;
            btnVoltarTopo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnVoltarTopo.FlatStyle = FlatStyle.Flat;
            btnVoltarTopo.Click += new EventHandler(delegate(object s, EventArgs ev) { this.Close(); });

            pnlTop.Controls.Add(lblTitulo);
            pnlTop.Controls.Add(btnVoltarTopo);

            Panel pnlForm = new Panel();
            pnlForm.BackColor = Color.White; // White card
            pnlForm.Location = new Point(25, 85);
            pnlForm.Width = 1030;
            pnlForm.Height = 180;
            pnlForm.Padding = new Padding(20);

            CriarCampo(pnlForm, "Nome Completo:", 20, 30, out txtNome, 300);
            CriarCampo(pnlForm, "Nome de Acesso (Login):", 340, 30, out txtUsername, 200);
            CriarCampoSenha(pnlForm, "Senha:", 20, 95, out txtSenha, 200);

            Label lblNivel = new Label();
            lblNivel.Text = "Nivel de Acesso:";
            lblNivel.Location = new Point(240, 95);
            lblNivel.AutoSize = true;
            lblNivel.ForeColor = Color.Black;
            lblNivel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            
            cbNivelAcesso = new ComboBox();
            cbNivelAcesso.Location = new Point(240, 115);
            cbNivelAcesso.Width = 200;
            cbNivelAcesso.BackColor = Color.White; // Light cb
            cbNivelAcesso.ForeColor = Color.Black;
            cbNivelAcesso.FlatStyle = FlatStyle.Flat;
            cbNivelAcesso.Font = new Font("Segoe UI", 11);
            cbNivelAcesso.DropDownStyle = ComboBoxStyle.DropDownList;
            
            cbNivelAcesso.Items.Add(new NivelAcessoItem { Text = "1. Administrador", Value = 1 });
            cbNivelAcesso.Items.Add(new NivelAcessoItem { Text = "2. Gerente", Value = 2 });
            cbNivelAcesso.Items.Add(new NivelAcessoItem { Text = "3. Operador", Value = 3 });
            cbNivelAcesso.SelectedIndex = 2;
            
            pnlForm.Controls.Add(lblNivel); 
            pnlForm.Controls.Add(cbNivelAcesso);

            btnSalvar = new Button();
            btnSalvar.Text = "ADICIONAR"; // Better than "CADASTRAR"
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Location = new Point(480, 105);
            btnSalvar.Width = 120; // Reduced from 240
            btnSalvar.Height = 40;
            btnSalvar.BackColor = Color.FromArgb(16, 185, 129); // Emerald 500
            btnSalvar.ForeColor = Color.White;
            btnSalvar.FlatStyle = FlatStyle.Flat;
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.Font = new Font("Segoe UI Semibold", 10);
            btnSalvar.Cursor = Cursors.Hand;
            btnSalvar.Click += new EventHandler(BtnSalvar_Click);

            btnRemover = new Button();
            btnRemover.Text = "REMOVER";
            btnRemover.Location = new Point(610, 105); // More compact
            btnRemover.Width = 110; // Reduced from 240
            btnRemover.Height = 40;
            btnRemover.BackColor = Color.FromArgb(239, 68, 68); // Red 500
            btnRemover.ForeColor = Color.White;
            btnRemover.FlatStyle = FlatStyle.Flat;
            btnRemover.FlatAppearance.BorderSize = 0;
            btnRemover.Font = new Font("Segoe UI Semibold", 10);
            btnRemover.Cursor = Cursors.Hand;
            btnRemover.Click += new EventHandler(BtnRemover_Click);

            pnlForm.Controls.Add(btnRemover);
            pnlForm.Controls.Add(btnSalvar);

            gridUsuarios = new DataGridView();
            gridUsuarios.Location = new Point(25, 335);
            gridUsuarios.Width = 1030;
            gridUsuarios.Height = 350;
            gridUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridUsuarios.BackgroundColor = Color.White;
            gridUsuarios.ReadOnly = true;
            gridUsuarios.AllowUserToAddRows = false;
            gridUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridUsuarios.BorderStyle = BorderStyle.None;
            gridUsuarios.RowTemplate.Height = 40;
            gridUsuarios.RowHeadersVisible = false;
            gridUsuarios.EnableHeadersVisualStyles = false;
            gridUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
            gridUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            gridUsuarios.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gridUsuarios.DefaultCellStyle.BackColor = Color.White;
            gridUsuarios.DefaultCellStyle.ForeColor = Color.Black;
            gridUsuarios.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 240, 240);
            gridUsuarios.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridUsuarios.CellDoubleClick += new DataGridViewCellEventHandler(GridUsuarios_CellDoubleClick);
            gridUsuarios.DataBindingComplete += new DataGridViewBindingCompleteEventHandler(GridUsuarios_DataBindingComplete);
            gridUsuarios.Columns.Clear();
            gridUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "Id", Width = 40 });
            gridUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "NomeCompleto", HeaderText = "Nome Completo", FillWeight = 35 });
            gridUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "Username", HeaderText = "Username", FillWeight = 25 });
            gridUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "NivelAcesso", HeaderText = "Nível de Acesso", FillWeight = 25 });
            gridUsuarios.Columns.Add(new DataGridViewCheckBoxColumn { Name = "Ativo", HeaderText = "Ativo", FillWeight = 10 });
            gridUsuarios.Columns.Add(new DataGridViewTextBoxColumn { Name = "PerfilId", Visible = false }); // Oculta para edição

            btnVoltar = new Button();
            btnVoltar.Text = "VOLTAR (ESC)";
            btnVoltar.Location = new Point(20, 505);
            btnVoltar.Width = 150;
            btnVoltar.Height = 40;
            btnVoltar.BackColor = Color.FromArgb(100, 116, 139);
            btnVoltar.ForeColor = Color.White;
            btnVoltar.FlatStyle = FlatStyle.Flat;
            btnVoltar.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnVoltar.Cursor = Cursors.Hand;
            btnVoltar.Click += new EventHandler(delegate(object s, EventArgs ev) { this.Close(); });

            Label lblBusca = new Label();
            lblBusca.Text = "UTILIZADORES REGISTADOS:";
            lblBusca.Location = new Point(25, 295);
            lblBusca.AutoSize = true;
            lblBusca.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblBusca.ForeColor = Color.Black;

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
                    if (gridUsuarios.Columns.Contains("SenhaHash")) 
                        gridUsuarios.Columns["SenhaHash"].Visible = false;
                    
                    if (gridUsuarios.Columns.Contains("Id")) 
                        gridUsuarios.Columns["Id"].Width = 40;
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
            lbl.ForeColor = Color.Black;
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            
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
        
        private void CriarCampoSenha(Control parent, string labelText, int x, int y, out TextBox txt, int width)
        {
            CriarCampo(parent, labelText, x, y, out txt, width);
            txt.PasswordChar = '*';
        }

        private void LimparCampos()
        {
            _editUsuarioId = 0;
            btnSalvar.Text = "CADASTRAR";
            btnSalvar.BackColor = Color.FromArgb(22, 163, 74);
            txtNome.Clear(); 
            txtUsername.Clear(); 
            txtSenha.Clear();
            cbNivelAcesso.SelectedIndex = 2;
        }

        private void GridUsuarios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = gridUsuarios.Rows[e.RowIndex];
            _editUsuarioId = (int)row.Cells["Id"].Value;

            txtNome.Text = Convert.ToString(row.Cells["NomeCompleto"].Value);
            txtUsername.Text = Convert.ToString(row.Cells["Username"].Value);
            txtSenha.Clear();

            int perfilId = (int)row.Cells["PerfilId"].Value;
            foreach (NivelAcessoItem item in cbNivelAcesso.Items)
            {
                if (item.Value == perfilId) { cbNivelAcesso.SelectedItem = item; break; }
            }

            btnSalvar.Text = "ATUALIZAR";
            btnSalvar.BackColor = Color.FromArgb(37, 99, 235);
        }

        private void BtnRemover_Click(object sender, EventArgs e)
        {
            if (_currentUser.PerfilId != 1) 
            { 
                MessageBox.Show("Apenas administradores podem remover funcionários!"); 
                return; 
            }

            if (gridUsuarios.CurrentRow == null) { MessageBox.Show("Selecione um funcionário na tabela!"); return; }
            int id = (int)gridUsuarios.CurrentRow.Cells["Id"].Value;
            string nome = Convert.ToString(gridUsuarios.CurrentRow.Cells["NomeCompleto"].Value);

            if (id == _currentUser.Id) { MessageBox.Show("Você não pode remover o seu próprio usuário!"); return; }

            if (MessageBox.Show("Deseja realmente remover o funcionário '" + nome + "'?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _authService.RemoverUsuario(id);
                CarregarGrid();
                LimparCampos();
            }
        }

        private string ObterNomePerfil(int perfilId) => perfilId switch
        {
            1 => "Administrador",
            2 => "Gerente",
            3 => "Operador",
            _ => "Desconhecido"
        };

        private void CarregarGrid()
        {
            try {
                gridUsuarios.Rows.Clear();
                foreach (var u in _authService.ObterTodosUsuarios())
                {
                    gridUsuarios.Rows.Add(u.Id, u.NomeCompleto, u.Username, ObterNomePerfil(u.PerfilId), u.Ativo, u.PerfilId);
                }
            } catch { }
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text))
            {
                MessageBox.Show("Preencha o Nome de Usuário (Login)!");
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
                    MessageBox.Show("Usuário criado!");
                }
                else
                {
                    _authService.AtualizarUsuario(usuario, txtSenha.Text);
                    MessageBox.Show("Usuário atualizado!");
                }
                
                LimparCampos();
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar: " + ex.Message);
            }
        }
    }
}