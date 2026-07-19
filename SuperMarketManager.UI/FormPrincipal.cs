using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using SuperMarketManager.Domain.Interfaces;
using SuperMarketManager.Application.Services;
using SuperMarketManager.UI.Forms;
using SuperMarketManager.UI.Services;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.Infrastructure.Repositories;
using SuperMarketManager.Infrastructure.Data;

namespace SuperMarketManager.UI
{
    public class FormPrincipal : Form
    {
        private Panel pnlMenu;
        private Panel pnlConteudo;
        private Panel pnlWelcome;
        private Label lblRelogio;
        private Form currentChildForm;
        private string _activeMenuTag = "";

        // Servicos
        private readonly VendaService _vendaService;
        private readonly IProdutoRepository _produtoRepository;
        private readonly IVendaRepository _vendaRepository;
        private readonly ConfiguracaoService _configService;
        private readonly EmpresaService _empresaService;
        private readonly CaixaService _caixaService;
        private readonly DashboardService _dashboardService;
        private readonly ImpressaoService _impressaoService;
        private readonly AuthService _authService;
        private readonly EstoqueService _estoqueService;
        private readonly Usuario _loggedUser;

        private readonly ICategoriaRepository _categoriaRepository;
        private Label lblNomeEmpresa = null!;
        private PictureBox picLogoEmpresa = null!;

        public int CaixaAtivoId { get; private set; }

        public FormPrincipal(VendaService vendaService, IVendaRepository vendaRepository, IProdutoRepository produtoRepository, ConfiguracaoService configService, EmpresaService empresaService, CaixaService caixaService, Usuario loggedUser, AuthService authService, EstoqueService estoqueService, ICategoriaRepository categoriaRepository)
        {
            _vendaService = vendaService;
            _vendaRepository = vendaRepository;
            _produtoRepository = produtoRepository;
            _configService = configService;
            _empresaService = empresaService;
            _caixaService = caixaService;
            _loggedUser = loggedUser;
            _authService = authService;
            _estoqueService = estoqueService;
            _categoriaRepository = categoriaRepository;
            _dashboardService = new DashboardService(_vendaRepository, _produtoRepository);
            _impressaoService = new ImpressaoService(_vendaRepository, _empresaService);

            InitializeSGVComponents();
            ConfigurarAcessosPorPerfil();

            // Tela inicial ao exibir o form (garante que dialogs como Abrir Caixa funcionem)
            this.Shown += new EventHandler(delegate(object? s, EventArgs ev) {
                MostrarTelaInicialPorPerfil();
            });
        }

