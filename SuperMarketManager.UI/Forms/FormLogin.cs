using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using SuperMarketManager.Application.Services;
using SuperMarketManager.Domain.Entities;

namespace SuperMarketManager.UI.Forms
{
    public class FormLogin : Form
    {
        private readonly AuthService _authService;
        private readonly EmpresaService _empresaService;
        private Panel pnlRoles;
        private Panel pnlLogin;
        
        private ComboBox cbUsuarios;
        private TextBox txtSenha;
        private Button btnLogar;
        private Button btnVoltar;
        private Label lblSelectedRole;
        private Label lblMessage;
        
        private int _selectedPerfilId;
        private Image? _cachedLogo;
        public Usuario UsuarioAutenticado { get; private set; }

        // Cores do sistema para o Login (Dark Mode)
        private static readonly Color BgDark = Color.FromArgb(45, 45, 45); // Cor do menu lateral
        private static readonly Color HeaderDark = Color.FromArgb(26, 35, 53);
        private static readonly Color SidebarDark = Color.FromArgb(45, 45, 45);
        private static readonly Color CardDark = Color.FromArgb(30, 41, 59);
        private static readonly Color TextLight = Color.FromArgb(235, 235, 240);
        private static readonly Color TextGray = Color.FromArgb(160, 170, 185);
        private static readonly Color GreenPrimary = Color.FromArgb(16, 185, 129);
        private static readonly Color BluePrimary = Color.FromArgb(59, 130, 246);
        private static readonly Color RedPrimary = Color.FromArgb(239, 68, 68);
        private static readonly Color OrangePrimary = Color.FromArgb(249, 115, 22);
        private static readonly Color VioletPrimary = Color.FromArgb(139, 92, 246);

        [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        public FormLogin(AuthService authService, EmpresaService empresaService)
        {
            _authService = authService;
            _empresaService = empresaService;
            CarregarLogo();
            InitializeComp();
        }

        private void CarregarLogo()
        {
            // 1) Tentar carregar do ficheiro de recursos local
            try
            {
                string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "logo_ecv.png");
                if (File.Exists(logoPath))
                {
                    // Ler bytes para evitar lock do ficheiro
                    byte[] bytes = File.ReadAllBytes(logoPath);
                    using var ms = new MemoryStream(bytes);
                    _cachedLogo = Image.FromStream(new MemoryStream(bytes));
                    return;
                }
            }
            catch { }

            // 2) Fallback: carregar do banco de dados (empresa)
            try
            {
                var empresa = _empresaService.ObterMatriz();
                byte[]? logoBytes = _empresaService.ObterLogotipoBytes(empresa.Id);
                if (logoBytes != null && logoBytes.Length > 0)
                {
                    _cachedLogo = Image.FromStream(new MemoryStream(logoBytes));
                }
            }
            catch { }
        }

