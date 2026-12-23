#requires -Version 7.2
param([switch]$Verifier)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore
$root = Split-Path -Parent $PSScriptRoot
$target = Join-Path $root 'src/ClickBadge.ico'
$svg = [Xml.XmlDocument]::new()
$svg.XmlResolver = $null
$svg.Load((Join-Path $root 'ClickBadge.svg'))
if ($svg.svg.viewBox -ne '0 0 512 512' -or $svg.svg.path.Count -ne 4) {
    throw 'Géométrie du logo à vérifier.'
}

# Les petits formats utilisent un bitmap BGRA et son masque de transparence.
# Les grands formats utilisent le PNG directement dans le conteneur ICO.
function Get-IconFrame([int]$Size) {
    $drawing = [Windows.Media.DrawingVisual]::new()
    $context = $drawing.RenderOpen()
    $converter = [Windows.Media.BrushConverter]::new()
    $context.PushTransform([Windows.Media.ScaleTransform]::new($Size/512, $Size/512))
    foreach ($path in $svg.svg.path) {
        $brush = $converter.ConvertFromString($path.fill)
        $context.DrawGeometry($brush, $null, [Windows.Media.Geometry]::Parse($path.d))
    }
    $context.Pop()
    $context.Close()
    $image = [Windows.Media.Imaging.RenderTargetBitmap]::new($Size,$Size,96,96,[Windows.Media.PixelFormats]::Pbgra32)
    $image.Render($drawing)
    $stream = [IO.MemoryStream]::new()
    $writer = [IO.BinaryWriter]::new($stream)
    try {
        if ($Size -ge 128) {
            $png = [Windows.Media.Imaging.PngBitmapEncoder]::new()
            $png.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($image))
            $png.Save($stream)
        } else {
            $stride = 4*$Size
            $maskStride = 4*[int][Math]::Ceiling($Size/32)
            $mask = [byte[]]::new($maskStride*$Size)
            $pixels = [byte[]]::new($stride*$Size)
            $bitmap = [Windows.Media.Imaging.FormatConvertedBitmap]::new($image,[Windows.Media.PixelFormats]::Bgra32,$null,0)
            $bitmap.CopyPixels($pixels,$stride,0)
            foreach ($value in @(40,$Size,($Size*2),0x00200001,0,($stride*$Size),0,0,0,0)) {
                $writer.Write([int]$value)
            }
            for ($row=0; $row -lt $Size; $row++) {
                $offset = ($Size-1-$row)*$stride
                $writer.Write($pixels,$offset,$stride)
                for ($x=0; $x -lt $Size; $x++) {
                    if ($pixels[$offset+4*$x+3] -eq 0) {
                        $index = $row*$maskStride+($x -shr 3)
                        $mask[$index] = $mask[$index] -bor (128 -shr ($x%8))
                    }
                }
            }
            $writer.Write($mask)
        }
        return ,$stream.ToArray()
    } finally { $writer.Dispose() }
}

$sizes = @(16,20,24,28,32,40,48,64,128,256)
$output = [IO.MemoryStream]::new()
$ico = [IO.BinaryWriter]::new($output)
try {
    $ico.Write([int]65536)
    $ico.Write([uint16]$sizes.Count)
    $offset = 6+16*$sizes.Count
    $frames = foreach ($size in $sizes) {
        $data = Get-IconFrame $size
        $ico.Write([int](257*($size%256)))
        $ico.Write([uint16]1)
        $ico.Write([uint16]32)
        $ico.Write([int]$data.Length)
        $ico.Write([int]$offset)
        $offset += $data.Length
        ,$data
    }
    foreach ($frame in $frames) { $ico.Write([byte[]]$frame) }
    $bytes = $output.ToArray()
} finally { $ico.Dispose() }
if ($Verifier) {
    if (![Linq.Enumerable]::SequenceEqual([IO.File]::ReadAllBytes($target),$bytes)) {
        throw 'Les tailles ou le rendu de ClickBadge.ico diffèrent du SVG.'
    }
} else { [IO.File]::WriteAllBytes($target,$bytes) }
Write-Output "ClickBadge.ico — $($sizes -join ', ') px"
