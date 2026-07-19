import os
import re

dir_path = r'c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms'
principal_path = r'c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\FormPrincipal.cs'

def replace_colors(content):
    # Color.White backgrounds -> Color.FromArgb(45, 45, 48)
    content = re.sub(r'BackColor\s*=\s*Color\.White', r'BackColor = Color.FromArgb(45, 45, 48)', content)
    content = re.sub(r'BackColor\s*=\s*Color\.FromArgb\(\s*241\s*,\s*245\s*,\s*249\s*\)', r'BackColor = Color.FromArgb(45, 45, 48)', content)
    content = re.sub(r'BackColor\s*=\s*Color\.FromArgb\(\s*248\s*,\s*250\s*,\s*252\s*\)', r'BackColor = Color.FromArgb(45, 45, 48)', content)
    content = re.sub(r'BackColor\s*=\s*Color\.FromArgb\(\s*226\s*,\s*232\s*,\s*240\s*\)', r'BackColor = Color.FromArgb(45, 45, 48)', content)
    
    # Also fix explicit Color.Black text to Color.White
    content = re.sub(r'ForeColor\s*=\s*Color\.Black', r'ForeColor = Color.White', content)
    return content

files = [os.path.join(dir_path, f) for f in os.listdir(dir_path) if f.endswith('.cs')]
files.append(principal_path)

for fpath in files:
    if os.path.exists(fpath):
        with open(fpath, 'r', encoding='utf-8') as f:
            content = f.read()
            
        new_content = replace_colors(content)
        
        if new_content != content:
            with open(fpath, 'w', encoding='utf-8') as f:
                f.write(new_content)
            print(f"Updated {fpath}")