        private void InitializeComp()
        {
            this.Text = "ECV - Login";
            this.Size = new Size(750, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = BgDark;
            this.DoubleBuffered = true;

            try { this.Icon = Icon.ExtractAssociatedIcon(System.Windows.Forms.Application.ExecutablePath); } catch { }

            // ========== PAINEL DE SELEÇÃO DE PERFIL ==========
            pnlRoles = new Panel { Dock = DockStyle.Fill, BackColor = BgDark, Padding = new Padding(20) };

            // Logo central grande
            PictureBox picLogoCentral = new PictureBox
            {
                Size = new Size(80, 80),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            if (_cachedLogo != null) picLogoCentral.Image = _cachedLogo;
            picLogoCentral.Location = new Point((750 - 80) / 2 - 8, 15);
            pnlRoles.Controls.Add(picLogoCentral);

            // Subtitulo (Movido para cima após remoção do título principal)
            Label lblSubtitulo = new Label
            {
                Text = "Sistema de Gestão Comercial",
                Font = new Font("Segoe UI", 11),
                ForeColor = TextGray,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(700, 25),
                Location = new Point(8, 110)
            };
            pnlRoles.Controls.Add(lblSubtitulo);

            Label lblEscolha = new Label
            {
                Text = "Escolha o perfil de acesso",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = TextGray,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(700, 25),
                Location = new Point(8, 142)
            };
            pnlRoles.Controls.Add(lblEscolha);

            // Cards de perfil (estilo Dashboard KPI Cards)
            int cardW = 200;
            int cardH = 170;
            int cardSpacing = 25;
            int totalCards = 3 * cardW + 2 * cardSpacing;
            int cardStartX = (720 - totalCards) / 2;
            int cardY = 210;

            Panel cardAdmin = CriarCardPerfil("🛡️", "ADMINISTRADOR", "Acesso total ao sistema", RedPrimary, 1);
            cardAdmin.Location = new Point(cardStartX, cardY);
            cardAdmin.Size = new Size(cardW, cardH);
            pnlRoles.Controls.Add(cardAdmin);

            Panel cardGerente = CriarCardPerfil("👤", "GERENTE", "Gerencie processos\ne equipes", BluePrimary, 2);
            cardGerente.Location = new Point(cardStartX + cardW + cardSpacing, cardY);
            cardGerente.Size = new Size(cardW, cardH);
            pnlRoles.Controls.Add(cardGerente);

            Panel cardOperador = CriarCardPerfil("🖥️", "OPERADOR CAIXA", "Operações de caixa\ne vendas", GreenPrimary, 3);
            cardOperador.Location = new Point(cardStartX + 2 * (cardW + cardSpacing), cardY);
            cardOperador.Size = new Size(cardW, cardH);
            pnlRoles.Controls.Add(cardOperador);

            // Footer
            Label lblFooter = new Label
            {
                Text = "🔒  Segurança e praticidade para o seu negócio",
                Font = new Font("Segoe UI", 9),
                ForeColor = TextGray,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(700, 25),
                Location = new Point(8, cardY + cardH + 20)
            };
            pnlRoles.Controls.Add(lblFooter);

            this.Controls.Add(pnlRoles);

            // ========== PAINEL DE LOGIN (oculto inicialmente) ==========
            pnlLogin = new Panel { Dock = DockStyle.Fill, Visible = false, BackColor = BgDark, Padding = new Padding(20) };

            // Logo pequeno no login
            PictureBox picLogoLogin = new PictureBox
            {
                Size = new Size(56, 56),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Location = new Point((750 - 56) / 2 - 8, 10)
            };
            if (_cachedLogo != null) picLogoLogin.Image = _cachedLogo;
            pnlLogin.Controls.Add(picLogoLogin);

            lblSelectedRole = new Label
            {
                Text = "PERFIL",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = TextLight,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(700, 40),
                Location = new Point(8, 72)
            };

            // Card escuro para o formulario
            Panel pnlFormCard = new Panel
            {
                Location = new Point(140, 120),
                Size = new Size(450, 300),
                BackColor = Color.Transparent,
                Padding = new Padding(30)
            };

            Label lblUsuarioLabel = new Label
            {
                Text = "UTILIZADOR",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = TextLight,
                AutoSize = true,
                Location = new Point(30, 20)
            };

            cbUsuarios = new ComboBox
            {
                Location = new Point(30, 42),
                Width = 390,
                Font = new Font("Segoe UI", 12),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = HeaderDark,
                ForeColor = TextLight,
                FlatStyle = FlatStyle.Flat
            };

            Label lblSenhaLabel = new Label
            {
                Text = "SENHA",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = TextLight,
                AutoSize = true,
                Location = new Point(30, 85)
            };

            txtSenha = new TextBox
            {
                Location = new Point(30, 107),
                Width = 390,
                Height = 35,
                Font = new Font("Segoe UI", 14),
                PasswordChar = '●',
                BackColor = HeaderDark,
                ForeColor = TextLight,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSenha.KeyDown += new KeyEventHandler(delegate(object? s, KeyEventArgs ev) { if (ev.KeyCode == Keys.Enter) btnLogar.PerformClick(); });

            btnLogar = new Button
            {
                Text = "✅  ENTRAR",
                Location = new Point(30, 165),
                Width = 390,
                Height = 50,
                BackColor = GreenPrimary,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 13, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogar.FlatAppearance.BorderSize = 0;
            btnLogar.Click += new EventHandler(BtnLogin_Click);

            btnVoltar = new Button
            {
                Text = "← VOLTAR",
                Location = new Point(30, 230),
                Width = 390,
                Height = 40,
                BackColor = Color.FromArgb(71, 85, 105),
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 10),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnVoltar.FlatAppearance.BorderSize = 0;
            btnVoltar.Click += new EventHandler(delegate(object? s, EventArgs ev)
            {
                pnlLogin.Visible = false;
                pnlRoles.Visible = true;
            });

            lblMessage = new Label
            {
                ForeColor = RedPrimary,
                Location = new Point(140, 425),
                Width = 450,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false,
                BackColor = Color.Transparent
            };

            pnlFormCard.Controls.Add(lblUsuarioLabel);
            pnlFormCard.Controls.Add(cbUsuarios);
            pnlFormCard.Controls.Add(lblSenhaLabel);
            pnlFormCard.Controls.Add(txtSenha);
            pnlFormCard.Controls.Add(btnLogar);
            pnlFormCard.Controls.Add(btnVoltar);

            pnlLogin.Controls.Add(lblSelectedRole);
            pnlLogin.Controls.Add(pnlFormCard);
            pnlLogin.Controls.Add(lblMessage);
            this.Controls.Add(pnlLogin);
        }

        // ========== CARD DE PERFIL (mesmo estilo dos KPI Cards do Dashboard) ==========
        private Panel CriarCardPerfil(string icon, string titulo, string descricao, Color accentColor, int perfilId)
        {
            Panel card = new Panel
            {
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };

            // Cantos arredondados (aplicar depois de definir Size no caller via SizeChanged)
            card.SizeChanged += (s, e) =>
            {
                if (card.Width > 0 && card.Height > 0)
                    card.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, card.Width, card.Height, 15, 15));
            };

            Label lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 30),
                ForeColor = accentColor,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(200, 55),
                Location = new Point(0, 12)
            };

            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = TextLight,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Size = new Size(200, 22),
                Location = new Point(0, 72)
            };

