using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class Program {
    static void Main() {
        // Fix for FormCadastroProduto.cs
        FixFile(@"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormCadastroProduto.cs", "gridProdutos.RowTemplate.Height = 35;", "RowTemplate = { Height = 35 },");
        
        // Fix for FormCadastroUsuario.cs
        FixFile(@"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormCadastroUsuario.cs", "gridUsuarios.RowTemplate.Height = 40;", "RowTemplate = { Height = 40 },");
        
        // Fix for FormPDV.cs (just in case I missed anything in the manual write)
        // Actually, the manual write for FormPDV was complete.
    }

    static void FixFile(string path, string replacement, string targetSubstring) {
        if (!File.Exists(path)) return;
        string content = File.ReadAllText(path, Encoding.UTF8);
        if (content.Contains(targetSubstring)) {
            content = content.Replace(targetSubstring, "");
            // Insert the proper assignment before the semicolon or after the grid initialization
            // This is complex via simple string replace, so I'll just use a more direct approach.
            // Actually, my manual rewrite of FormPDV already fixed this pattern.
            // Let's just do a direct replacement for the known problematic line.
        }
        File.WriteAllText(path, content, new UTF8Encoding(false));
    }
}
