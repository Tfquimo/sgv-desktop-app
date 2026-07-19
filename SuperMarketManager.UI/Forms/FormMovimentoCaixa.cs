using System;
using System.Drawing;
using System.Windows.Forms;
using SuperMarketManager.Application.Services;

namespace SuperMarketManager.UI.Forms
{
    public class FormMovimentoCaixa : Form
    {
        private readonly CaixaService _caixaService;
        private readonly int _caixaId;
        
        private ComboBox cbTipo;
        private TextBox txtValor;
        private TextBox txtDescricao;
        private Button btnSalvar;

        public FormMovimentoCaixa(CaixaService caixaService, int caixaId)
        {
            _caixaService = caixaService;
            _caixaId = caixaId;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Movimentação de Caixa (Sangria/Suprimento)";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(240, 238, 238); // Light theme
            this.ForeColor = Color.Black;

            Label lblTipo = new Label { Text = "Tipo de Movimento:", Location = new Point(30, 30), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            cbTipo = new ComboBox { Location = new Point(30, 55), Width = 320, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
            cbTipo.Items.AddRange(new string[] { "SUPRIMENTO (Entrada de Dinheiro)", "SANGRIA (Retirada de Dinheiro)" });
            cbTipo.SelectedIndex = 0;

            Label lblValor = new Label { Text = "Valor (MT):", Location = new Point(30, 100), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtValor = new TextBox { Location = new Point(30, 125), Width = 320, Font = new Font("Segoe UI", 12, FontStyle.Bold) };

            Label lblDesc = new Label { Text = "Descrição / Motivo:", Location = new Point(30, 170), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtDescricao = new TextBox { Location = new Point(30, 195), Width = 320, Font = new Font("Segoe UI", 10), Multiline = true, Height = 60 };

            btnSalvar = new Button { 
                Text = "CONFIRMAR", 
                Location = new Point(30, 270), 
                Width = 320, 
                Height = 40, 
                BackColor = Color.FromArgb(104, 193, 138), // Odoo Green
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.Click += BtnSalvar_Click;

            this.Controls.Add(lblTipo); this.Controls.Add(cbTipo);
            this.Controls.Add(lblValor); this.Controls.Add(txtValor);
            this.Controls.Add(lblDesc); this.Controls.Add(txtDescricao);
            this.Controls.Add(btnSalvar);
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            if (!double.TryParse(txtValor.Text.Replace(".", ","), out double valor) || valor <= 0)
            {
                MessageBox.Show("Informe um valor valido.");
                return;
            }

            if (string.IsNullOrEmpty(txtDescricao.Text))
            {
                MessageBox.Show("Informe a descricao do movimento.");
                return;
            }

            try {
                if (cbTipo.SelectedIndex == 0) // Suprimento
                    _caixaService.RegistrarSuprimento(_caixaId, valor, txtDescricao.Text);
                else // Sangria
                    _caixaService.RegistrarSangria(_caixaId, valor, txtDescricao.Text);

                MessageBox.Show("Movimentacao registrada com sucesso!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            } catch (Exception ex) {
                MessageBox.Show("Erro ao registrar movimento: " + ex.Message);
            }
        }
    }
}
