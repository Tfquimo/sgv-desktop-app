using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SuperMarketManager.Domain.Interfaces;
using SuperMarketManager.Application.Services;
using SuperMarketManager.Domain.Entities;
using SuperMarketManager.UI.Services;

namespace SuperMarketManager.UI.Forms
{
    public class FormPDV : Form
    {
        private readonly VendaService _vendaService;
        private readonly IProdutoRepository _produtoRepository;
        private readonly CaixaService _caixaService;
        private readonly IVendaRepository _vendaRepository;
        private readonly ImpressaoService _impressaoService;
        private readonly int _caixaAtivoId;
        private readonly Usuario _usuarioLogado;
        private readonly ICategoriaRepository _categoriaRepository;

        private TextBox txtBuscaCatalogo = null!;
        private TextBox txtRecebido = null!;

        private Label lblTroco = null!;
        private Label lblItensCount = null!;
        private DataGridView gridCart = null!;
        
        private TableLayoutPanel tlpMetodos = null!;
        private FlowLayoutPanel pnlCards = null!;
        private Label lblTotalBig = null!;
        private Label lblProdTitle = null!;
        
        private static decimal _totalAtual = 0m;
        private static decimal _descontoActual = 0m;
        private static decimal _pendingQuantity = 1m;
        private string _pendingQuantityString = "";
        
        private TextBox? _lastFocusedTextBox = null;
        private string _metodoPagamento = "DINHEIRO";
        
        private Dictionary<int, decimal> _carrinho = new Dictionary<int, decimal>();
        private Dictionary<int, string> _carrinhoNomes = new Dictionary<int, string>();
        private Dictionary<int, decimal> _carrinhoPrecos = new Dictionary<int, decimal>();

        public FormPDV(VendaService vendaService, IProdutoRepository produtoRepository, CaixaService caixaService, IVendaRepository vendaRepository, ImpressaoService impressaoService, int caixaAtivoId, Usuario usuario, ICategoriaRepository categoriaRepository)
        {
            _vendaService = vendaService;
            _produtoRepository = produtoRepository;
            _caixaService = caixaService;
            _vendaRepository = vendaRepository;
            _impressaoService = impressaoService;
            _caixaAtivoId = caixaAtivoId;
            _usuarioLogado = usuario;
            _categoriaRepository = categoriaRepository;
            
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.ForeColor = Color.Black;
            InitializeSGVPDVComponents();
            
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(FormPDV_KeyDown);
            this.KeyPress += new KeyPressEventHandler(FormPDV_KeyPress);
        }

        private void InitializeSGVPDVComponents()
        {
            this.Text = "SGV PDV";
            this.ClientSize = new Size(1366, 768);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;

            Color darkTopBar = Color.FromArgb(20, 22, 25);
            Color darkBottomBar = Color.FromArgb(25, 30, 36);
            Color brandGreen = Color.FromArgb(16, 137, 62);
            Color brandGreenDark = Color.FromArgb(27, 94, 32);
            Color lightBg = Color.FromArgb(242, 242, 242);
            Color white = Color.White;

            // ==========================================
            // BARRAS SUPERIOR E INFERIOR
            // ==========================================
            Panel pnlTopBar = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = darkTopBar };
            
            Label lblLogo = new Label { Text = "👜 PDV - NOVA VENDA", ForeColor = white, Font = new Font("Segoe UI", 16, FontStyle.Bold), Location = new Point(20, 15), AutoSize = true };
            
            // Search Bar Central
            Panel pnlSearch = new Panel { Width = 400, Height = 40, BackColor = Color.FromArgb(30, 34, 39), Location = new Point(Screen.PrimaryScreen.Bounds.Width / 2 - 200, 10), Anchor = AnchorStyles.Top };
            pnlSearch.Padding = new Padding(10);
            Label lblSearchIcon = new Label { Text = "🔍", ForeColor = Color.Gray, Dock = DockStyle.Left, Width = 30, TextAlign = ContentAlignment.MiddleCenter };
            txtBuscaCatalogo = new TextBox { Text = "Buscar produto...", ForeColor = Color.Gray, BackColor = Color.FromArgb(30, 34, 39), BorderStyle = BorderStyle.None, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 11) };
            txtBuscaCatalogo.GotFocus += (s, e) => { if (txtBuscaCatalogo.Text == "Buscar produto...") { txtBuscaCatalogo.Text = ""; txtBuscaCatalogo.ForeColor = white; } };
            txtBuscaCatalogo.LostFocus += (s, e) => { if (txtBuscaCatalogo.Text == "") { txtBuscaCatalogo.Text = "Buscar produto..."; txtBuscaCatalogo.ForeColor = Color.Gray; } };
            txtBuscaCatalogo.TextChanged += delegate { if (txtBuscaCatalogo.Text != "Buscar produto...") RefreshProductCatalogCards(txtBuscaCatalogo.Text); };
            txtBuscaCatalogo.KeyDown += (s, e) => {
                if (e.KeyCode == Keys.Enter) {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    string code = txtBuscaCatalogo.Text.Trim();
                    if (!string.IsNullOrEmpty(code) && code != "Buscar produto...") {
                        var prod = _produtoRepository.ObterTodosAtivos().FirstOrDefault(p => p.CodigoBarras == code || p.CodigoInterno == code);
                        if (prod != null) {
                            ProcessarCliqueProduto(prod);
                            txtBuscaCatalogo.Text = "";
                        }
                    }
                }
            };
            