        private void InitializeSGVComponents()
        {
            this.Text = "SuperMarket Manager (SGV) - Dashboard";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(240, 238, 238); // Light theme

            try { this.Icon = Icon.ExtractAssociatedIcon(System.Windows.Forms.Application.ExecutablePath); } catch { }

            // Cabecalho
            Panel pnlHeader = new Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 60;
            pnlHeader.BackColor = Color.FromArgb(51, 51, 51);

            // Logo da empresa (canto esquerdo)
            picLogoEmpresa = new PictureBox
            {
                Location = new Point(15, 8),
                Size = new Size(44, 44),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Visible = false
            };

            // Nome da empresa
            lblNomeEmpresa = new Label();
            lblNomeEmpresa.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblNomeEmpresa.ForeColor = Color.White;
            lblNomeEmpresa.Location = new Point(20, 15);
            lblNomeEmpresa.AutoSize = true;

            // Relógio
            lblRelogio = new Label();
            lblRelogio.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            lblRelogio.Font = new Font("Consolas", 14, FontStyle.Bold);
            lblRelogio.ForeColor = Color.FromArgb(16, 185, 129);
            lblRelogio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRelogio.AutoSize = true;
            lblRelogio.Location = new Point(this.Width - 380, 15);

            Button btnSairTopo = new Button();
            btnSairTopo.Text = "SAIR";
            btnSairTopo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSairTopo.Size = new Size(80, 30);
            btnSairTopo.Location = new Point(this.Width - 95, 14);
            btnSairTopo.FlatStyle = FlatStyle.Flat;
            btnSairTopo.BackColor = Color.FromArgb(220, 53, 69);
            btnSairTopo.ForeColor = Color.White;
            btnSairTopo.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnSairTopo.Cursor = Cursors.Hand;
            btnSairTopo.Click += (s, ev) => System.Windows.Forms.Application.Exit();

            System.Windows.Forms.Timer timerClock = new System.Windows.Forms.Timer();
            timerClock.Interval = 1000;
            timerClock.Tick += new EventHandler(delegate(object s, EventArgs ev) {
                lblRelogio.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            });
            timerClock.Start();

            pnlHeader.Controls.Add(picLogoEmpresa);
            pnlHeader.Controls.Add(lblNomeEmpresa);
            pnlHeader.Controls.Add(lblRelogio);
            pnlHeader.Controls.Add(btnSairTopo);

            // Carregar config da empresa
            AtualizarCabecalhoEmpresa();

            // Menu
            pnlMenu = new Panel();
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Width = 240;
            pnlMenu.AutoScroll = true;
            pnlMenu.BackColor = Color.FromArgb(45, 45, 45); // Dark Sidebar
            pnlMenu.Padding = new Padding(10);

            Button btnDash = CriarBotaoMenu(" 📊 DASHBOARD", 10, "btnDashboard");
            btnDash.Click += new EventHandler(delegate(object s, EventArgs ev) { SetMenuButtonActive("btnDashboard"); AbrirFormNoPainel(new FormDashboard(_dashboardService)); });

            Button btnPDV = CriarBotaoMenu(" 🛒 PONTO DE VENDA", 65, "btnPDV");
            btnPDV.Click += new EventHandler(delegate(object s, EventArgs ev) { SetMenuButtonActive("btnPDV"); AbrirPDVComValidacao(); });

            Button btnVendas = CriarBotaoMenu(" 🧾 VENDAS", 120, "btnVendas");
            btnVendas.Click += new EventHandler(delegate(object s, EventArgs ev) { SetMenuButtonActive("btnVendas"); AbrirFormNoPainel(new FormRelatorios(_vendaRepository)); });

            Button btnProdutos = CriarBotaoMenu(" 📦 PRODUTOS", 175, "btnProdutos");
            btnProdutos.Click += new EventHandler(delegate(object s, EventArgs ev) { SetMenuButtonActive("btnProdutos"); AbrirFormNoPainel(new FormCadastroProduto(_produtoRepository, _categoriaRepository)); });

            Button btnCategorias = CriarBotaoMenu(" 🏷️ CATEGORIAS", 230, "btnCategorias");
            btnCategorias.Click += new EventHandler(delegate(object s, EventArgs ev) { SetMenuButtonActive("btnCategorias"); AbrirFormNoPainel(new FormCategorias(_categoriaRepository)); });

            Button btnStock = CriarBotaoMenu(" 📊 CONTROLO ESTOQUE", 285, "btnStock");
            btnStock.Click += new EventHandler(delegate(object s, EventArgs ev) { SetMenuButtonActive("btnStock"); AbrirFormNoPainel(new FormStock(_produtoRepository)); });

            Button btnEntrada = CriarBotaoMenu(" 🚚 ENTRADA ESTOQUE", 340, "btnEntradaEstoque");
            btnEntrada.Click += new EventHandler(delegate(object s, EventArgs ev) { SetMenuButtonActive("btnEntradaEstoque"); AbrirFormNoPainel(new FormEntradaEstoque(_estoqueService, _produtoRepository, _loggedUser)); });

            Button btnEquipa = CriarBotaoMenu(" 👥 FUNCIONARIOS", 395, "btnEquipa");
            btnEquipa.Click += new EventHandler(delegate(object s, EventArgs ev) { SetMenuButtonActive("btnEquipa"); AbrirFormNoPainel(new FormCadastroUsuario(_authService, _loggedUser)); });

            Button btnRelat = CriarBotaoMenu(" 📈 RELATORIOS", 450, "btnRelatorios");
            btnRelat.Click += new EventHandler(delegate(object s, EventArgs ev) { SetMenuButtonActive("btnRelatorios"); AbrirFormNoPainel(new FormRelatorios(_vendaRepository)); });

            Button btnCaixa = CriarBotaoMenu(" 🏁 FECHAR CAIXA", 505, "btnFecharCaixa");
            btnCaixa.Click += new EventHandler(delegate(object s, EventArgs ev) { SetMenuButtonActive("btnFecharCaixa"); AbrirFechamentoCaixa(); });

            Button btnMov = CriarBotaoMenu(" 💸 MOVIMENTAR", 560, "btnMovimento");
            btnMov.Click += new EventHandler(delegate(object s, EventArgs ev) { AbrirMovimentoCaixa(); });

            Button btnConfig = CriarBotaoMenu(" ⚙️ CONFIGURACOES", 615, "btnConfig");
            btnConfig.Click += new EventHandler(delegate(object? s, EventArgs ev) { SetMenuButtonActive("btnConfig"); AbrirFormNoPainel(new FormConfiguracoes(_empresaService, _configService)); });

            Button btnSair = CriarBotaoMenu(" 🚪 SAIR", 670, "btnSair");
            btnSair.Click += new EventHandler(delegate(object s, EventArgs ev) { System.Windows.Forms.Application.Exit(); });

            pnlMenu.Controls.Add(btnDash);
            pnlMenu.Controls.Add(btnPDV);
            pnlMenu.Controls.Add(btnVendas);
            pnlMenu.Controls.Add(btnProdutos);
            pnlMenu.Controls.Add(btnCategorias);
            pnlMenu.Controls.Add(btnStock);
            pnlMenu.Controls.Add(btnEntrada);
            pnlMenu.Controls.Add(btnEquipa);
            pnlMenu.Controls.Add(btnRelat);
            pnlMenu.Controls.Add(btnCaixa);
            pnlMenu.Controls.Add(btnMov);
            pnlMenu.Controls.Add(btnConfig);
            pnlMenu.Controls.Add(btnSair);

            // Barra de Status Inferior
            Panel pnlStatusBar = new Panel();
            pnlStatusBar.Dock = DockStyle.Bottom;
            pnlStatusBar.Height = 30;
            pnlStatusBar.BackColor = Color.FromArgb(240, 238, 238);
            pnlStatusBar.Padding = new Padding(10, 0, 10, 0);

            Label lblStatusUser = new Label();
            lblStatusUser.Text = "Utilizador: " + _loggedUser.NomeCompleto;
            lblStatusUser.Font = new Font("Segoe UI", 9);
            lblStatusUser.ForeColor = Color.DimGray;
            lblStatusUser.Dock = DockStyle.Left;
            lblStatusUser.AutoSize = true;
            lblStatusUser.TextAlign = ContentAlignment.MiddleLeft;

            Label lblStatusCaixa = new Label();
            lblStatusCaixa.Text = "● Caixa Aberto";
            lblStatusCaixa.Font = new Font("Segoe UI", 9);
            lblStatusCaixa.ForeColor = Color.FromArgb(76, 175, 80);
            lblStatusCaixa.Dock = DockStyle.Fill;
            lblStatusCaixa.TextAlign = ContentAlignment.MiddleCenter;

            Label lblStatusVersao = new Label();
            lblStatusVersao.Text = "Versão 1.0.0";
            lblStatusVersao.Font = new Font("Segoe UI", 9);
            lblStatusVersao.ForeColor = Color.DimGray;
            lblStatusVersao.Dock = DockStyle.Right;
            lblStatusVersao.AutoSize = true;
            lblStatusVersao.TextAlign = ContentAlignment.MiddleRight;

            pnlStatusBar.Controls.Add(lblStatusCaixa);
            pnlStatusBar.Controls.Add(lblStatusUser);
            pnlStatusBar.Controls.Add(lblStatusVersao);

            // Conteudo
            pnlConteudo = new Panel();
            pnlConteudo.Dock = DockStyle.Fill;
            pnlConteudo.BackColor = Color.FromArgb(240, 238, 238); // Light gray workspace

            pnlWelcome = new Panel();
            pnlWelcome.Dock = DockStyle.Fill;
            Label lblWelcome = new Label();
            lblWelcome.Text = "SGV v1.0\nSelecione uma opcao no menu lateral.";
            lblWelcome.Font = new Font("Segoe UI", 20);
            lblWelcome.ForeColor = Color.DimGray;
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            lblWelcome.Dock = DockStyle.Fill;
            pnlWelcome.Controls.Add(lblWelcome);
            pnlConteudo.Controls.Add(pnlWelcome);

            this.Controls.Add(pnlConteudo);
            this.Controls.Add(pnlMenu);
            this.Controls.Add(pnlStatusBar);
            this.Controls.Add(pnlHeader);
        }

