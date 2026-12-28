#requires -Version 7.2
# Lit les métadonnées PE sans exécuter le programme. Aucun téléchargement.
param([switch]$Actualiser)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = Split-Path -Parent $PSScriptRoot
$exe = Join-Path $root 'ClickBadge.exe'
$pe = [System.Reflection.PortableExecutable.PEReader]::new([IO.File]::OpenRead($exe))
try {
    $metadata = [System.Reflection.Metadata.PEReaderExtensions]::GetMetadataReader($pe)
    $version = $metadata.GetAssemblyDefinition().Version.ToString(3)
    $assemblies = foreach ($handle in $metadata.AssemblyReferences) {
        $ref = $metadata.GetAssemblyReference($handle)
        $metadata.GetString($ref.Name) + ' ' + $ref.Version.ToString()
    }
    $imports = foreach ($handle in $metadata.MethodDefinitions) {
        $method = $metadata.GetMethodDefinition($handle)
        if ($method.Attributes -band [System.Reflection.MethodAttributes]::PinvokeImpl) {
            $import = $method.GetImport()
            $name = $metadata.GetString($metadata.GetModuleReference($import.Module).Name)
            if ($name -notin 'd3d11.dll','user32.dll','dwmapi.dll','kernel32.dll') { throw "DLL à examiner — $name" }
            if ($name -eq 'kernel32.dll' -and $metadata.GetString($import.Name) -notin
                'AttachConsole','GetStdHandle','GetFileType','GetConsoleMode','WriteConsoleW','CreateFileW') {
                throw 'Fonction Kernel32 à examiner'
            }
            $name + '!' + $metadata.GetString($import.Name)
        }
    }
    foreach ($handle in $metadata.TypeReferences) {
        $type = $metadata.GetTypeReference($handle)
        $name = $metadata.GetString($type.Namespace) + '.' + $metadata.GetString($type.Name)
        if ($name -match '^(System\.(Net|Web|ServiceModel)|Windows\.(Networking|Web)|System.Windows.Forms.WebBrowser)\b' -and
            $name -ne 'System.Net.IPAddress') { throw "Référence réseau à examiner — $name" }
    }
} finally { $pe.Dispose() }

$compiler = Get-Content -Raw -LiteralPath (Join-Path $root 'src/Compiler.cmd')
$refs = foreach ($match in [regex]::Matches($compiler,'/r:"([^"]+)"')) {
    [IO.Path]::GetFileName($match.Groups[1].Value)
}
$sources = Get-ChildItem -LiteralPath (Join-Path $root 'src') -Filter '*.cs'
$unexpected = $sources | Select-String -Pattern 'https?://[a-z0-9]|WebRequest|WebClient|HttpClient|TcpClient|UdpClient|Socket\b|DllImport\("(?!user32.dll|d3d11.dll|dwmapi.dll|kernel32.dll)|Assembly\.Load|BinaryFormatter'
if ($unexpected) { throw "Référence à examiner — $unexpected" }

$logoPath = Join-Path $root 'ClickBadge.svg'
$logo = Get-Content -Raw -LiteralPath $logoPath
if ($logo -match '(?i)<!|<\?|<(?!/?(?:svg|title|path)\b)|\bon\w+\s*=|href|url\s*\(|style\s*=|@import') {
    throw 'Contenu actif ou externe à examiner dans le logo'
}
$suffixes = '','-en-US','-es-ES','-de-DE','-pt-PT'
$pages = foreach ($suffix in $suffixes) { "Guide$suffix.html"; "Essai$suffix.html" }
$documents = foreach ($suffix in $suffixes) { "README$suffix.md"; "Guide$suffix.md"; "Guide$suffix.html" }
foreach ($document in $documents) {
    if ((Get-Content -Raw -LiteralPath (Join-Path $root $document)) -cnotmatch '<img src="ClickBadge\.svg"') {
        throw "Logo absent — $document"
    }
}
$assets = foreach ($page in $pages) {
    $html = Get-Content -Raw -Encoding utf8 -LiteralPath (Join-Path $root $page)
    if ($html -notmatch 'http-equiv="Content-Security-Policy"' -or $html -notmatch "default-src 'none'" -or
        $html -notmatch "connect-src 'none'" -or $html -match 'https?:|@import|url\s*\(|<base\b|<iframe\b|<object\b|\bsrcset\s*=|\bon\w+\s*=|\bfetch\s*\(|XMLHttpRequest|WebSocket|EventSource|navigator\.sendBeacon') {
        throw "Ressource ou politique de connexion à examiner — $page"
    }
    $scripts = [regex]::Matches($html,'(?is)<script\b[^>]*>(.*?)</script>')
    if ($scripts.Count -ne [int]($page -like 'Essai*.html')) { throw "Scripts à examiner — $page" }
    foreach ($script in $scripts) {
        $bytes = [Text.Encoding]::UTF8.GetBytes($script.Groups[1].Value)
        $digest = [Convert]::ToBase64String([Security.Cryptography.SHA256]::HashData($bytes))
        if (!$html.Contains("'sha256-$digest'")) { throw "Script non autorisé — $page" }
    }
    foreach ($link in [regex]::Matches($html,'(?i)\b(?:href|src)\s*=\s*([^\s>]+)')) {
        $value = $link.Groups[1].Value.Trim('"',"'")
        if ($value.StartsWith('#')) {
            if (!$html.Contains('id="' + $value.Substring(1) + '"')) { throw "Ancre absente — $value" }
        } else {
            if (($value -cne 'ClickBadge.svg' -and $value -notmatch '^[a-z0-9_-]+\.(png|html)$') -or
                !(Test-Path -LiteralPath (Join-Path $root $value) -PathType Leaf)) { throw "Lien à vérifier — $value" }
            $value
        }
    }
}
$inventory = [ordered]@{
    Application = "ClickBadge $version"
    Plateforme = 'Windows 11 x64, .NET Framework 4.8 ou compatible'
    ReferencesDirectes = @($assemblies | Sort-Object -Unique)
    ImportsNatifs = @($imports | Sort-Object -Unique)
    IconeWindows = 'src/ClickBadge.ico'
    ReferencesCompilation = @($refs | Sort-Object -Unique)
    PagesEtRessourcesLocales = @(($pages) + @($assets) | Sort-Object -Unique)
    PolicesInterface = @('Segoe UI','Segoe UI Semibold','Segoe Fluent Icons')
    PolicesAnnotations = @('Segoe UI','Arial','Calibri','Consolas','Georgia','Times New Roman')
    PrerequisOCR = 'Au moins une langue Windows OCR installée pour la détection'
    Portee = 'Dépendances directes. Voir README.md pour les prérequis, les vérifications et leurs limites.'
}
$path = Join-Path $root "lambda-it-mu_Dependances_ClickBadge_v$version.json"
$json = $inventory | ConvertTo-Json -Depth 4
if ($Actualiser) { Set-Content -LiteralPath $path -Value $json -Encoding utf8 }
if (!(Test-Path -LiteralPath $path) -or ((Get-Content -LiteralPath $path -Raw | ConvertFrom-Json | ConvertTo-Json -Depth 4) -cne $json)) {
    throw 'Inventaire absent ou différent du binaire. Examiner les changements avant de relancer avec -Actualiser.'
}
Write-Output "OK ClickBadge $version — $($assemblies.Count) références directes, $($inventory.ImportsNatifs.Count) imports natifs distincts, $($inventory.PagesEtRessourcesLocales.Count) fichiers HTML et illustrations locaux."
