using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class Program {
    static void Main() {
        // 1. FormCadastroUsuario.cs (FIX: lblBusca and Encoding)
        string pathUser = @"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormCadastroUsuario.cs";
        if (File.Exists(pathUser)) {
            string code = File.ReadAllText(pathUser, Encoding.UTF8);
            // Fix undefined lblBusca
            if (code.Contains("Controls.Add(lblBusca);") && !code.Contains("var lblBusca = ")) {
                code = code.Replace("Controls.Add(lblBusca);", "var lblBusca = new Label { Text = \"Utilizadores em Armazenamento local (SQLite):\", Location = new Point(20, 275), AutoSize = true, Font = new Font(\"Segoe UI\", 10, FontStyle.Bold) };\n            Controls.Add(lblBusca);");
            }
            // Global Sanitization
            code = Sanitize(code);
            File.WriteAllText(pathUser, code, new UTF8Encoding(false));
        }

        // 2. FormCadastroProduto.cs (Sanitization)
        string pathProd = @"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormCadastroProduto.cs";
        if (File.Exists(pathProd)) {
            string code = Sanitize(File.ReadAllText(pathProd, Encoding.UTF8));
            File.WriteAllText(pathProd, code, new UTF8Encoding(false));
        }

        // 3. FormPDV.cs (Sanitization)
        string pathPDV = @"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormPDV.cs";
        if (File.Exists(pathPDV)) {
            string code = Sanitize(File.ReadAllText(pathPDV, Encoding.UTF8));
            File.WriteAllText(pathPDV, code, new UTF8Encoding(false));
        }

        // 4. FormPrincipal.cs (Sanitization)
        string pathMain = @"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\FormPrincipal.cs";
        if (File.Exists(pathMain)) {
            string code = Sanitize(File.ReadAllText(pathMain, Encoding.UTF8));
            File.WriteAllText(pathMain, code, new UTF8Encoding(false));
        }
    }

    static string Sanitize(string content) {
        // Remove mangled chars
        content = content.Replace("Ã¡", "a").Replace("Ã£", "a").Replace("Ãµ", "o").Replace("Ãª", "e").Replace("Ã­", "i").Replace("Ã§", "c").Replace("Ã‰", "E").Replace("Ãš", "U");
        // Remove Emoji Corruptions (Common in previous turns)
        content = content.Replace("â¬…ï¸ ", " [<-] ");
        content = content.Replace("âš ï¸ ", " [!] ");
        content = content.Replace("âœ”ï¸ ", " [OK] ");
        content = content.Replace("â³", " [OK] ");
        content = content.Replace("\u2714\uFE0F", " [OK] ");
        
        // Final check for C# 6+ symbols that might have survived
        // But we want to avoid replacing logic symbols if possible. 
        // String.IsNullOrWhiteSpace is fine for .NET 4.0+.
        
        return content;
    }
}