        private Button CriarBotaoMenu(string texto, int y, string tag)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.Location = new Point(10, y);
            btn.Width = 220;
            btn.Height = 45;
            btn.FlatStyle = FlatStyle.Flat;
            btn.ForeColor = Color.White;
            btn.BackColor = Color.Transparent;
            btn.Font = new Font("Segoe UI Semibold", 10);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(15, 0, 0, 0);
            btn.Tag = tag;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(70, 70, 70); // Dark hover
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        private void SetMenuButtonActive(string tag)
        {
            _activeMenuTag = tag;
            foreach (Control ctrl in pnlMenu.Controls)
            {
                if (ctrl is Button)
                {
                    Button btn = (Button)ctrl;
                    if (btn.Tag != null && btn.Tag.ToString() == tag)
                    {
                        btn.BackColor = Color.FromArgb(104, 193, 138); // Odoo Green
                        btn.ForeColor = Color.White;
                    }
                    else
                    {
                        btn.BackColor = Color.Transparent;
                        btn.ForeColor = Color.White;
                    }
                }
            }
        }

        private void MostrarTelaInicialPorPerfil()
        {
            if (_loggedUser.PerfilId == 3)
            {
                SetMenuButtonActive("btnPDV");
                AbrirPDVComValidacao();
                return;
            }

            SetMenuButtonActive("btnDashboard");
            AbrirFormNoPainel(new FormDashboard(_dashboardService));
        }

