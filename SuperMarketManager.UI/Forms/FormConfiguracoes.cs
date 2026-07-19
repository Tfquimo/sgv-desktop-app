using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using SuperMarketManager.Application.Services;
using SuperMarketManager.Domain.Entities;

namespace SuperMarketManager.UI.Forms
{
    public class FormConfiguracoes : Form
    {
        private readonly EmpresaService _empresaService;
        private readonly ConfiguracaoService _configuracaoService;
        private Empresa? _empresaAtual;

        // UI Controls
        private ComboBox cmbFiliais = null!;
        private TabControl tabControl = null!;
        
        // Tab Básica
        private TextBox txtNome = null!;
        private TextBox txtNomeComercial = null!;
        private TextBox txtSlogan = null!;
        private PictureBox picLogo = null!;
        private Button btnUploadLogo = null!;
        private Button btnRemoverLogo = null!;

        // Tab Fiscal & Endereço
        private TextBox txtNUIT = null!;
        private TextBox txtRegistroComercial = null!;
        private TextBox txtRegimeFiscal = null!;
        private NumericUpDown numIVA = null!;
        private TextBox txtAvenidaRua = null!;
        private TextBox txtNumero = null!;
        private TextBox txtBairro = null!;
        private TextBox txtCidade = null!;
        private TextBox txtProvincia = null!;

        // Tab Contatos
        private TextBox txtTelefonePrincipal = null!;
        private TextBox txtTelefoneSecundario = null!;
        private TextBox txtWhatsApp = null!;
        private TextBox txtEmail = null!;
        private TextBox txtWebsite = null!;

        // Tab Bancária
        private TextBox txtBancoNome = null!;
        private TextBox txtBancoConta = null!;
        private TextBox txtBancoNIB = null!;
        private TextBox txtBancoSWIFT = null!;
        private TextBox txtBancoTitular = null!;

        // Tab Impressão e Mensagens
        private CheckBox chkMostrarLogo = null!;
        private CheckBox chkMostrarSlogan = null!;
        private CheckBox chkMostrarDadosBancarios = null!;
        private CheckBox chkMostrarPoliticaTroca = null!;
        private CheckBox chkMostrarAssinaturaDigital = null!;
        private TextBox txtMensagemAgradecimento = null!;
        private TextBox txtPoliticaTroca = null!;
        
        private Button btnPreviewRecibo = null!;
        private Button btnSalvar = null!;

        // Tab Nuvem
        private TextBox txtTenantId = null!;
        private CheckBox chkIsServer = null!;
        private TextBox txtWebUsername = null!;
        private TextBox txtWebPassword = null!;
        private Label lblNuvemStatus = null!;

        private bool _isLoading = false;

        public FormConfiguracoes(EmpresaService empresaService, ConfiguracaoService configuracaoService)
        {
            _empresaService = empresaService;
            _configuracaoService = configuracaoService;
            InitializeComp();
            CarregarFiliais();
            CarregarConfiguracaoNuvem();
        }

        private void InitializeComp()
        {
            this.Text = "Configurações da Empresa";
            this.BackColor = Color.FromArgb(240, 238, 238);
            this.Size = new Size(900, 750);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;

            // Header
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.Transparent, Padding = new Padding(20, 15, 0, 0) };
            Label lblTitulo = new Label {
                Text = "    ⚙️  CONFIGURAÇÕES",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.Black,
                AutoSize = true,
                Dock = DockStyle.Left,
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlTop.Controls.Add(lblTitulo);

            // Filial Selector
            Panel pnlSelector = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.Transparent, Padding = new Padding(20, 10, 20, 10) };
            Label lblFilial = new Label { Text = "Selecionar Filial:", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true };
            cmbFiliais = new ComboBox { Location = new Point(150, 12), Width = 300, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFiliais.SelectedIndexChanged += CmbFiliais_SelectedIndexChanged;
            pnlSelector.Controls.Add(lblFilial);
            pnlSelector.Controls.Add(cmbFiliais);

            Button btnNovaFilial = new Button { Text = "➕ Nova Filial", Location = new Point(460, 10), Width = 100, Height = 30, BackColor = Color.FromArgb(59, 130, 246), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnNovaFilial.FlatAppearance.BorderSize = 0;
            btnNovaFilial.Click += BtnNovaFilial_Click;
            pnlSelector.Controls.Add(btnNovaFilial);

            // Tabs
            tabControl = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10), Padding = new Point(10, 5) };