            Label lblDesc = new Label
            {
                Text = descricao,
                Font = new Font("Segoe UI", 8),
                ForeColor = TextGray,
                TextAlign = ContentAlignment.TopCenter,
                AutoSize = false,
                Size = new Size(180, 40),
                Location = new Point(10, 98)
            };

            // Indicador de cor na base (como os KPI Cards do Dashboard)
            Panel indicator = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 4,
                BackColor = accentColor
            };

            // Hover effect
            EventHandler mouseEnter = (s, e) => { card.BackColor = HeaderDark; };
            EventHandler mouseLeave = (s, e) => { card.BackColor = Color.Transparent; };

            card.MouseEnter += mouseEnter;
            card.MouseLeave += mouseLeave;
            lblIcon.MouseEnter += mouseEnter;
            lblIcon.MouseLeave += mouseLeave;
            lblTitulo.MouseEnter += mouseEnter;
            lblTitulo.MouseLeave += mouseLeave;
            lblDesc.MouseEnter += mouseEnter;
            lblDesc.MouseLeave += mouseLeave;

            // Click handlers
            EventHandler click = (s, e) => PrepararLogin(perfilId, titulo);
            card.Click += click;
            lblIcon.Click += click;
            lblTitulo.Click += click;
            lblDesc.Click += click;
            indicator.Click += click;

            card.Controls.Add(lblIcon);
            card.Controls.Add(lblTitulo);
            card.Controls.Add(lblDesc);
            card.Controls.Add(indicator);

            return card;
        }

        private void PrepararLogin(int id, string n)
        {
            _selectedPerfilId = id;
            lblSelectedRole.Text = n;
            lblMessage.Visible = false;
            txtSenha.Clear();

            // Cor do titulo conforme perfil
            if (id == 1) lblSelectedRole.ForeColor = RedPrimary;
            else if (id == 2) lblSelectedRole.ForeColor = BluePrimary;
            else lblSelectedRole.ForeColor = GreenPrimary;

            IEnumerable<Usuario> us = _authService.GetUsersByProfile(id).ToList();
            if (us.Count() == 0) { MessageBox.Show("Sem usuarios!"); return; }

            cbUsuarios.DataSource = us;
            cbUsuarios.DisplayMember = "NomeCompleto";
            cbUsuarios.ValueMember = "Id";

            pnlRoles.Visible = false;
            pnlLogin.Visible = true;
            txtSenha.Focus();
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            if (cbUsuarios.SelectedItem == null || string.IsNullOrEmpty(txtSenha.Text)) return;
            Usuario sel = (Usuario)cbUsuarios.SelectedItem;
            Usuario res = _authService.Authenticate(sel.Username, txtSenha.Text);
            if (res != null) {
                UsuarioAutenticado = res;
                this.DialogResult = DialogResult.OK;
                this.Close();
            } else {
                lblMessage.Text = "Senha incorreta!";
                lblMessage.Visible = true;
            }
        }
    }
}