        private void ConfigurarAcessosPorPerfil()
        {
            foreach (Control ctrl in pnlMenu.Controls)
            {
                if (ctrl is Button) {
                    Button btn = (Button)ctrl;
                    if (btn.Tag != null) {
                        string tag = btn.Tag.ToString();
                        bool show = false;
                        if (tag == "btnSair")
                        {
                            show = true;
                        }
                        else if (_loggedUser.PerfilId == 1) show = true; // Admin
                        else if (_loggedUser.PerfilId == 2) { // Gerente
                            if (tag != "btnEquipa" && tag != "btnConfig") show = true;
                        }
                        else if (_loggedUser.PerfilId == 3) { // Operador (Caixa)
                            if (tag == "btnPDV" || tag == "btnFecharCaixa" || tag == "btnMovimento") show = true;
                        }
                        btn.Visible = show;
                    }
                }
            }
        }

        public void AbrirPDVComValidacao()
        {
            var caixaAtivo = _caixaService.ObterTurnoAtivo(_loggedUser.Id);
            if (caixaAtivo == null)
            {
                using (var formAbrir = new FormAbrirCaixa(_caixaService, _loggedUser.Id))
                {
                    if (formAbrir.ShowDialog() == DialogResult.OK)
                    {
                        CaixaAtivoId = formAbrir.CaixaId;
                        AbrirFormNoPainel(new FormPDV(_vendaService, _produtoRepository, _caixaService, _vendaRepository, _impressaoService, CaixaAtivoId, _loggedUser, _categoriaRepository));
                    }
                }
            }
            else
            {
                CaixaAtivoId = caixaAtivo.Id;
                AbrirFormNoPainel(new FormPDV(_vendaService, _produtoRepository, _caixaService, _vendaRepository, _impressaoService, CaixaAtivoId, _loggedUser, _categoriaRepository));
            }
        }

