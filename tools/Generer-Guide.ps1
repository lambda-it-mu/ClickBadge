#requires -Version 7.2
param([switch]$Verifier, [switch]$English)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$stem = if ($English) { 'Guide-en-US' } else { 'Guide' }
$target = Join-Path $root "$stem.md"
$html = Get-Content -LiteralPath (Join-Path $root "$stem.html") -Raw -Encoding utf8
$main = [regex]::Match($html, '(?s)<main>.*?</main>').Value
if (!$main) { throw 'Élément main introuvable' }

# Le corps du guide ne contient que des éléments structurés et des images locales.
$doc = [System.Xml.XmlDocument]::new()
$doc.XmlResolver = $null
$doc.PreserveWhitespace = $true
$doc.LoadXml(($main.Replace('&nbsp;', ' ') -replace '(<img [^>]+?)(?<!/)>', '$1/>'))
$blocks = [Collections.Generic.List[string]]::new()

function Format-GuideInline([Xml.XmlNode]$Node) {
    $parts = foreach ($child in $Node.ChildNodes) {
        switch ($child.LocalName) {
            '#text' { $child.Value }
            '#whitespace' { ' ' }
            'strong' { '**' + (Format-GuideInline $child) + '**' }
            'code' { [string][char]96 + $child.InnerText + [char]96 }
            'kbd' { '<kbd>' + $child.InnerText + '</kbd>' }
            'a' { '[' + (Format-GuideInline $child) + '](' + $child.GetAttribute('href') + ')' }
            'img' { '![' + $child.GetAttribute('alt') + '](' + $child.GetAttribute('src') + ')' }
            default { throw "Élément en ligne inattendu $($child.LocalName)" }
        }
    }
    return (($parts -join '') -replace '\s+', ' ').Trim()
}

function Add-GuideBlock([Xml.XmlElement]$Node) {
    $tag = $Node.LocalName
    if ($Node.HasAttribute('id')) {
        $blocks.Add('<a name="' + $Node.GetAttribute('id') + '"></a>')
    }
    switch -Regex ($tag) {
        '^(main|div|section)$' {
            foreach ($child in $Node.SelectNodes('./*')) { Add-GuideBlock $child }
        }
        '^header$' {
            $logo = $Node.SelectSingleNode('h1/img')
            if (!$logo -or $logo.GetAttribute('src') -cne 'ClickBadge.svg') { throw 'Logo du guide introuvable' }
            $blocks.Add('# <img src="ClickBadge.svg" width="48" height="48" align="middle" alt=""> ' + $Node.h1.InnerText + $(if ($English) { ' — User guide' } else { ' — Guide utilisateur' }))
            $blocks.Add(($Node.small -replace '\s+', ' '))
            $blocks.Add((Format-GuideInline $Node.SelectSingleNode('p')))
            if ($English) {
                $blocks.Add("Extract the archive and open Essai-en-US.html to practice. Open [Guide-en-US.html](Guide-en-US.html) for the illustrated offline guide.")
            } else {
                $blocks.Add("Pour utiliser la page d’exercice, décompressez l’archive et ouvrez Essai.html dans un navigateur. Le fichier [Guide.html](Guide.html) permet de consulter ce guide hors ligne avec ses illustrations.")
            }
        }
        '^nav$' {
            $links = foreach ($link in $Node.SelectNodes('a')) {
                '[' + $link.InnerText + '](' + ($link.GetAttribute('href') -replace '^(Guide(?:-en-US)?)\.html$', '$1.md') + ')'
            }
            $blocks.Add($links -join ' · ')
        }
        '^h[23]$' { $blocks.Add(('#' * [int]$tag.Substring(1)) + ' ' + (Format-GuideInline $Node)) }
        '^p$' { $blocks.Add((Format-GuideInline $Node)) }
        '^aside$' { $blocks.Add('> ' + (Format-GuideInline $Node)) }
        '^(ol|ul)$' {
            $index = 0
            $items = foreach ($item in $Node.SelectNodes('li')) {
                $index++
                $prefix = if ($tag -eq 'ol') { "$index. " } else { '- ' }
                $prefix + (Format-GuideInline $item)
            }
            $blocks.Add($items -join [char]10)
        }
        '^table$' {
            $rows = foreach ($row in $Node.SelectNodes('thead/tr|tbody/tr')) {
                $cells = foreach ($cell in $row.SelectNodes('th|td')) {
                    (Format-GuideInline $cell).Replace('|','\|')
                }
                '| ' + ($cells -join ' | ') + ' |'
                if ($row.ParentNode.LocalName -eq 'thead') { '|' + (' --- |' * $cells.Count) }
            }
            $blocks.Add($rows -join [char]10)
        }
        '^figure$' {
            $image = $Node.SelectSingleNode('a/img')
            $blocks.Add('[![' + $image.alt + '](' + $image.src + ')](' + $Node.a.href + ')')
            $blocks.Add('_' + (Format-GuideInline $Node.SelectSingleNode('figcaption')) + '_')
        }
        '^footer$' { $blocks.Add('---'); $blocks.Add((Format-GuideInline $Node)) }
        default { throw "Bloc inattendu $tag" }
    }
}

Add-GuideBlock $doc.DocumentElement
$lf = [string][char]10
$output = ($blocks -join ($lf + $lf)) + $lf
if ($Verifier) {
    if ([IO.File]::ReadAllText($target).Replace([Environment]::NewLine,$lf) -cne $output) {
        throw "$stem.md et $stem.html ne correspondent pas."
    }
} else {
    [IO.File]::WriteAllText($target, $output, [Text.UTF8Encoding]::new($false))
}
Write-Output "Guide Markdown — $($doc.SelectNodes('//img').Count) illustrations, $($doc.SelectNodes('//table').Count) tableaux."