            TabPage tabBasica = new TabPage("Informações Básicas");
            TabPage tabFiscal = new TabPage("Fiscal & Endereço");
            TabPage tabContatos = new TabPage("Contatos");
            TabPage tabBanco = new TabPage("Dados Bancários");
            TabPage tabImpressao = new TabPage("Impressão & Mensagens");
            TabPage tabNuvem = new TabPage("☁️ Nuvem & Rede");

            tabControl.TabPages.Add(tabBasica);
            tabControl.TabPages.Add(tabFiscal);
            tabControl.TabPages.Add(tabContatos);
            tabControl.TabPages.Add(tabBanco);
            tabControl.TabPages.Add(tabImpressao);
            tabControl.TabPages.Add(tabNuvem);

            BuildTabBasica(tabBasica);
            BuildTabFiscal(tabFiscal);
            BuildTabContatos(tabContatos);
            BuildTabBanco(tabBanco);
            BuildTabImpressao(tabImpressao);
            BuildTabNuvem(tabNuvem);

            // Footer / Salvar
            Panel pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 60, BackColor = Color.White, Padding = new Padding(0, 10, 20, 10) };
            btnSalvar = new Button { Text = "💾 GRAVAR CONFIGURAÇÕES", Dock = DockStyle.Right, Width = 250, BackColor = Color.FromArgb(59, 130, 246), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.Click += BtnSalvar_Click;
            pnlFooter.Controls.Add(btnSalvar);

            this.Controls.Add(tabControl);
            this.Controls.Add(pnlFooter);
            this.Controls.Add(pnlSelector);
            this.Controls.Add(pnlTop);

            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };
        }

        private void BuildTabBasica(TabPage tab)
        {
            tab.BackColor = Color.White;
            int y = 20;
            txtNome = CriarCampoTexto(tab, "Nome da Empresa *:", y, 400); y += 60;
            txtNomeComercial = CriarCampoTexto(tab, "Nome Comercial / Fantasia:", y, 400); y += 60;
            txtSlogan = CriarCampoTexto(tab, "Slogan:", y, 400); y += 60;

            Label lblLogo = new Label { Text = "Logotipo:", Location = new Point(480, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold), AutoSize = true };
            picLogo = new PictureBox { Location = new Point(480, 40), Size = new Size(150, 150), BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(248, 248, 248) };
            
            btnUploadLogo = new Button { Text = "Escolher Imagem", Location = new Point(480, 200), Width = 150, Height = 30, BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnUploadLogo.Click += BtnUploadLogo_Click;

            btnRemoverLogo = new Button { Text = "Remover", Location = new Point(480, 235), Width = 150, Height = 30, BackColor = Color.FromArgb(239, 68, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnRemoverLogo.Click += BtnRemoverLogo_Click;

            tab.Controls.Add(lblLogo);
            tab.Controls.Add(picLogo);
            tab.Controls.Add(btnUploadLogo);
            tab.Controls.Add(btnRemoverLogo);
        }

        private void BuildTabFiscal(TabPage tab)
        {
            tab.BackColor = Color.White;
            int y = 20;
            txtNUIT = CriarCampoTexto(tab, "NUIT *:", y, 200);
            txtRegistroComercial = CriarCampoTexto(tab, "Reg. Comercial:", y, 200, 240); y += 60;
            
            txtRegimeFiscal = CriarCampoTexto(tab, "Regime Fiscal:", y, 200);
            
            Label lblIva = new Label { Text = "IVA (%):", Location = new Point(240, y), Font = new Font("Segoe UI", 9, FontStyle.Bold), AutoSize = true };
            numIVA = new NumericUpDown { Location = new Point(240, y + 20), Width = 100, Font = new Font("Segoe UI", 10), DecimalPlaces = 1, Maximum = 100 };
            tab.Controls.Add(lblIva);
            tab.Controls.Add(numIVA);
            
            y += 80;
            Label lblEnd = new Label { Text = "Endereço Físico", Location = new Point(20, y), Font = new Font("Segoe UI", 12, FontStyle.Bold), AutoSize = true };
            tab.Controls.Add(lblEnd); y += 30;

            txtAvenidaRua = CriarCampoTexto(tab, "Avenida/Rua:", y, 300);
            txtNumero = CriarCampoTexto(tab, "Número:", y, 100, 340); y += 60;
            txtBairro = CriarCampoTexto(tab, "Bairro:", y, 200);
            txtCidade = CriarCampoTexto(tab, "Cidade:", y, 200, 240); y += 60;
            txtProvincia = CriarCampoTexto(tab, "Província:", y, 200);
        }

        private void BuildTabContatos(TabPage tab)
        {
            tab.BackColor = Color.White;
            int y = 20;
            txtTelefonePrincipal = CriarCampoTexto(tab, "Telefone Principal *:", y, 200);
            txtTelefoneSecundario = CriarCampoTexto(tab, "Telefone Secundário:", y, 200, 240); y += 60;
            txtWhatsApp = CriarCampoTexto(tab, "WhatsApp:", y, 200); y += 60;
            txtEmail = CriarCampoTexto(tab, "E-mail:", y, 300); y += 60;
            txtWebsite = CriarCampoTexto(tab, "Website:", y, 300);
        }

        private void BuildTabBanco(TabPage tab)
        {
            tab.BackColor = Color.White;
            int y = 20;
            txtBancoNome = CriarCampoTexto(tab, "Nome do Banco:", y, 300); y += 60;
            txtBancoConta = CriarCampoTexto(tab, "Número da Conta:", y, 300); y += 60;
            txtBancoNIB = CriarCampoTexto(tab, "NIB/IBAN:", y, 300); y += 60;
            txtBancoSWIFT = CriarCampoTexto(tab, "SWIFT/BIC:", y, 300); y += 60;
            txtBancoTitular = CriarCampoTexto(tab, "Titular da Conta:", y, 300);
        }

        private void BuildTabImpressao(TabPage tab)
        {
            tab.BackColor = Color.White;
            int y = 20;

            Label lblVisual = new Label { Text = "Opções de Exibição nos Recibos/Faturas", Location = new Point(20, y), Font = new Font("Segoe UI", 11, FontStyle.Bold), AutoSize = true };
            tab.Controls.Add(lblVisual); y += 30;

            chkMostrarLogo = CriarCheckBox(tab, "Mostrar Logotipo", y); 
            chkMostrarSlogan = CriarCheckBox(tab, "Mostrar Slogan", y, 200); 
            chkMostrarAssinaturaDigital = CriarCheckBox(tab, "Mostrar Assinatura Digital Hash", y, 400); y += 35;
            
            chkMostrarDadosBancarios = CriarCheckBox(tab, "Mostrar Dados Bancários", y); 
            chkMostrarPoliticaTroca = CriarCheckBox(tab, "Mostrar Política de Troca", y, 200); y += 50;

            txtMensagemAgradecimento = CriarCampoTexto(tab, "Mensagem de Agradecimento:", y, 400); y += 60;
            txtPoliticaTroca = CriarCampoTexto(tab, "Política de Trocas e Devoluções:", y, 400); 
            txtPoliticaTroca.Multiline = true;
            txtPoliticaTroca.Height = 60;
            y += 80;

            btnPreviewRecibo = new Button { Text = "👁️  PRÉ-VISUALIZAR RECIBO", Location = new Point(20, y), Width = 250, Height = 40, BackColor = Color.FromArgb(104, 193, 138), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
            btnPreviewRecibo.FlatAppearance.BorderSize = 0;
            btnPreviewRecibo.Click += BtnPreviewRecibo_Click;
            tab.Controls.Add(btnPreviewRecibo);
        }

        private void BuildTabNuvem(TabPage tab)
        {
            tab.BackColor = Color.White;
            int y = 20;

            // --- Secção: Este Computador ---
            Label lblSecPC = new Label { Text = "Este Computador", Location = new Point(20, y), Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(45, 45, 45), AutoSize = true };
            tab.Controls.Add(lblSecPC); y += 35;

            chkIsServer = new CheckBox {
                Text = "Este PC é o Servidor Principal da Loja (faz sync com a nuvem)",
                Location = new Point(20, y),
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Cursor = Cursors.Hand
            };
            tab.Controls.Add(chkIsServer); y += 50;

            // Info box
            Panel pnlInfo = new Panel { Location = new Point(20, y), Size = new Size(600, 55), BackColor = Color.FromArgb(239, 246, 255), BorderStyle = BorderStyle.FixedSingle };
            Label lblInfo = new Label {
                Text = "ℹ️  Apenas 1 PC por loja deve ser o Servidor.\nOs outros PCs ligam-se a ele via rede local e NÃO precisam de internet.",
                Location = new Point(10, 8), Size = new Size(580, 40),
                Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(30, 64, 175)
            };
            pnlInfo.Controls.Add(lblInfo);
            tab.Controls.Add(pnlInfo); y += 75;

            // --- Secção: Identificação da Loja na Nuvem ---
            Label lblSecNuvem = new Label { Text = "Identificação na Nuvem (Tenant)", Location = new Point(20, y), Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(45, 45, 45), AutoSize = true };
            tab.Controls.Add(lblSecNuvem); y += 35;

            Label lblTenant = new Label { Text = "ID da Loja (TenantId) *:", Location = new Point(20, y), Font = new Font("Segoe UI", 9, FontStyle.Bold), AutoSize = true };
            tab.Controls.Add(lblTenant);
            txtTenantId = new TextBox { Location = new Point(20, y + 20), Width = 350, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            txtTenantId.PlaceholderText = "Ex: LOJA_ABC_01";
            tab.Controls.Add(txtTenantId);

            Button btnGerarId = new Button {
                Text = "🎲 Gerar Novo ID",
                Location = new Point(380, y + 18), Width = 130, Height = 28,
                BackColor = Color.FromArgb(107, 114, 128), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9)
            };
            btnGerarId.FlatAppearance.BorderSize = 0;
            btnGerarId.Click += (s, e) => {
                string novoId = "LOJA_" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
                txtTenantId.Text = novoId;
            };
            tab.Controls.Add(btnGerarId); y += 70;

            // --- Secção: Credenciais do Painel Web ---
            Label lblSecWeb = new Label { Text = "Credenciais do Painel Web (Móvel)", Location = new Point(20, y), Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(45, 45, 45), AutoSize = true };
            tab.Controls.Add(lblSecWeb); y += 35;

            Label lblWebUser = new Label { Text = "Utilizador do Painel Web:", Location = new Point(20, y), Font = new Font("Segoe UI", 9, FontStyle.Bold), AutoSize = true };
            tab.Controls.Add(lblWebUser);
            txtWebUsername = new TextBox { Location = new Point(20, y + 20), Width = 250, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            tab.Controls.Add(txtWebUsername);

            Label lblWebPass = new Label { Text = "Senha do Painel Web:", Location = new Point(290, y), Font = new Font("Segoe UI", 9, FontStyle.Bold), AutoSize = true };
            tab.Controls.Add(lblWebPass);
            txtWebPassword = new TextBox { Location = new Point(290, y + 20), Width = 200, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle, PasswordChar = '●' };
            tab.Controls.Add(txtWebPassword); y += 70;

            Button btnSalvarNuvem = new Button {
                Text = "☁️  GUARDAR E ENVIAR PARA A NUVEM",
                Location = new Point(20, y), Width = 300, Height = 40,
                BackColor = Color.FromArgb(104, 193, 138), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnSalvarNuvem.FlatAppearance.BorderSize = 0;
            btnSalvarNuvem.Click += BtnSalvarNuvem_Click;
            tab.Controls.Add(btnSalvarNuvem);

            lblNuvemStatus = new Label {
                Location = new Point(20, y + 50), Size = new Size(580, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray
            };
            tab.Controls.Add(lblNuvemStatus);
        }

        private TextBox CriarCampoTexto(TabPage tab, string label, int y, int width, int x = 20)
        {
            Label lbl = new Label { Text = label, Location = new Point(x, y), Font = new Font("Segoe UI", 9, FontStyle.Bold), AutoSize = true };
            TextBox txt = new TextBox { Location = new Point(x, y + 20), Width = width, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            tab.Controls.Add(lbl);
            tab.Controls.Add(txt);
            return txt;
        }

        private CheckBox CriarCheckBox(TabPage tab, string label, int y, int x = 20)
        {
            CheckBox chk = new CheckBox { Text = label, Location = new Point(x, y), Font = new Font("Segoe UI", 10), AutoSize = true };
            tab.Controls.Add(chk);
            return chk;
        }

        private void CarregarFiliais()
        {
            _isLoading = true;
            var filiais = _empresaService.ObterTodas().ToList();
            if (filiais.Count == 0)
            {
                var matriz = _empresaService.ObterMatriz();
                if (matriz != null) filiais.Add(matriz);
            }

            if (filiais.Count > 0)
            {
                cmbFiliais.DataSource = filiais;
                cmbFiliais.DisplayMember = "Nome";
                cmbFiliais.ValueMember = "Id";
            }
            _isLoading = false;

            if (filiais.Count > 0)
                CmbFiliais_SelectedIndexChanged(null, null);
        }

        private void CarregarConfiguracaoNuvem()
        {
            chkIsServer.Checked = _configuracaoService.ObterValor("IsServer") == "1";
            txtTenantId.Text = _configuracaoService.ObterValor("TenantId") ?? "";
            txtWebUsername.Text = _configuracaoService.ObterValor("Web_Username") ?? "";
            txtWebPassword.Text = _configuracaoService.ObterValor("Web_Password") ?? "";
        }

        private void CmbFiliais_SelectedIndexChanged(object? sender, EventArgs? e)
        {
            if (_isLoading || cmbFiliais.SelectedItem == null) return;
            var selectedId = (int)cmbFiliais.SelectedValue!;
            _empresaAtual = _empresaService.ObterPorId(selectedId);
            if (_empresaAtual != null) PreencherFormulario();
        }

        private void PreencherFormulario()
        {
            if (_empresaAtual == null) return;

            _isLoading = true;

            txtNome.Text = _empresaAtual.Nome;
            txtNomeComercial.Text = _empresaAtual.NomeComercial;
            txtSlogan.Text = _empresaAtual.Slogan;
            txtNUIT.Text = _empresaAtual.NUIT;
            txtRegistroComercial.Text = _empresaAtual.RegistroComercial;
            txtRegimeFiscal.Text = _empresaAtual.RegimeFiscal;
            numIVA.Value = _empresaAtual.PercentagemIVA;
            txtAvenidaRua.Text = _empresaAtual.AvenidaRua;
            txtNumero.Text = _empresaAtual.Numero;
            txtBairro.Text = _empresaAtual.Bairro;
            txtCidade.Text = _empresaAtual.Cidade;
            txtProvincia.Text = _empresaAtual.Provincia;

            txtTelefonePrincipal.Text = _empresaAtual.TelefonePrincipal;
            txtTelefoneSecundario.Text = _empresaAtual.TelefoneSecundario;
            txtWhatsApp.Text = _empresaAtual.WhatsApp;
            txtEmail.Text = _empresaAtual.Email;
            txtWebsite.Text = _empresaAtual.Website;

            txtBancoNome.Text = _empresaAtual.BancoNome;
            txtBancoConta.Text = _empresaAtual.BancoConta;
            txtBancoNIB.Text = _empresaAtual.BancoNIB;
            txtBancoSWIFT.Text = _empresaAtual.BancoSWIFT;
            txtBancoTitular.Text = _empresaAtual.BancoTitular;

            chkMostrarLogo.Checked = _empresaAtual.MostrarLogo;
            chkMostrarSlogan.Checked = _empresaAtual.MostrarSlogan;
            chkMostrarDadosBancarios.Checked = _empresaAtual.MostrarDadosBancarios;
            chkMostrarPoliticaTroca.Checked = _empresaAtual.MostrarPoliticaTroca;
            chkMostrarAssinaturaDigital.Checked = _empresaAtual.MostrarAssinaturaDigital;

            txtMensagemAgradecimento.Text = _empresaAtual.MensagemAgradecimento;
            txtPoliticaTroca.Text = _empresaAtual.PoliticaTroca;

            AtualizarLogoPreview();

            _isLoading = false;
        }

        private void AtualizarLogoPreview()
        {
            if (_empresaAtual == null) return;
            picLogo.Image = null;
            if (!string.IsNullOrEmpty(_empresaAtual.LogoImagePath))
            {
                try {
                    byte[] bytes = Convert.FromBase64String(_empresaAtual.LogoImagePath);
                    using (var ms = new MemoryStream(bytes))
                        picLogo.Image = Image.FromStream(ms);
                } catch { }
            }
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            if (_empresaAtual == null) return;

            try
            {
                _empresaAtual.Nome = txtNome.Text.Trim();
                _empresaAtual.NomeComercial = txtNomeComercial.Text.Trim();
                _empresaAtual.Slogan = txtSlogan.Text.Trim();
                _empresaAtual.NUIT = txtNUIT.Text.Trim();
                _empresaAtual.RegistroComercial = txtRegistroComercial.Text.Trim();
                _empresaAtual.RegimeFiscal = txtRegimeFiscal.Text.Trim();
                _empresaAtual.PercentagemIVA = numIVA.Value;
                
                _empresaAtual.AvenidaRua = txtAvenidaRua.Text.Trim();
                _empresaAtual.Numero = txtNumero.Text.Trim();
                _empresaAtual.Bairro = txtBairro.Text.Trim();
                _empresaAtual.Cidade = txtCidade.Text.Trim();
                _empresaAtual.Provincia = txtProvincia.Text.Trim();

                _empresaAtual.TelefonePrincipal = txtTelefonePrincipal.Text.Trim();
                _empresaAtual.TelefoneSecundario = txtTelefoneSecundario.Text.Trim();
                _empresaAtual.WhatsApp = txtWhatsApp.Text.Trim();
                _empresaAtual.Email = txtEmail.Text.Trim();
                _empresaAtual.Website = txtWebsite.Text.Trim();

                _empresaAtual.BancoNome = txtBancoNome.Text.Trim();
                _empresaAtual.BancoConta = txtBancoConta.Text.Trim();
                _empresaAtual.BancoNIB = txtBancoNIB.Text.Trim();
                _empresaAtual.BancoSWIFT = txtBancoSWIFT.Text.Trim();
                _empresaAtual.BancoTitular = txtBancoTitular.Text.Trim();

                _empresaAtual.MostrarLogo = chkMostrarLogo.Checked;
                _empresaAtual.MostrarSlogan = chkMostrarSlogan.Checked;
                _empresaAtual.MostrarDadosBancarios = chkMostrarDadosBancarios.Checked;
                _empresaAtual.MostrarPoliticaTroca = chkMostrarPoliticaTroca.Checked;
                _empresaAtual.MostrarAssinaturaDigital = chkMostrarAssinaturaDigital.Checked;

                _empresaAtual.MensagemAgradecimento = txtMensagemAgradecimento.Text.Trim();
                _empresaAtual.PoliticaTroca = txtPoliticaTroca.Text.Trim();

                _empresaService.Salvar(_empresaAtual);
                MessageBox.Show("Configurações guardadas com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Mostra erro caso o nome esteja vazio
                if (ex is ArgumentException) {
                    MessageBox.Show(ex.Message, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                } else {
                    MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnNovaFilial_Click(object? sender, EventArgs e)
        {
            var nova = new Empresa { Nome = "Nova Filial", IsMatriz = false };
            _empresaService.Salvar(nova);
            CarregarFiliais();
            cmbFiliais.SelectedValue = nova.Id;
        }

        private async void BtnSalvarNuvem_Click(object? sender, EventArgs e)
        {
            string tenantId = txtTenantId.Text.Trim();
            string isServer = chkIsServer.Checked ? "1" : "0";
            string webUser = txtWebUsername.Text.Trim();
            string webPass = txtWebPassword.Text.Trim();

            if (string.IsNullOrEmpty(tenantId))
            {
                MessageBox.Show("O ID da Loja (TenantId) não pode estar vazio.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Guarda localmente
            _configuracaoService.SalvarValor("IsServer", isServer);
            _configuracaoService.SalvarValor("TenantId", tenantId);
            _configuracaoService.SalvarValor("Web_Username", webUser);
            _configuracaoService.SalvarValor("Web_Password", webPass);

            lblNuvemStatus.ForeColor = Color.Gray;
            lblNuvemStatus.Text = "A enviar credenciais para a nuvem...";

            // Envia para o Supabase (cria/actualiza loja e utilizador web)
            if (!string.IsNullOrEmpty(webUser) && !string.IsNullOrEmpty(webPass))
            {
                bool ok = await EnviarCredenciaisParaSupabase(tenantId, webUser, webPass);
                if (ok)
                {
                    lblNuvemStatus.ForeColor = Color.FromArgb(34, 197, 94);
                    lblNuvemStatus.Text = "✅ Configurações guardadas e enviadas para a nuvem com sucesso!";
                }
                else
                {
                    lblNuvemStatus.ForeColor = Color.FromArgb(239, 68, 68);
                    lblNuvemStatus.Text = "⚠️ Guardado localmente. Falhou o envio para a nuvem (verifique a internet).";
                }
            }
            else
            {
                lblNuvemStatus.ForeColor = Color.FromArgb(59, 130, 246);
                lblNuvemStatus.Text = "✅ Configurações locais guardadas. (Defina utilizador/senha para enviar ao painel web.)";
            }
        }

        private async Task<bool> EnviarCredenciaisParaSupabase(string tenantId, string username, string senha)
        {
            try
            {
                // Lê as credenciais do Supabase das configurações
                string supabaseUrl = "https://pivztghgpuqjydrgpogj.supabase.co";
                string supabaseKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InBpdnp0Z2hncHVxanlkcmdwb2dqIiwicm9sZSI6ImFub24iLCJpYXQiOjE3ODQyMjIzMTUsImV4cCI6MjA5OTc5ODMxNX0.x0pcZ4ohQ7-p4azIlAU58MQ1_eHCNxWRVY1BHRPnbqU";
                string nomeLoja = _empresaAtual?.NomeComercial ?? _empresaAtual?.Nome ?? tenantId;

                using var http = new HttpClient();
                http.DefaultRequestHeaders.Add("apikey", supabaseKey);
                http.DefaultRequestHeaders.Add("Authorization", $"Bearer {supabaseKey}");
                http.DefaultRequestHeaders.Add("Prefer", "resolution=merge-duplicates");

                // 1. Upsert da loja
                var lojaPayload = new { tenant_id = tenantId, nome_empresa = nomeLoja };
                var lojaContent = new StringContent(JsonSerializer.Serialize(lojaPayload), Encoding.UTF8, "application/json");
                await http.PostAsync($"{supabaseUrl}/rest/v1/lojas", lojaContent);

                // 2. Upsert do utilizador web
                var userPayload = new { tenant_id = tenantId, username = username, senha_hash = senha, nome = username };
                var userContent = new StringContent(JsonSerializer.Serialize(userPayload), Encoding.UTF8, "application/json");
                var resp = await http.PostAsync($"{supabaseUrl}/rest/v1/utilizadores_web", userContent);

                return resp.IsSuccessStatusCode || resp.StatusCode == System.Net.HttpStatusCode.Conflict;
            }
            catch
            {
                return false;
            }
        }

        private void BtnUploadLogo_Click(object? sender, EventArgs e)
        {
            if (_empresaAtual == null) return;
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imagens (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try {
                        _empresaService.AtualizarLogotipo(_empresaAtual.Id, ofd.FileName);
                        _empresaAtual = _empresaService.ObterPorId(_empresaAtual.Id);
                        AtualizarLogoPreview();
                    } catch (Exception ex) {
                        MessageBox.Show("Erro ao carregar imagem: " + ex.Message);
                    }
                }
            }
        }

        private void BtnRemoverLogo_Click(object? sender, EventArgs e)
        {
            if (_empresaAtual == null) return;
            _empresaService.LimparLogotipo(_empresaAtual.Id);
            _empresaAtual = _empresaService.ObterPorId(_empresaAtual.Id);
            AtualizarLogoPreview();
        }

        private void BtnPreviewRecibo_Click(object? sender, EventArgs e)
        {
            // Criar uma venda MOCK para o preview
            var mockVenda = new Venda {
                Id = 9999,
                DataHora = DateTime.Now,
                TotalLiquido = 1500.50m,
                ValorRecebido = 2000.00m,
                Troco = 499.50m,
                FormaPagamento = "M-PESA",
                Itens = new System.Collections.Generic.List<ItemVenda> {
                    new ItemVenda { ProdutoNome = "Arroz Tio João 5kg", Quantidade = 2m, PrecoUnitario = 500m, Subtotal = 1000m },
                    new ItemVenda { ProdutoNome = "Óleo Fula 1L", Quantidade = 3m, PrecoUnitario = 166.83m, Subtotal = 500.50m }
                }
            };

            // Criar ImpressaoService apenas com o _empresaService
            var impressaoService = new SuperMarketManager.UI.Services.ImpressaoService(null!, _empresaService);
            impressaoService.PreVisualizarRecibo(mockVenda);
        }
    }
}
