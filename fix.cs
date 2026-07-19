using System;
using System.IO;
using System.Text;

class Program {
    static void Main() {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var enc1252 = Encoding.GetEncoding(1252);
        var encUTF8 = Encoding.UTF8;
        
        foreach(var file in Directory.GetFiles(@"c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\", "*.cs", SearchOption.AllDirectories)) {
            if(!Path.GetFileName(file).StartsWith("Form")) continue;
            var text = File.ReadAllText(file, encUTF8);
            var bytes = enc1252.GetBytes(text);
            var corrected = encUTF8.GetString(bytes);
            if(text != corrected) {
                File.WriteAllText(file, corrected, encUTF8);
                Console.WriteLine("Fixed " + Path.GetFileName(file));
            }
        }
    }
}
