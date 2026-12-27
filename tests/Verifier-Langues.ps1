#requires -Version 7.2
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$src = Join-Path $root 'src'
$translations = [Collections.Generic.Dictionary[string,string]]::new([StringComparer]::Ordinal)
$pair = '^\s*\{ "((?:\\.|[^"\\])*)", "((?:\\.|[^"\\])*)" \},\s*$'
function Get-FormatFields([string]$Text) {
    ([regex]::Matches($Text, '(?<!\{)\{\d+[^{}]*\}') | ForEach-Object { $_.Value } | Sort-Object) -join '|'
}
foreach ($line in Get-Content -LiteralPath (Join-Path $src 'English.cs') -Encoding utf8) {
    if ($line -notmatch '^\s*\{\s*"') { continue }
    if ($line -cnotmatch $pair) { throw "Entrée non reconnue — $line" }
    $key = $Matches[1]
    $value = $Matches[2]
    if ([string]::IsNullOrWhiteSpace($value)) { throw "Traduction vide — $key" }
    if ((Get-FormatFields $key) -cne (Get-FormatFields $value)) { throw "Paramètre de format — $key" }
    $translations.Add($key,$value)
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
foreach ($key in $required) {
    if (!$translations.ContainsKey($key)) { throw "Traduction absente — $key" }
}
foreach ($suffix in '','-en-US') {
    $guide = Get-Content -Raw -LiteralPath (Join-Path $root "Guide$suffix.html") -Encoding utf8
    $other = if ($suffix) { 'Guide.html' } else { 'Guide-en-US.html' }
    foreach ($name in $other,"Essai$suffix.html") {
        if (!$guide.Contains('href="' + $name + '"')) { throw "Lien absent — $name" }
    }
    foreach ($image in [regex]::Matches($guide,'<img [^>]*src="([^"]+\.png)"')) {
        $name = $image.Groups[1].Value
        if ($name.StartsWith('en-US-') -ne [bool]$suffix -or !(Test-Path -LiteralPath (Join-Path $root $name) -PathType Leaf)) {
            throw "Illustration à contrôler — $name"
        }
    }
    & (Join-Path $root 'tools/Generer-Guide.ps1') -English:([bool]$suffix) -Verifier
}
Write-Output "OK — $($translations.Count) traductions, $($required.Count) clés requises et deux guides."