        private void AbrirFechamentoCaixa()
        {
            var caixaAtivo = _caixaService.ObterTurnoAtivo(_loggedUser.Id);
            if (caixaAtivo == null) { MessageBox.Show("Caixa nao aberto!"); return; }

            using (var formFechar = new FormFechamentoCaixa(_caixaService, caixaAtivo.Id))
            {
                if (formFechar.ShowDialog() == DialogResult.OK)
                {
                    if (currentChildForm is FormPDV) currentChildForm.Close();
                    MessageBox.Show("Caixa fechado com sucesso.");
                }
            }
        }

        private void AbrirMovimentoCaixa()
        {
            var caixaAtivo = _caixaService.ObterTurnoAtivo(_loggedUser.Id);
            if (caixaAtivo == null) { MessageBox.Show("Caixa nao aberto! Abra o PDV primeiro."); return; }

            using (var formMov = new FormMovimentoCaixa(_caixaService, caixaAtivo.Id))
            {
                formMov.ShowDialog();
            }
        }

        public void AbrirFormNoPainel(Form formFilho)
        {
            if (currentChildForm != null) currentChildForm.Close();

            currentChildForm = formFilho;
            formFilho.TopLevel = false;
            formFilho.FormBorderStyle = FormBorderStyle.None;
            formFilho.Dock = DockStyle.Fill;
            pnlConteudo.Controls.Add(formFilho);
            formFilho.BringToFront();
            formFilho.Show();
            pnlWelcome.Visible = false;

            // Ao fechar o form de configurações, recarregar o nome/logo
            if (formFilho is SuperMarketManager.UI.Forms.FormConfiguracoes)
            {
                formFilho.FormClosed += new FormClosedEventHandler(delegate(object? s, FormClosedEventArgs ev) {
                    pnlWelcome.Visible = true;
                    currentChildForm = null;
                    AtualizarCabecalhoEmpresa();
                });
            }
            else
            {
                formFilho.FormClosed += new FormClosedEventHandler(delegate(object s, FormClosedEventArgs ev) {
                    pnlWelcome.Visible = true;
                    currentChildForm = null;
                });
            }
        }

        public void AtualizarCabecalhoEmpresa()
        {
            try
            {
                var empresa = _empresaService.ObterMatriz();
                string nome = string.IsNullOrEmpty(empresa.NomeComercial) ? empresa.Nome : empresa.NomeComercial;
                byte[]? logoBytes = _empresaService.ObterLogotipoBytes(empresa.Id);

                if (logoBytes != null && logoBytes.Length > 0 && empresa.MostrarLogo)
                {
                    using (var ms = new System.IO.MemoryStream(logoBytes))
                        picLogoEmpresa.Image = System.Drawing.Image.FromStream(ms);
                    picLogoEmpresa.Visible = true;
                    lblNomeEmpresa.Location = new System.Drawing.Point(70, 15);
                }
                else
                {
                    picLogoEmpresa.Visible = false;
                    lblNomeEmpresa.Location = new System.Drawing.Point(20, 15);
                }

                lblNomeEmpresa.Text = nome.ToUpper();
            }
            catch { lblNomeEmpresa.Text = "SGV"; }
        }
    }
}
