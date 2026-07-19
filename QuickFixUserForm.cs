using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class Program {
    static void Main() {
        FixFile(@"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormCadastroUsuario.cs", new Dictionary<int, string> {
            { 80, "            btnSalvar = new Button { Text = \"CADASTRAR FUNCION\u00C1RIO\", Name = \"btnSalvar\", Location = new Point(480, 105), Width = 240, Height = 40, BackColor = Color.FromArgb(22, 163, 74), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font(\"Segoe UI\", 10, FontStyle.Bold), Cursor = Cursors.Hand };" },
            { 81, "            btnSalvar.Click += BtnSalvar_Click;" },
            { 82, "            var btnRemover = new Button { Text = \"REMOVER SELECIONADO\", Location = new Point(480, 45), Width = 240, Height = 40, BackColor = Color.FromArgb(220, 38, 38), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font(\"Segoe UI\", 10, FontStyle.Bold), Cursor = Cursors.Hand };" },
            { 83, "            btnRemover.Click += BtnRemover_Click;" },
            { 84, "            pnlForm.Controls.Add(btnRemover);" },
            { 85, "            pnlForm.Controls.Add(btnSalvar);" }
        });
    }

    static void FixFile(string path, Dictionary<int, string> lineFixes) {
        if (!File.Exists(path)) return;
        List<string> lines = new List<string>(File.ReadAllLines(path, Encoding.UTF8));
        
        // Handle insertions if needed (here we just overwrite)
        // But wait, my previous multi_replace replaced some lines but failed with chunk 2. 
        // Let's re-read the file to be sure of current state.
        
        foreach (var fix in lineFixes) {
            int lineIdx = fix.Key - 1;
            if (lineIdx >= 0 && lineIdx < lines.Count) {
                lines[lineIdx] = fix.Value;
            } else {
                lines.Add(fix.Value);
            }
        }
        File.WriteAllLines(path, lines.ToArray(), new UTF8Encoding(false));
    }
}
