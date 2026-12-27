#requires -Version 7.2
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$src = Join-Path $root 'src'
$pair = '^\s*\{ "((?:\\.|[^"\\])*)", "((?:\\.|[^"\\])*)" \},\s*$'
function Get-FormatFields([string]$Text) {
    ([regex]::Matches($Text, '(?<!\{)\{\d+[^{}]*\}') | ForEach-Object { $_.Value } | Sort-Object) -join '|'
}
# Les types de données de l'OCR sont résolus à partir de leur identifiant enregistré.
$required = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
foreach ($kind in 'E-mail','Identifiant','Code possible','Téléphone','Texte recherché','Texte (Aa)','Mot entier','Mot entier (Aa)','Ancienne règle') {
    $null = $required.Add($kind)
}
foreach ($file in Get-ChildItem -LiteralPath $src -Filter '*.cs') {
    $source = Get-Content -Raw -LiteralPath $file.FullName -Encoding utf8
    foreach ($match in [regex]::Matches($source, 'I18n\.T\("((?:\\.|[^"\\])*)"\)')) {
        $null = $required.Add($match.Groups[1].Value)
    }
}
foreach ($dictionary in 'English','Spanish','German','Portuguese') {
    $translations = [Collections.Generic.Dictionary[string,string]]::new([StringComparer]::Ordinal)
    foreach ($line in Get-Content -LiteralPath (Join-Path $src "$dictionary.cs") -Encoding utf8) {
        if ($line -notmatch '^\s*\{\s*"') { continue }
        if ($line -cnotmatch $pair) { throw "Entrée non reconnue — $line" }
        $key = $Matches[1]
        $value = $Matches[2]
        if ([string]::IsNullOrWhiteSpace($value)) { throw "Traduction vide — $key" }
        if ((Get-FormatFields $key) -cne (Get-FormatFields $value)) { throw "Paramètre de format — $key" }
        $translations.Add($key,$value)
    }
    foreach ($key in $required) {
        if (!$translations.ContainsKey($key)) { throw "Traduction absente — $dictionary — $key" }
        $translated = $translations[$key]
        foreach ($pattern in '\\[rn]', '\*\.[a-z]+', '-(?:check|help|version)\b') {
            if ((([regex]::Matches($key,$pattern) | ForEach-Object { $_.Value }) -join ',') -cne (([regex]::Matches($translated,$pattern) | ForEach-Object { $_.Value }) -join ',')) {
                throw "Format différent — $dictionary — $key"
            }
        }
    }
    foreach ($key in $translations.Keys) {
        if (!$required.Contains($key)) { throw "Clé inutilisée — $dictionary — $key" }
    }
    Write-Output "OK — $dictionary — $($translations.Count) traductions"
}
$languages = 'fr-FR','en-US','es-ES','de-DE','pt-PT'
foreach ($lang in $languages) {
    $suffix = if ($lang -eq 'fr-FR') { '' } else { "-$lang" }
    $guide = Get-Content -Raw -LiteralPath (Join-Path $root "Guide$suffix.html") -Encoding utf8
    $readme = Get-Content -Raw -LiteralPath (Join-Path $root "README$suffix.md") -Encoding utf8
    if (!$guide.Contains('href="Essai' + $suffix + '.html"') -or !$readme.Contains("(Guide$suffix.md)")) { throw "Lien local absent — $lang" }
    foreach ($other in $languages) {
        if ($other -eq $lang) { continue }
        $alt = if ($other -eq 'fr-FR') { '' } else { "-$other" }
        if (!$guide.Contains('href="Guide' + $alt + '.html"') -or !$readme.Contains("(README$alt.md)")) {
            throw "Lien entre langues absent — $lang vers $other"
        }
    }
    $images = [regex]::Matches($guide,'<img [^>]*src="([^"]+\.png)"')
    if ($images.Count -lt 1) { throw "Illustrations absentes — $lang" }
    foreach ($image in $images) {
        $name = $image.Groups[1].Value
        $expected = if ($suffix) { $name.StartsWith("$lang-") } else { $name -cnotmatch '^[a-z]{2}-[A-Z]{2}-' }
        if (!$expected -or !(Test-Path -LiteralPath (Join-Path $root $name) -PathType Leaf)) {
            throw "Illustration à contrôler — $name"
        }
    }
    & (Join-Path $root 'tools/Generer-Guide.ps1') -Langue $lang -Verifier
}
Write-Output "OK — $($required.Count) clés requises et $($languages.Count) guides."