            pnlSearch.Controls.Add(txtBuscaCatalogo);
            pnlSearch.Controls.Add(lblSearchIcon);
            
            // Right Elements
            Label lblDateTime = new Label { Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm"), ForeColor = brandGreen, Font = new Font("Segoe UI", 11, FontStyle.Bold), Anchor = AnchorStyles.Top | AnchorStyles.Right, AutoSize = true };
            lblDateTime.Location = new Point(pnlTopBar.Width - 350, 20);
            
            Label lblUser = new Label { Text = "👤 " + _usuarioLogado.NomeCompleto, ForeColor = Color.LightGray, Font = new Font("Segoe UI", 10), Anchor = AnchorStyles.Top | AnchorStyles.Right, AutoSize = true };
            lblUser.Location = new Point(pnlTopBar.Width - 180, 20);

            Button btnSair = new Button { Text = "SAIR", ForeColor = white, BackColor = Color.FromArgb(40, 44, 49), FlatStyle = FlatStyle.Flat, Anchor = AnchorStyles.Top | AnchorStyles.Right, Width = 70, Height = 35, Font = new Font("Segoe UI", 9, FontStyle.Bold), Cursor = Cursors.Hand };
            btnSair.Location = new Point(pnlTopBar.Width - 80, 12);
            btnSair.FlatAppearance.BorderSize = 0;
            btnSair.Click += (s, e) => this.Close();

            pnlTopBar.Controls.Add(lblLogo);
            pnlTopBar.Controls.Add(pnlSearch);
            pnlTopBar.Controls.Add(lblDateTime);
            pnlTopBar.Controls.Add(lblUser);
            pnlTopBar.Controls.Add(btnSair);

            this.Controls.Add(pnlTopBar);

            // ==========================================
            // LAYOUT PRINCIPAL (3 COLUNAS)
            // ==========================================
            TableLayoutPanel mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, BackColor = lightBg, Padding = new Padding(10) };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f)); // Esquerda
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f)); // Centro
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f)); // Direita

            // --- COLUNA 1: PRODUTOS ---
            Panel pnlCol1 = new Panel { Dock = DockStyle.Fill, BackColor = white, Margin = new Padding(10) };
            
            Panel pnlProdHeader = new Panel { Dock = DockStyle.Top, Height = 50 };
            lblProdTitle = new Label { Text = "🛒 PRODUTOS", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(10, 15), AutoSize = true };
            pnlProdHeader.Controls.Add(lblProdTitle);
            
            FlowLayoutPanel pnlCategories = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(10, 5, 10, 5) };
            pnlCategories.Controls.Add(CriarBotaoCategoria("TODOS", true, 0));
            var categoriasAtivas = _categoriaRepository.ObterTodasAtivas();
            foreach(var cat in categoriasAtivas)
            {
                pnlCategories.Controls.Add(CriarBotaoCategoria(cat.Nome, false, cat.Id));
            }

            var plasticoInicial = _produtoRepository.GarantirProdutoPlastico();
            Button btnAdicionarPlastico = new Button
            {
                Text = "🛍️ ADD PLÁSTICO (" + plasticoInicial.PrecoVenda.ToString("N2") + " MT)",
                Dock = DockStyle.Top,
                Height = 42,
                BackColor = Color.FromArgb(255, 248, 220),
                ForeColor = Color.FromArgb(120, 80, 0),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(10, 5, 10, 10),
                Cursor = Cursors.Hand
            };
            btnAdicionarPlastico.FlatAppearance.BorderColor = Color.FromArgb(245, 201, 84);
            btnAdicionarPlastico.Click += (s, e) => AdicionarPlasticoAoCarrinho();

            pnlCards = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = white, Padding = new Padding(10), Name = "pnlCards" };
            
            pnlCol1.Controls.Add(pnlCards);
            pnlCol1.Controls.Add(btnAdicionarPlastico);
            pnlCol1.Controls.Add(pnlCategories);
            pnlCol1.Controls.Add(pnlProdHeader);

            // --- COLUNA 2: CARRINHO ---
            Panel pnlCol2 = new Panel { Dock = DockStyle.Fill, BackColor = white, Margin = new Padding(10) };
            
            Panel pnlCartHeader = new Panel { Dock = DockStyle.Top, Height = 50 };
            Label lblCartTitle = new Label { Text = "🛒 CARRINHO", Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(10, 15), AutoSize = true };
            pnlCartHeader.Controls.Add(lblCartTitle);

            gridCart = new DataGridView {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                BackgroundColor = white,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                RowTemplate = { Height = 40 },
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeight = 40,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(230, 230, 230),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ScrollBars = ScrollBars.Vertical
            };
            gridCart.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            gridCart.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            gridCart.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            gridCart.DefaultCellStyle.BackColor = white;
            gridCart.DefaultCellStyle.ForeColor = Color.Black;
            gridCart.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            gridCart.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 245, 233);
            gridCart.DefaultCellStyle.SelectionForeColor = Color.Black;

            gridCart.Columns.Add("Id", "#"); gridCart.Columns["Id"].Visible = false;
            gridCart.Columns.Add("Index", "#"); gridCart.Columns["Index"].FillWeight = 8;
            gridCart.Columns.Add("Produto", "Descrição"); gridCart.Columns["Produto"].FillWeight = 35;
            gridCart.Columns.Add("Qtd", "Qtd"); gridCart.Columns["Qtd"].FillWeight = 8; gridCart.Columns["Qtd"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridCart.Columns.Add("PrecoUnit", "Preço Unit."); gridCart.Columns["PrecoUnit"].FillWeight = 15; gridCart.Columns["PrecoUnit"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            gridCart.Columns.Add("Total", "Total"); gridCart.Columns["Total"].FillWeight = 15; gridCart.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            
            DataGridViewButtonColumn colMinus = new DataGridViewButtonColumn();
            colMinus.Name = "Minus";
            colMinus.HeaderText = "";
            colMinus.Text = "−";
            colMinus.UseColumnTextForButtonValue = true;
            colMinus.FillWeight = 5;
            colMinus.FlatStyle = FlatStyle.Flat;
            colMinus.DefaultCellStyle.ForeColor = Color.FromArgb(200, 80, 30);
            colMinus.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            colMinus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridCart.Columns.Add(colMinus);

            DataGridViewButtonColumn colPlus = new DataGridViewButtonColumn();
            colPlus.Name = "Plus";
            colPlus.HeaderText = "";
            colPlus.Text = "+";
            colPlus.UseColumnTextForButtonValue = true;
            colPlus.FillWeight = 5;
            colPlus.FlatStyle = FlatStyle.Flat;
            colPlus.DefaultCellStyle.ForeColor = Color.FromArgb(16, 137, 62);
            colPlus.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            colPlus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridCart.Columns.Add(colPlus);

            DataGridViewButtonColumn colDel = new DataGridViewButtonColumn();
            colDel.Name = "Delete";
            colDel.HeaderText = "";
            colDel.Text = "🗑️";
            colDel.UseColumnTextForButtonValue = true;
            colDel.FillWeight = 5;
            colDel.FlatStyle = FlatStyle.Flat;
            colDel.DefaultCellStyle.ForeColor = Color.Red;
            gridCart.Columns.Add(colDel);

            gridCart.CellContentClick += GridCart_CellContentClick;

            Panel pnlCartFooter = new Panel { Dock = DockStyle.Bottom, Height = 50, Padding = new Padding(15) };
            Label lblLimpar = new Label { Text = "🗑️ LIMPAR CARRINHO", ForeColor = Color.Red, Font = new Font("Segoe UI", 9, FontStyle.Bold), Dock = DockStyle.Left, AutoSize = true, Cursor = Cursors.Hand };
            lblLimpar.Click += (s, e) => { _carrinho.Clear(); AtualizarGridETotal(); };
            lblItensCount = new Label { Text = "0 ITENS", ForeColor = brandGreen, Font = new Font("Segoe UI", 9, FontStyle.Bold), Dock = DockStyle.Right, AutoSize = true };
            pnlCartFooter.Controls.Add(lblLimpar);
            pnlCartFooter.Controls.Add(lblItensCount);

            pnlCol2.Controls.Add(gridCart);
            pnlCol2.Controls.Add(pnlCartHeader);
            pnlCol2.Controls.Add(pnlCartFooter);

            // --- COLUNA 3: CHECKOUT ---
            Panel pnlCol3 = new Panel { Dock = DockStyle.Fill, BackColor = white, Margin = new Padding(10), Padding = new Padding(20) };
            TableLayoutPanel tlpCheckout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 9 };
            
            // Heights
            tlpCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30f)); // Label TOTAL
            tlpCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60f)); // Big Green Total
            tlpCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25f)); // Label Valor Rec
            tlpCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50f)); // Input Valor Rec
            tlpCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 25f)); // Label Troco
            tlpCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50f)); // Output Troco
            tlpCheckout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f)); // Numpad (takes most space)
            tlpCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100f)); // Metodos de Pagamento
            tlpCheckout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120f)); // Botoes Finais

            // 1. Totals Top
            Label lblTotTitle = new Label { Text = "TOTAL A PAGAR", Font = new Font("Segoe UI", 11, FontStyle.Bold), Dock = DockStyle.Fill };
            lblTotalBig = new Label { Text = "0,00 MT", Font = new Font("Segoe UI", 28, FontStyle.Bold), ForeColor = brandGreen, TextAlign = ContentAlignment.TopRight, Dock = DockStyle.Fill };
            tlpCheckout.Controls.Add(lblTotTitle, 0, 0);
            tlpCheckout.Controls.Add(lblTotalBig, 0, 1);

            // 2. Valor Recebido
            Label lblValRecTitle = new Label { Text = "VALOR RECEBIDO", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = brandGreen, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft };
            
            Panel pnlValRec = new Panel { Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle };
            Label lblMT = new Label { Text = "MT", Dock = DockStyle.Right, Width = 50, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12) };
            txtRecebido = new TextBox { Text = "", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 20, FontStyle.Bold), TextAlign = HorizontalAlignment.Right, BorderStyle = BorderStyle.None };
            txtRecebido.TextChanged += (s, e) =>
            {
                string valor = txtRecebido.Text;
                if (!string.IsNullOrEmpty(valor))
                {
                    valor = new string(valor.Where(c => char.IsDigit(c) || c == ',' || c == '.').ToArray());
                    if (valor.Count(c => c == ',' || c == '.') > 1)
                    {
                        int primeiraSeparador = valor.IndexOfAny(new[] { ',', '.' });
                        string parteAntes = valor.Substring(0, primeiraSeparador + 1);
                        string parteDepois = new string(valor.Substring(primeiraSeparador + 1).Where(char.IsDigit).ToArray());
                        valor = parteAntes + parteDepois;
                    }
                    if (txtRecebido.Text != valor)
                    {
                        txtRecebido.Text = valor;
                        txtRecebido.SelectionStart = txtRecebido.Text.Length;
                    }
                }
                CalcularTroco();
            };
            txtRecebido.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.' && e.KeyChar != (char)8 && e.KeyChar != (char)127 && e.KeyChar != (char)13)
                {
                    e.Handled = true;
                }
            };
            txtRecebido.GotFocus += (s, e) => _lastFocusedTextBox = txtRecebido;
            pnlValRec.Controls.Add(txtRecebido);
            pnlValRec.Controls.Add(lblMT);
            
            tlpCheckout.Controls.Add(lblValRecTitle, 0, 2);
            tlpCheckout.Controls.Add(pnlValRec, 0, 3);

            // 3. Troco
            Label lblTrocoTitle = new Label { Text = "TROCO", Font = new Font("Segoe UI", 9, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft };
            lblTroco = new Label { Text = "0,00 MT", Font = new Font("Segoe UI", 20, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Fill };
            tlpCheckout.Controls.Add(lblTrocoTitle, 0, 4);
            tlpCheckout.Controls.Add(lblTroco, 0, 5);

            // 4. Teclado
            TableLayoutPanel np = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 4, ColumnCount = 4, Margin = new Padding(0, 10, 0, 10) };
            for (int i=0; i<4; i++) np.RowStyles.Add(new RowStyle(SizeType.Percent, 25f));
            for (int i=0; i<4; i++) np.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            void AddNpBtn(string text, int col, int row, bool isAction = false, Color? bgColor = null, Color? fgColor = null) {
                Button b = new Button { Text = text, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 16, FontStyle.Bold), BackColor = bgColor ?? white, ForeColor = fgColor ?? Color.Black, FlatStyle = FlatStyle.Flat, Margin = new Padding(3), Cursor = Cursors.Hand };
                b.FlatAppearance.BorderColor = Color.LightGray;
                if (!isAction) {
                    b.Click += (s, e) => {
                        if (_lastFocusedTextBox == txtRecebido) {
                            txtRecebido.Text += text; txtRecebido.Focus();
                        } else {
                            _pendingQuantityString += text;
                            if (decimal.TryParse(_pendingQuantityString, out decimal parsed)) {
                                _pendingQuantity = parsed;
                                lblProdTitle.Text = "🛒 PRODUTOS (x" + _pendingQuantity + ")";
                            }
                        }
                    };
                } else if (text == "⌫") {
                    b.Click += (s, e) => {
                        if (_lastFocusedTextBox == txtRecebido) {
                            if (txtRecebido.Text.Length > 0) txtRecebido.Text = txtRecebido.Text.Substring(0, txtRecebido.Text.Length - 1); txtRecebido.Focus();
                        } else {
                            if (_pendingQuantityString.Length > 0) {
                                _pendingQuantityString = _pendingQuantityString.Substring(0, _pendingQuantityString.Length - 1);
                                if (decimal.TryParse(_pendingQuantityString, out decimal parsed) && parsed > 0) {
                                    _pendingQuantity = parsed;
                                    lblProdTitle.Text = "🛒 PRODUTOS (x" + _pendingQuantity + ")";
                                } else {
                                    _pendingQuantity = 1;
                                    _pendingQuantityString = "";
                                    lblProdTitle.Text = "🛒 PRODUTOS";
                                }
                            }
                        }
                    };
                }
                np.Controls.Add(b, col, row);
            }

            AddNpBtn("7", 0, 0); AddNpBtn("8", 1, 0); AddNpBtn("9", 2, 0); AddNpBtn("⌫", 3, 0, true);
            AddNpBtn("4", 0, 1); AddNpBtn("5", 1, 1); AddNpBtn("6", 2, 1); AddNpBtn("+", 3, 1, true);
            AddNpBtn("1", 0, 2); AddNpBtn("2", 1, 2); AddNpBtn("3", 2, 2); AddNpBtn("-", 3, 2, true);
            AddNpBtn("0", 0, 3); AddNpBtn("00", 1, 3); AddNpBtn(",", 2, 3); 
            
            Button btnFinalizarNumpad = new Button { Text = "✅ FINALIZAR", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 13, FontStyle.Bold), BackColor = brandGreen, ForeColor = white, FlatStyle = FlatStyle.Flat, Margin = new Padding(3), Cursor = Cursors.Hand };
            btnFinalizarNumpad.FlatAppearance.BorderColor = Color.LightGray;
            btnFinalizarNumpad.Click += BtnFinalizar_Click;
            np.Controls.Add(btnFinalizarNumpad, 3, 3);

            tlpCheckout.Controls.Add(np, 0, 6);

            // 5. Métodos de Pagamento
            TableLayoutPanel pnlMetodos = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = new Padding(0) };
            pnlMetodos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            pnlMetodos.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            
            Label lblMetodos = new Label { Text = "MÉTODOS DE PAGAMENTO", Dock = DockStyle.Top, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = brandGreen, Padding = new Padding(0, 5, 0, 5), AutoSize = true };
            pnlMetodos.Controls.Add(lblMetodos, 0, 0);

            tlpMetodos = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0, 5, 0, 0) };
            for(int i=0; i<4; i++) tlpMetodos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            tlpMetodos.Controls.Add(CriarBotaoMetodoPagamento("DINHEIRO", "DINHEIRO", "dinheiro.png"), 0, 0);
            tlpMetodos.Controls.Add(CriarBotaoMetodoPagamento("E-MOLA", "E-MOLA", "emola_icon.png"), 1, 0);
            tlpMetodos.Controls.Add(CriarBotaoMetodoPagamento("M-PESA", "M-PESA", "mpesa_icon.png"), 2, 0);
            tlpMetodos.Controls.Add(CriarBotaoMetodoPagamento("CARTÃO", "CARTAO", "cartao_icon.png"), 3, 0);
            pnlMetodos.Controls.Add(tlpMetodos, 0, 1);
            tlpCheckout.Controls.Add(pnlMetodos, 0, 7);

            // 6. Botões Finais
            TableLayoutPanel pnlBotoesFinais = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Margin = new Padding(0, 10, 0, 0) };
            pnlBotoesFinais.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            pnlBotoesFinais.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            
            Button btnReimprimir = new Button { Text = "🖨️ REIMPRIMIR ÚLTIMO RECIBO", Dock = DockStyle.Fill, BackColor = Color.FromArgb(59, 130, 246), ForeColor = white, Font = new Font("Segoe UI", 12, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Margin = new Padding(0, 0, 0, 5), Cursor = Cursors.Hand };
            btnReimprimir.FlatAppearance.BorderSize = 0;
            btnReimprimir.Click += (s, e) => {
                var ultimaVenda = _vendaRepository.ObterUltimaVenda(_usuarioLogado.Id);
                if (ultimaVenda != null) {
                    Task.Run(() => _impressaoService.ImprimirRecibo(ultimaVenda));
                } else {
                    MessageBox.Show("Nenhuma venda encontrada para re-imprimir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            
            Button btnCancelar = new Button { Text = "❌ CANCELAR VENDA", Dock = DockStyle.Fill, BackColor = white, ForeColor = Color.Red, Font = new Font("Segoe UI", 12, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Margin = new Padding(0, 5, 0, 0), Cursor = Cursors.Hand };
            btnCancelar.FlatAppearance.BorderColor = Color.Red;
            btnCancelar.Click += (s, e) => { _carrinho.Clear(); AtualizarGridETotal(); };

            pnlBotoesFinais.Controls.Add(btnReimprimir, 0, 0);
            pnlBotoesFinais.Controls.Add(btnCancelar, 0, 1);
            tlpCheckout.Controls.Add(pnlBotoesFinais, 0, 8);

            pnlCol3.Controls.Add(tlpCheckout);

            // --- ADICIONAR AO LAYOUT ---
            mainLayout.Controls.Add(pnlCol1, 0, 0);
            mainLayout.Controls.Add(pnlCol2, 1, 0);
            mainLayout.Controls.Add(pnlCol3, 2, 0);

            this.Controls.Add(mainLayout);
            mainLayout.BringToFront();

            DestacarBotaoMetodo(0);
            RefreshProductCatalogCards();
        }

        private int _categoriaAtiva = 0;

        private Button CriarBotaoCategoria(string texto, bool ativo, int categoriaId)
        {
            Button btn = new Button {
                Text = texto,
                AutoSize = true,
                Height = 35,
                FlatStyle = FlatStyle.Flat,
                BackColor = ativo ? Color.FromArgb(16, 137, 62) : Color.White,
                ForeColor = ativo ? Color.White : Color.Gray,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(5)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => {
                _categoriaAtiva = categoriaId;
                // Destacar o botao atual
                FlowLayoutPanel parent = (FlowLayoutPanel)btn.Parent;
                foreach(Control c in parent.Controls) {
                    if (c is Button b) {
                        b.BackColor = Color.White; b.ForeColor = Color.Gray;
                    }
                }
                btn.BackColor = Color.FromArgb(16, 137, 62); btn.ForeColor = Color.White;
                RefreshProductCatalogCards(txtBuscaCatalogo.Text == "Buscar produto..." ? "" : txtBuscaCatalogo.Text);
            };
            return btn;
        }

        private Button CriarBotaoMetodoPagamento(string texto, string metodo, string? imageName = null)
        {
            Image? icone = null;
            if (!string.IsNullOrWhiteSpace(imageName))
            {
                string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", imageName);
                if (File.Exists(imagePath))
                {
                    var original = Image.FromFile(imagePath);
                    var resized = new Bitmap(24, 24);
                    using (var g = Graphics.FromImage(resized))
                    {
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        g.DrawImage(original, 0, 0, 24, 24);
                    }
                    icone = resized;
                }
            }

            Button btn = new Button {
                Text = texto,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(64, 64, 64),
                Font = new Font("Segoe UI", 7, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ImageAlign = ContentAlignment.TopCenter,
                TextImageRelation = TextImageRelation.ImageAboveText,
                Image = icone,
                Padding = new Padding(2),
                Cursor = Cursors.Hand,
                Margin = new Padding(2)
            };
            btn.FlatAppearance.BorderColor = Color.LightGray;
            btn.Click += (s, e) => {
                _metodoPagamento = metodo;
                DestacarBotaoMetodo(tlpMetodos.Controls.IndexOf(btn));
            };
            return btn;
        }

        private void DestacarBotaoMetodo(int index)
        {
            if (tlpMetodos == null) return;
            for (int i = 0; i < tlpMetodos.Controls.Count; i++)
            {
                Button b = tlpMetodos.Controls[i] as Button;
                if (b == null) continue;
                if (i == index) {
                    b.BackColor = Color.FromArgb(16, 137, 62);
                    b.ForeColor = Color.White;
                } else {
                    b.BackColor = Color.White;
                    b.ForeColor = Color.FromArgb(64, 64, 64);
                }
            }
        }

        private void RefreshProductCatalogCards(string f = "")
        {
            IEnumerable<Produto> prods = string.IsNullOrEmpty(f) ? _produtoRepository.ObterTodosAtivos() : _produtoRepository.BuscarPorNome(f);
            
            if (_categoriaAtiva > 0)
            {
                prods = prods.Where(p => p.CategoriaId == _categoriaAtiva);
            }

            if (pnlCards == null) return;
            
            pnlCards.Controls.Clear();
            foreach (var p in prods)
            {
                pnlCards.Controls.Add(CriarCardProduto(p));
            }
        }

        private Panel CriarCardProduto(Produto p)
        {
            Panel card = new Panel { Width = 150, Height = 200, BackColor = Color.White, Margin = new Padding(10), BorderStyle = BorderStyle.FixedSingle };
            card.Cursor = Cursors.Hand;
            card.Click += (s, e) => ProcessarCliqueProduto(p);

            Label lblPreco = new Label { Text = p.PrecoVenda.ToString("N2") + " MT", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(16, 137, 62), Dock = DockStyle.Bottom, TextAlign = ContentAlignment.BottomLeft, Padding = new Padding(5, 5, 5, 10), Height = 35 };
            Label lblNome = new Label { Text = p.Nome, Font = new Font("Segoe UI", 9), ForeColor = Color.Black, Dock = DockStyle.Bottom, TextAlign = ContentAlignment.BottomLeft, Padding = new Padding(5, 0, 5, 5), Height = 35 };
            
            PictureBox pic = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Padding = new Padding(10) };
            if (p.ImagemData != null && p.ImagemData.Length > 0)
            {
                using (var ms = new System.IO.MemoryStream(p.ImagemData)) {
                    pic.Image = Image.FromStream(ms);
                }
            }
            pic.Click += (s, e) => ProcessarCliqueProduto(p);
            lblNome.Click += (s, e) => ProcessarCliqueProduto(p);
            lblPreco.Click += (s, e) => ProcessarCliqueProduto(p);

            card.Controls.Add(pic);
            card.Controls.Add(lblNome);
            card.Controls.Add(lblPreco);
            return card;
        }

        private void AdicionarPlasticoAoCarrinho()
        {
            try
            {
                var plastico = _produtoRepository.GarantirProdutoPlastico();
                AdicionarProdutoItem(plastico, 1);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível adicionar o plástico: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProcessarCliqueProduto(Produto p)
        {
            decimal qtd = _pendingQuantity;

            AdicionarProdutoItem(p, qtd);
            _pendingQuantity = 1;
            _pendingQuantityString = "";
            lblProdTitle.Text = "🛒 PRODUTOS";
        }

        private void AdicionarProdutoItem(Produto p, decimal qtd)
        {
            if (_carrinho.ContainsKey(p.Id)) _carrinho[p.Id] += qtd;
            else {
                _carrinho[p.Id] = qtd;
                _carrinhoNomes[p.Id] = p.Nome;
                _carrinhoPrecos[p.Id] = p.PrecoVenda;
            }
            AtualizarGridETotal();
        }

        private void AtualizarGridETotal()
        {
            gridCart.Rows.Clear();
            _totalAtual = 0;
            int idx = 1;
            foreach (var kvp in _carrinho) {
                int pId = kvp.Key;
                decimal qtd = kvp.Value;
                string nome = _carrinhoNomes[pId];
                decimal pu = _carrinhoPrecos[pId];
                decimal sub = pu * qtd;
                
                gridCart.Rows.Add(pId, idx++, nome, qtd.ToString("F0"), pu.ToString("N2"), sub.ToString("N2"));
                _totalAtual += sub;
            }

            decimal finalTotal = _totalAtual - _descontoActual;
            lblTotalBig.Text = finalTotal.ToString("N2") + " MT";
            lblItensCount.Text = _carrinho.Values.Sum().ToString("F0") + " ITENS";
            CalcularTroco();
        }

        private void GridCart_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            
            string colName = gridCart.Columns[e.ColumnIndex].Name;
            int id = Convert.ToInt32(gridCart.Rows[e.RowIndex].Cells["Id"].Value);

            if (colName == "Delete") {
                _carrinho.Remove(id);
                _carrinhoNomes.Remove(id);
                _carrinhoPrecos.Remove(id);
                AtualizarGridETotal();
            }
            else if (colName == "Minus") {
                if (_carrinho.ContainsKey(id)) {
                    _carrinho[id] -= 1;
                    if (_carrinho[id] <= 0) {
                        _carrinho.Remove(id);
                        _carrinhoNomes.Remove(id);
                        _carrinhoPrecos.Remove(id);
                    }
                    AtualizarGridETotal();
                }
            }
            else if (colName == "Plus") {
                if (_carrinho.ContainsKey(id)) {
                    _carrinho[id] += 1;
                    AtualizarGridETotal();
                }
            }
        }

        private void CalcularTroco()
        {
            if (txtRecebido == null) return;
            decimal rec;
            if (decimal.TryParse(txtRecebido.Text.Replace(".", ","), out rec)) {
                decimal t = rec - (_totalAtual - _descontoActual);
                lblTroco.Text = (t > 0 ? t : 0).ToString("N2") + " MT";
            } else {
                lblTroco.Text = "0,00 MT";
            }
        }

        private void BtnFinalizar_Click(object? sender, EventArgs e)
        {
            if (_carrinho.Count == 0) { MessageBox.Show("Carrinho vazio!"); return; }
            decimal rec;
            decimal.TryParse(txtRecebido.Text.Replace(".", ","), out rec);
            
            decimal finalTot = _totalAtual - _descontoActual;
            if (rec < finalTot)
            {
                using var alerta = new Form
                {
                    Text = "Atenção",
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    Width = 480,
                    Height = 210,
                    TopMost = true
                };

                var pnlAlerta = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 70,
                    BackColor = Color.Transparent
                };

                var picAlerta = new PictureBox
                {
                    Image = SystemIcons.Warning.ToBitmap(),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Width = 32,
                    Height = 32,
                    Location = new Point(20, 18)
                };

                var lblMensagem = new Label
                {
                    Text = "O valor recebido é menor que o valor a pagar",
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = Color.Red,
                    AutoSize = false,
                    Location = new Point(60, 0),
                    Width = 370,
                    Height = 70,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(0, 0, 10, 0)
                };

                pnlAlerta.Controls.Add(picAlerta);
                pnlAlerta.Controls.Add(lblMensagem);

                var btnOk = new Button
                {
                    Text = "OK",
                    Width = 90,
                    Height = 35,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(16, 137, 62),
                    ForeColor = Color.White,
                    DialogResult = DialogResult.OK
                };
                btnOk.Click += (s, e) => alerta.Close();

                alerta.Controls.Add(pnlAlerta);
                alerta.Controls.Add(btnOk);
                btnOk.Location = new Point((alerta.ClientSize.Width - btnOk.Width) / 2, 80);

                alerta.ShowDialog(this);
                return;
            }

            try {
                decimal troco = rec > finalTot ? rec - finalTot : 0;
                var res = _vendaService.FinalizarVenda(_usuarioLogado.Id, _caixaAtivoId, _carrinho, _metodoPagamento, rec, troco);
                if (res.Sucesso) {
                    MostrarAlertaVendaConcluida(res.VendaId, troco);

                    var vendaSalva = _vendaRepository.ObterVendaPorId(res.VendaId);
                    if (vendaSalva != null) {
                        Task.Run(() => _impressaoService.ImprimirRecibo(vendaSalva));
                    }

                    _carrinho.Clear();
                    _descontoActual = 0;
                    txtRecebido.Text = "";
                    AtualizarGridETotal();
                } else {
                    MessageBox.Show("Erro ao finalizar: " + res.Mensagem);
                }
            } catch (Exception ex) {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void MostrarAlertaVendaConcluida(int vendaId, decimal troco)
        {
            using var alerta = new Form
            {
                Text = "Venda concluída",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                Width = 380,
                Height = 230,
                TopMost = true
            };

            var lblDetalhe = new Label
            {
                Text = "Venda concluída!",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(16, 137, 62),
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 55,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblTroco = new Label
            {
                Text = $"Troco:  {troco.ToString("N2")} MT",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = troco > 0 ? Color.FromArgb(16, 137, 62) : Color.DimGray,
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 55,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var btnOk = new Button
            {
                Text = "OK",
                Width = 100,
                Height = 38,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(16, 137, 62),
                ForeColor = Color.White,
                DialogResult = DialogResult.OK
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += (s, e) => alerta.Close();

            alerta.Controls.Add(lblTroco);
            alerta.Controls.Add(lblDetalhe);
            alerta.Controls.Add(btnOk);

            // Calcula a posição Y logo abaixo das labels
            btnOk.Location = new Point((alerta.ClientSize.Width - btnOk.Width) / 2, 125);
            alerta.Height = 220; // Altura segura para a janela
            
            alerta.ShowDialog(this);
        }

        private void FormPDV_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2) { BtnFinalizar_Click(this, EventArgs.Empty); e.Handled = true; }
            else if (e.KeyCode == Keys.Escape) { Close(); e.Handled = true; }
        }

        private void FormPDV_KeyPress(object? sender, KeyPressEventArgs e)
        {
            // Ignorar
        }
    }
}
