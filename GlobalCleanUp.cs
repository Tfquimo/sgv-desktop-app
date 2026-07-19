using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class Program {
    static void Main() {
        // 1. Interfaces (Nullable types)
        FixFile(@"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.Domain\Interfaces\IProdutoRepository.cs", new Dictionary<int, string> {
            { 8, "        Produto ObterPorCodigoBarras(string codigoBarras);" },
            { 9, "        Produto ObterPorId(int id);" }
        });
        FixFile(@"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.Domain\Interfaces\IUsuarioRepository.cs", new Dictionary<int, string> {
            { 7, "        Usuario ObterPorUsername(string username);" }
        });

        // 2. AuthService (C# 5 compat)
        FixFile(@"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.Application\Services\AuthService.cs", new Dictionary<int, string> {
            { 16, "        public Usuario Authenticate(string username, string senhaFornecida)" },
            { 57, "        public void AtualizarUsuario(Usuario usuario, string novaSenhaTextoVivo)" }
        });

        // 3. FormPDV (C# 5 compat)
        FixFile(@"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormPDV.cs", new Dictionary<int, string> {
            { 32, "        private static Dictionary<int, CarrinhoItem> _carrinho = new Dictionary<int, CarrinhoItem>();" },
            { 450, "        private void BtnFinalizar_Click(object sender, EventArgs e)" },
            { 454, "            double recebido; double.TryParse(txtRecebido.Text.Replace(\".\", \",\"), out recebido);" },
            { 462, "                MessageBox.Show(result.Mensagem + \"\\n\u2714\uFE0F TROCO: \" + Math.Max(0, recebido - totalLiquido).ToString(\"F2\") + \" MT\");" },
            { 468, "        private void FormPDV_KeyDown(object sender, KeyEventArgs e)" }
        });

        // 4. FormPrincipal (C# 5 compat)
        FixFile(@"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\FormPrincipal.cs", new Dictionary<int, string> {
            { 28, "        private Form currentChildForm;" },
            { 123, "            var lblTitulo = new Label { Text = \"SGV - BEM-VINDO, \" + _loggedUser.NomeCompleto, Font = new Font(\"Segoe UI\", 14, FontStyle.Bold), ForeColor = Color.White, Location = new Point(20, 15), AutoSize = true };" }
        });

        // 5. FormCadastroUsuario (Final check)
        FixFile(@"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormCadastroUsuario.cs", new Dictionary<int, string> {
            { 221, "                if (_editUsuarioId == 0)" }
        });
    }

    static void FixFile(string path, Dictionary<int, string> lineFixes) {
        if (!File.Exists(path)) return;
        string[] lines = File.ReadAllLines(path, Encoding.UTF8);
        foreach (var fix in lineFixes) {
            int lineIdx = fix.Key - 1;
            if (lineIdx >= 0 && lineIdx < lines.Length) {
                lines[lineIdx] = fix.Value;
            }
        }
        File.WriteAllLines(path, lines, new UTF8Encoding(false));
    }
}
