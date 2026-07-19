$files = @(
    "c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormPDV.cs",
    "c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\FormPrincipal.cs",
    "c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormDashboard.cs",
    "c:\Users\Deoclecia\Documents\SGV\SuperMarketManager.UI\Forms\FormStock.cs"
)

$replacements = @{
    "âœ…" = "✅"; "â Œ" = "❌"; "â ¸ï¸ " = "⏸️"; "ðŸ’³" = "💳"; "ðŸ’µ" = "💵"; "ðŸ“±" = "📱";
    "âœ”ï¸ " = "✔️"; "ðŸ”Ž" = "🔎"; "ðŸ  " = "🏠"; "ðŸ›’" = "🛒"; "ðŸ“ˆ" = "📈"; "ðŸ“¦" = "📦";
    "ðŸ“‰" = "📉"; "ðŸ‘¥" = "👥"; "ðŸ§‘ðŸ’¼" = "🧑‍💼"; "ðŸ“Š" = "📊"; "ðŸ’°" = "💰"; "ðŸšš" = "🚚";
    "âš™ï¸ " = "⚙️"; "ðŸšª" = "🚪"; "Ã§Ã£" = "çã"; "Ã£" = "ã"; "Ã§" = "ç"; "Ã³" = "ó";
    "Ã©" = "é"; "Ã¡" = "á"; "Ãª" = "ê"; "Ã­" = "í"; "Ã€" = "À"; "â€¢" = "•"; "Ãš" = "Ú";
    "Ã‡" = "Ç"; "Ã­" = "í"; "Ã" = "í"; "nÃ£o" = "não"; "CÃ³d" = "Cód"; "PreÃ§o" = "Preço";
    "Ã rea" = "Área"; "opÃ§Ã£o" = "opção"; "SessÃ£o" = "Sessão"; "InjeÃ§Ã£o" = "Injeção";
    "DependÃªncias" = "Dependências"; "seguranÃ§a" = "segurança"; "MÃ©todo" = "Método";
    "lÃ³gica" = "lógica"; "CabeÃ§alho" = "Cabeçalho"; "FUNCIONÃ RIOS" = "FUNCIONÁRIOS";
    "RELATÃ“RIOS" = "RELATÓRIOS"; "CONFIGURAÃ‡Ã•ES" = "CONFIGURAÇÕES"; "TENDÃŠNCIA" = "TENDÊNCIA";
    "TRANSAÃ‡Ã•ES" = "TRANSAÇÕES"; "MÃªs" = "Mês"; "â€¢" = "•"; "MÃ­nimo" = "Mínimo";
    "saÃ­da" = "saída"; "InventÃ¡rio" = "Inventário"; "GestÃ£o" = "Gestão"; "âž•" = "➕"; "âž–" = "➖"
}

foreach ($file in $files) {
    if (Test-Path $file) {
        $content = [System.IO.File]::ReadAllText($file, [System.Text.Encoding]::UTF8)
        foreach ($key in $replacements.Keys) {
            $content = $content.Replace($key, $replacements[$key])
        }
        [System.IO.File]::WriteAllText($file, $content, (New-Object System.Text.UTF8Encoding $false))
        Write-Host "Fixed: $file"
    } else {
        Write-Host "Not found: $file"
    }
}
