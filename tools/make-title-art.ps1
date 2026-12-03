# Regenerates the title words and Play button images from src/AppData/Game/TitleScreen/TitleScreenArt.json
# (Windows, PowerShell 7). Each word image is trimmed to its letters, so the game can size it exactly.
Add-Type -AssemblyName System.Drawing

$appData = Join-Path $PSScriptRoot '../src/AppData'
$art = Get-Content (Join-Path $appData 'Game/TitleScreen/TitleScreenArt.json') -Raw | ConvertFrom-Json
$font = Get-Content (Join-Path $appData $art.font) -Raw | ConvertFrom-Json
$fonts = [System.Drawing.Text.PrivateFontCollection]::new()
$fonts.AddFontFile((Resolve-Path (Join-Path $appData $font.file)).Path)
$family = $fonts.Families[0]
$style = [System.Drawing.FontStyle]::Bold
if (-not $family.IsStyleAvailable($style)) {
    $style = [System.Drawing.FontStyle]::Regular
}

function Get-WordPath([string]$text, [float]$size) {
    $path = [System.Drawing.Drawing2D.GraphicsPath]::new()
    $path.AddString($text, $family, [int]$style, $size, [System.Drawing.PointF]::new(0, 0),
        [System.Drawing.StringFormat]::GenericTypographic)
    $path
}

function Save-Image([int]$width, [int]$height, $path, [float]$x, [float]$y,
    [string]$color, [string]$background, [string]$file) {
    $bitmap = [System.Drawing.Bitmap]::new($width, $height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
    $graphics.SmoothingMode = 'AntiAlias'
    $graphics.PixelOffsetMode = 'HighQuality'
    if ($background) { $graphics.Clear([System.Drawing.ColorTranslator]::FromHtml($background)) }
    $brush = [System.Drawing.SolidBrush]::new([System.Drawing.ColorTranslator]::FromHtml($color))
    $graphics.TranslateTransform($x, $y)
    $graphics.FillPath($brush, $path)
    $bitmap.Save((Join-Path $appData $file), [System.Drawing.Imaging.ImageFormat]::Png)
    $brush.Dispose()
    $graphics.Dispose()
    $bitmap.Dispose()
    "${file}: ${width}x$height"
}

# Pick the size that gives the reference word its image width; each word is sized relative to it.
$mainSize = 1000 * $art.referenceWord.imageWidth / (Get-WordPath $art.referenceWord.text 1000).GetBounds().Width

foreach ($word in $art.words) {
    $path = Get-WordPath $word.text ($mainSize * $word.sizeRatio)
    $bounds = $path.GetBounds()
    Save-Image ([Math]::Ceiling($bounds.Width)) ([Math]::Ceiling($bounds.Height)) $path (-$bounds.X) (-$bounds.Y) `
        $art.textColor '' $word.file
}

$button = $art.playButton
$path = Get-WordPath $button.text $button.fontSize
$bounds = $path.GetBounds()
# Centre on the height of the capital and ascender, so a descender does not lift the word.
$upper = (Get-WordPath $button.capText $button.fontSize).GetBounds()
Save-Image $button.imageWidth $button.imageHeight $path `
    (($button.imageWidth - $bounds.Width) / 2 - $bounds.X) (($button.imageHeight - $upper.Height) / 2 - $upper.Y) `
    $button.textColor $button.backgroundColor $button.file
