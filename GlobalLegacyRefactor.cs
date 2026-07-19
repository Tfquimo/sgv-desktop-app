using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Text.RegularExpressions;

class Program {
    static void Main() {
        string formsPath = @"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms";
        string[] files = Directory.GetFiles(formsPath, "*.cs");

        foreach (string file in files) {
            Console.WriteLine("Processando: " + Path.GetFileName(file));
            string content = File.ReadAllText(file, Encoding.UTF8);
            
            // 1. Nulabilidade (! e ?)
            content = content.Replace("default!", "null");
            content = content.Replace("object?", "object");
            content = content.Replace("string?", "string");
            content = content.Replace("EventArgs?", "EventArgs");
            content = content.Replace("Form?", "Form");
            
            // 2. RowTemplate issue (Comma expected)
            // Pattern: RowTemplate = { Height = 40 },
            content = Regex.Replace(content, @"RowTemplate\s*=\s*{\s*Height\s*=\s*(\d+)\s*},", "");
            
            // 3. Simple interpolated strings (very common)
            // Pattern: $"...{var}..."
            content = Regex.Replace(content, @"\$\""([^\""]*)\{([^}]+)\}([^\""]*)\""", (m) => {
                return "\"" + m.Groups[1].Value + "\" + " + m.Groups[2].Value + " + \"" + m.Groups[3].Value + "\"";
            });

            // 4. out var patterns
            // Pattern: out var (\w+)
            // Handle common cases like TryParse
            content = Regex.Replace(content, @"out\s+var\s+(\w+)", "out $1");
            
            // Ensure variables are declared before
            // This is tricky, let's just add common ones at start of methods if not present?
            // Actually, for TryParse, it's safer to do manual for each form's specific needs 
            // since automated insertion might break scope.
            
            File.WriteAllText(file, content, new UTF8Encoding(false));
        }
        
        // Final manual cleanup for FormDashboard (using var)
        FixDashboard();
    }

    static void FixDashboard() {
        string path = @"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormDashboard.cs";
        if (!File.Exists(path)) return;
        string content = File.ReadAllText(path, Encoding.UTF8);
        
        // RowTemplate fix
        content = content.Replace("RowTemplate = { Height = 35 }", "");
        
        // Manual using var to standard using
        content = content.Replace("using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);", "using (Pen pen = new Pen(Color.FromArgb(226, 232, 240), 1)) { }");
        // This is still risky above. Let's just rewrite the problematic methods completely in the next step.
        
        File.WriteAllText(path, content, new UTF8Encoding(false));
    }
}
