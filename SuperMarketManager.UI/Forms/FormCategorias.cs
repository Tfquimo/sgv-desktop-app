using System;
using System.Drawing;
using System.Windows.Forms;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Domain.Interfaces;

namespace SuperMarketManager.UI.Forms
{
    public class FormCategorias : Form
    {
        private readonly ICategoriaRepository _categoriaRepository;

        private TextBox txtNome;
        private DataGridView gridCategorias;
        private Button btnSalvar;
        private Button btnNovo;
        private Button btnRemover;
        private int _editId = 0;

        public FormCategorias(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
            InitializeSGV();
            CarregarGrid();
        }

        private void InitializeSGV()
        {
            this.Text = "SGV - Categorias";
            this.BackColor = Color.FromArgb(240, 238, 238);
            this.Size = new Size(700, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;

            // ─── CABEÇALHO ───────────────────────────────────────────────
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.Transparent, Padding = new Padding(20, 15, 0, 0) };
            Label lblTitulo = new Label
            {
                Text = "    🏷️  GESTÃO DE CATEGORIAS",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlTop.Controls.Add(lblTitulo);

            // ─── CARD DO FORMULÁRIO ───────────────────────────────────────
            Panel pnlForm = new Panel
            {
                BackColor = Color.White,
                Location = new Point(25, 80),
                Width = 630,
                Height = 80,
                Padding = new Padding(20)
            };

            // Nome
            Label lblNomeLabel = new Label
            {
                Text = "Nome da Categoria:",
                Location = new Point(20, 15),
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                AutoSize = true
            };

            txtNome = new TextBox
            {
                Location = new Point(20, 35),
                Width = 360,
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Botão Salvar
            btnSalvar = new Button
            {
                Text = "✅ SALVAR",
                Location = new Point(400, 32),
                Width = 100,
                Height = 35,
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9),
                Cursor = Cursors.Hand
            };
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.Click += BtnSalvar_Click;

            // Botão Limpar
            btnNovo = new Button
            {
                Text = "🔄 NOVO",
                Location = new Point(510, 32),
                Width = 100,
                Height = 35,
                BackColor = Color.FromArgb(71, 85, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9),
                Cursor = Cursors.Hand
            };
            btnNovo.FlatAppearance.BorderSize = 0;
            btnNovo.Click += (s, e) => LimparCampos();

            pnlForm.Controls.Add(lblNomeLabel);
            pnlForm.Controls.Add(txtNome);
            pnlForm.Controls.Add(btnSalvar);
            pnlForm.Controls.Add(btnNovo);

            // ─── GRID ─────────────────────────────────────────────────────
            Label lblLista = new Label
            {
                Text = "Categorias cadastradas:",
                Location = new Point(25, 175),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true
            };

            gridCategorias = new DataGridView
            {
                Location = new Point(25, 200),
                Width = 630,
                Height = 270,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowTemplate = { Height = 42 },
                RowHeadersVisible = false,
                ColumnHeadersHeight = 42,
                EnableHeadersVisualStyles = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(230, 230, 230)
            };
            gridCategorias.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 230, 230);
            gridCategorias.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            gridCategorias.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gridCategorias.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            gridCategorias.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 245, 233);
            gridCategorias.DefaultCellStyle.SelectionForeColor = Color.Black;
            gridCategorias.CellDoubleClick += Grid_CellDoubleClick;

            // Botão Remover
            btnRemover = new Button
            {
                Text = "🗑️ REMOVER SELECIONADA",
                Location = new Point(25, 480),
                Width = 210,
                Height = 38,
                BackColor = Color.FromArgb(239, 68, 68),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9),
                Cursor = Cursors.Hand
            };
            btnRemover.FlatAppearance.BorderSize = 0;
            btnRemover.Click += BtnRemover_Click;

            Label lblDica = new Label
            {
                Text = "💡 Duplo clique numa linha para editar",
                Location = new Point(250, 490),
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 9),
                AutoSize = true
            };

            this.Controls.Add(pnlTop);
            this.Controls.Add(pnlForm);
            this.Controls.Add(lblLista);
            this.Controls.Add(gridCategorias);
            this.Controls.Add(btnRemover);
            this.Controls.Add(lblDica);

            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };
        }

        private void CarregarGrid()
        {
            try
            {
                var lista = _categoriaRepository.ObterTodasAtivas();
                gridCategorias.DataSource = null;
                gridCategorias.Columns.Clear();
                gridCategorias.DataSource = new System.Collections.Generic.List<Categoria>(lista);

                if (gridCategorias.Columns.Contains("Id"))
                    gridCategorias.Columns["Id"].Visible = false;
                if (gridCategorias.Columns.Contains("Ativo"))
                    gridCategorias.Columns["Ativo"].Visible = false;
                if (gridCategorias.Columns.Contains("Nome"))
                    gridCategorias.Columns["Nome"].HeaderText = "Nome da Categoria";
            }
            catch { }
        }

        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = gridCategorias.Rows[e.RowIndex];
            _editId = (int)row.Cells["Id"].Value;
            txtNome.Text = Convert.ToString(row.Cells["Nome"].Value);
            btnSalvar.Text = "✏️ ATUALIZAR";
            btnSalvar.BackColor = Color.FromArgb(37, 99, 235);
            txtNome.Focus();
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            if (string.IsNullOrEmpty(nome))
            {
                MessageBox.Show("Digite o nome da categoria!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }

            try
            {
                if (_editId == 0)
                {
                    _categoriaRepository.Adicionar(new Categoria { Nome = nome, Ativo = true });
                    MessageBox.Show("Categoria criada com sucesso!", "SGV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _categoriaRepository.Atualizar(new Categoria { Id = _editId, Nome = nome, Ativo = true });
                    MessageBox.Show("Categoria atualizada!", "SGV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimparCampos();
                CarregarGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRemover_Click(object sender, EventArgs e)
        {
            if (gridCategorias.CurrentRow == null)
            {
                MessageBox.Show("Selecione uma categoria!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nome = Convert.ToString(gridCategorias.CurrentRow.Cells["Nome"].Value);
            if (MessageBox.Show($"Remover a categoria '{nome}'?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int id = (int)gridCategorias.CurrentRow.Cells["Id"].Value;
                _categoriaRepository.Remover(id);
                LimparCampos();
                CarregarGrid();
            }
        }

        private void LimparCampos()
        {
            _editId = 0;
            txtNome.Clear();
            btnSalvar.Text = "✅ SALVAR";
            btnSalvar.BackColor = Color.FromArgb(16, 185, 129);
            txtNome.Focus();
        }
    }
}
