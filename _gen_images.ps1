Add-Type -AssemblyName System.Drawing
$out = Join-Path $PSScriptRoot 'Images'
New-Item -ItemType Directory -Force -Path $out | Out-Null

function RectF([single]$x, [single]$y, [single]$w, [single]$h) {
    return [System.Drawing.RectangleF]::new($x, $y, $w, $h)
}
function C([int]$r, [int]$g, [int]$b, [int]$a = 255) {
    return [System.Drawing.Color]::FromArgb($a, $r, $g, $b)
}
function New-Canvas([int]$w, [int]$h) {
    $bmp = [System.Drawing.Bitmap]::new($w, $h, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $g.Clear([System.Drawing.Color]::Transparent)
    return @{ Bmp = $bmp; G = $g }
}
function Save-Canvas($c, [string]$name) {
    $c.G.Dispose()
    $c.Bmp.Save((Join-Path $out $name), [System.Drawing.Imaging.ImageFormat]::Png)
    $c.Bmp.Dispose()
}
function RoundPath([System.Drawing.RectangleF]$rect, [single]$rad) {
    $d = $rad * 2
    $p = [System.Drawing.Drawing2D.GraphicsPath]::new()
    $p.AddArc($rect.X, $rect.Y, $d, $d, 180, 90)
    $p.AddArc($rect.Right - $d, $rect.Y, $d, $d, 270, 90)
    $p.AddArc($rect.Right - $d, $rect.Bottom - $d, $d, $d, 0, 90)
    $p.AddArc($rect.X, $rect.Bottom - $d, $d, $d, 90, 90)
    $p.CloseFigure()
    return $p
}
function Fill-Round($g, [System.Drawing.RectangleF]$rect, [single]$rad, $brush) {
    $p = RoundPath $rect $rad
    $g.FillPath($brush, $p)
    $p.Dispose()
}
function Stroke-Round($g, [System.Drawing.RectangleF]$rect, [single]$rad, [single]$w, $pen) {
    $p = RoundPath $rect $rad
    $g.DrawPath($pen, $p)
    $p.Dispose()
}
function Line($g, $pen, [single]$x1, [single]$y1, [single]$x2, [single]$y2) {
    $g.DrawLine($pen, $x1, $y1, $x2, $y2)
}
function WhitePen([single]$w) {
    $p = [System.Drawing.Pen]::new([System.Drawing.Color]::White, $w)
    $p.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $p.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
    $p.LineJoin = [System.Drawing.Drawing2D.LineJoin]::Round
    return $p
}

# ============================================================
# 1) logo.png (256x256) - Emerald Shelf emblem: deep-green medallion, gold ring, open book + bookmark
# ============================================================
$c = New-Canvas 256 256
$g = $c.G

# soft outer gold halo
$halo = [System.Drawing.SolidBrush]::new((C 224 176 74 28))
$g.FillEllipse($halo, 4, 4, 248, 248)
$halo.Dispose()

# medallion gradient
$grad = [System.Drawing.Drawing2D.LinearGradientBrush]::new([System.Drawing.Rectangle]::new(16, 16, 224, 224), (C 26 98 76), (C 8 44 34), [single]60)
$g.FillEllipse($grad, 16, 16, 224, 224)
$grad.Dispose()

# gold outer ring + inner hairline
$penGold = [System.Drawing.Pen]::new((C 224 176 74), 7)
$g.DrawEllipse($penGold, 24, 24, 208, 208)
$penGold.Dispose()
$penGold2 = [System.Drawing.Pen]::new((C 224 176 74 110), 2)
$g.DrawEllipse($penGold2, 40, 40, 176, 176)
$penGold2.Dispose()

# small gold stars / dots
$bGold = [System.Drawing.SolidBrush]::new((C 224 176 74))
$g.FillEllipse($bGold, 122, 54, 12, 12)
$g.FillEllipse($bGold, 86, 70, 5, 5)
$g.FillEllipse($bGold, 165, 70, 5, 5)
$bGold.Dispose()

# open book: left and right pages
$bCream = [System.Drawing.SolidBrush]::new((C 250 246 236))
$leftPage = [System.Drawing.PointF[]]@(
    [System.Drawing.PointF]::new(124, 104),
    [System.Drawing.PointF]::new(62, 86),
    [System.Drawing.PointF]::new(52, 92),
    [System.Drawing.PointF]::new(52, 168),
    [System.Drawing.PointF]::new(62, 162),
    [System.Drawing.PointF]::new(124, 180)
)
$rightPage = [System.Drawing.PointF[]]@(
    [System.Drawing.PointF]::new(132, 104),
    [System.Drawing.PointF]::new(194, 86),
    [System.Drawing.PointF]::new(204, 92),
    [System.Drawing.PointF]::new(204, 168),
    [System.Drawing.PointF]::new(194, 162),
    [System.Drawing.PointF]::new(132, 180)
)
$g.FillPolygon($bCream, $leftPage)
$g.FillPolygon($bCream, $rightPage)
$bCream.Dispose()

# page shading near spine
$bShade = [System.Drawing.SolidBrush]::new((C 14 59 46 46))
$g.FillPolygon($bShade, [System.Drawing.PointF[]]@(
    [System.Drawing.PointF]::new(124, 104), [System.Drawing.PointF]::new(112, 101),
    [System.Drawing.PointF]::new(112, 177), [System.Drawing.PointF]::new(124, 180)
))
$g.FillPolygon($bShade, [System.Drawing.PointF[]]@(
    [System.Drawing.PointF]::new(132, 104), [System.Drawing.PointF]::new(144, 101),
    [System.Drawing.PointF]::new(144, 177), [System.Drawing.PointF]::new(132, 180)
))
$bShade.Dispose()

# text lines on pages
$penLine = [System.Drawing.Pen]::new((C 18 128 92 150), 4)
$penLine.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$penLine.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
Line $g $penLine 66 112 108 124
Line $g $penLine 66 128 108 140
Line $g $penLine 66 144 96 152
Line $g $penLine 148 124 190 112
Line $g $penLine 148 140 190 128
Line $g $penLine 160 152 190 144
$penLine.Dispose()

# spine shadow
$penSpine = [System.Drawing.Pen]::new((C 14 59 46), 4)
Line $g $penSpine 128 102 128 182
$penSpine.Dispose()

# bookmark ribbon
$bBookmark = [System.Drawing.SolidBrush]::new((C 200 145 46))
$g.FillPolygon($bBookmark, [System.Drawing.PointF[]]@(
    [System.Drawing.PointF]::new(118, 76), [System.Drawing.PointF]::new(138, 76),
    [System.Drawing.PointF]::new(138, 138), [System.Drawing.PointF]::new(128, 128),
    [System.Drawing.PointF]::new(118, 138)
))
$bBookmark.Dispose()

Save-Canvas $c 'logo.png'

# ============================================================
# 2) kitab.png (256x256) - warm parchment tile with a row of colourful book spines
# ============================================================
$c = New-Canvas 256 256
$g = $c.G

$grad = [System.Drawing.Drawing2D.LinearGradientBrush]::new([System.Drawing.Rectangle]::new(0, 0, 256, 256), (C 255 252 245), (C 240 233 218), [single]90)
Fill-Round $g (RectF 8 8 240 240) 40 $grad
$grad.Dispose()

$tile = RoundPath (RectF 8 8 240 240) 40
$g.SetClip($tile)

# shelf shadow + shelf bar
$bShelfShadow = [System.Drawing.SolidBrush]::new((C 24 38 32 30))
$g.FillEllipse($bShelfShadow, 36, 190, 184, 22)
$bShelfShadow.Dispose()
$bShelf = [System.Drawing.SolidBrush]::new((C 120 96 60))
Fill-Round $g (RectF 36 178 184 12) 6 $bShelf
$bShelf.Dispose()

function Spine([single]$x, [single]$y, [single]$w, [single]$h, $col, $band, $label) {
    $b = [System.Drawing.SolidBrush]::new($col)
    Fill-Round $g (RectF $x $y $w $h) 7 $b
    $b.Dispose()
    $bb = [System.Drawing.SolidBrush]::new($band)
    Fill-Round $g (RectF ($x + 3) ($y + 14) ($w - 6) 8) 3 $bb
    Fill-Round $g (RectF ($x + 3) ($y + $h - 26) ($w - 6) 8) 3 $bb
    $bl = [System.Drawing.SolidBrush]::new($label)
    Fill-Round $g (RectF ($x + ($w / 2) - 4) ($y + 36) 8 ($h - 76)) 4 $bl
    $bl.Dispose()
    $bb.Dispose()
}

Spine 48 84 42 96 (C 18 128 92) (C 224 176 74) (C 250 246 236)
Spine 96 58 46 122 (C 200 145 46) (C 250 246 236) (C 255 252 245)
Spine 148 76 40 104 (C 194 69 59) (C 250 246 236) (C 255 245 240)
Spine 194 96 30 84 (C 47 75 110) (C 224 176 74) (C 238 243 250)

# leaning little book in front
$g.TranslateTransform(66, 168)
$g.RotateTransform(-14)
$bLean = [System.Drawing.SolidBrush]::new((C 120 96 60))
Fill-Round $g (RectF -2 0 38 12) 4 $bLean
$bLean.Dispose()
$g.ResetTransform()

# small sparkle
$bStar = [System.Drawing.SolidBrush]::new((C 224 176 74 220))
$g.FillEllipse($bStar, 200, 46, 10, 10)
$g.FillEllipse($bStar, 182, 34, 5, 5)
$bStar.Dispose()

$g.ResetClip()
$tile.Dispose()
Save-Canvas $c 'kitab.png'

# ============================================================
# MENU / UI ICONS (48x48, white, transparent background; tinted at runtime)
# ============================================================
$white = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::White)

# --- menu_dashboard.png : 2x2 rounded tiles ---
$c = New-Canvas 48 48
$g = $c.G
Fill-Round $g (RectF 6 6 16 16) 4.5 $white
Fill-Round $g (RectF 26 6 16 16) 4.5 $white
Fill-Round $g (RectF 6 26 16 16) 4.5 $white
Fill-Round $g (RectF 26 26 16 16) 4.5 $white
Save-Canvas $c 'menu_dashboard.png'

# --- menu_books.png : open book outline ---
$c = New-Canvas 48 48
$g = $c.G
$pen = WhitePen 3
$pts = [System.Drawing.PointF[]]@(
    [System.Drawing.PointF]::new(24, 13), [System.Drawing.PointF]::new(7, 8),
    [System.Drawing.PointF]::new(7, 35), [System.Drawing.PointF]::new(24, 40),
    [System.Drawing.PointF]::new(41, 35), [System.Drawing.PointF]::new(41, 8),
    [System.Drawing.PointF]::new(24, 13), [System.Drawing.PointF]::new(24, 40)
)
$g.DrawLines($pen, $pts)
$pen.Dispose()
Save-Canvas $c 'menu_books.png'

# --- menu_readers.png : two people ---
$c = New-Canvas 48 48
$g = $c.G
$b2 = [System.Drawing.SolidBrush]::new((C 255 255 255 165))
$g.FillEllipse($b2, 28, 12, 12, 12)
Fill-Round $g (RectF 25 28 19 13) 6.5 $b2
$b2.Dispose()
$g.FillEllipse($white, 11, 10, 15, 15)
Fill-Round $g (RectF 5 28 27 15) 7.5 $white
Save-Canvas $c 'menu_readers.png'

# --- menu_loans.png : exchange arrows (verilis / qaytarma) ---
$c = New-Canvas 48 48
$g = $c.G
$pen = WhitePen 3.5
$g.DrawLines($pen, [System.Drawing.PointF[]]@(
    [System.Drawing.PointF]::new(9, 20), [System.Drawing.PointF]::new(9, 12),
    [System.Drawing.PointF]::new(37, 12), [System.Drawing.PointF]::new(31, 6)
))
Line $g $pen 37 12 31 18
$g.DrawLines($pen, [System.Drawing.PointF[]]@(
    [System.Drawing.PointF]::new(39, 28), [System.Drawing.PointF]::new(39, 36),
    [System.Drawing.PointF]::new(11, 36), [System.Drawing.PointF]::new(17, 30)
))
Line $g $pen 11 36 17 42
$pen.Dispose()
Save-Canvas $c 'menu_loans.png'

# --- menu_reports.png : bar chart ---
$c = New-Canvas 48 48
$g = $c.G
Fill-Round $g (RectF 8 26 8 14) 2.5 $white
Fill-Round $g (RectF 20 17 8 23) 2.5 $white
Fill-Round $g (RectF 32 8 8 32) 2.5 $white
$pen = WhitePen 3
Line $g $pen 6 42 42 42
$pen.Dispose()
Save-Canvas $c 'menu_reports.png'

# --- menu_about.png : info circle ---
$c = New-Canvas 48 48
$g = $c.G
$pen = WhitePen 3.5
$g.DrawEllipse($pen, 5, 5, 38, 38)
Line $g $pen 24 22 24 34
$b = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::White)
$g.FillEllipse($b, 21.5, 13, 5, 5)
$b.Dispose()
$pen.Dispose()
Save-Canvas $c 'menu_about.png'

# --- menu_logout.png : exit arrow ---
$c = New-Canvas 48 48
$g = $c.G
$pen = WhitePen 3.5
$g.DrawLines($pen, [System.Drawing.PointF[]]@(
    [System.Drawing.PointF]::new(22, 7), [System.Drawing.PointF]::new(9, 7),
    [System.Drawing.PointF]::new(9, 41), [System.Drawing.PointF]::new(22, 41)
))
Line $g $pen 20 24 41 24
Line $g $pen 33 15 42 24
Line $g $pen 33 33 42 24
$pen.Dispose()
Save-Canvas $c 'menu_logout.png'

# --- menu_backup.png : tray + down arrow ---
$c = New-Canvas 48 48
$g = $c.G
$pen = WhitePen 3.5
Line $g $pen 24 6 24 28
Line $g $pen 15 20 24 29
Line $g $pen 33 20 24 29
$g.DrawLines($pen, [System.Drawing.PointF[]]@(
    [System.Drawing.PointF]::new(7, 28), [System.Drawing.PointF]::new(7, 39),
    [System.Drawing.PointF]::new(41, 39), [System.Drawing.PointF]::new(41, 28)
))
$pen.Dispose()
Save-Canvas $c 'menu_backup.png'

# --- menu_clock.png : clock ---
$c = New-Canvas 48 48
$g = $c.G
$pen = WhitePen 3.5
$g.DrawEllipse($pen, 5, 5, 38, 38)
Line $g $pen 24 14 24 25
Line $g $pen 24 25 32 29
$pen.Dispose()
Save-Canvas $c 'menu_clock.png'

# --- menu_search.png : magnifier ---
$c = New-Canvas 48 48
$g = $c.G
$pen = WhitePen 3.5
$g.DrawEllipse($pen, 8, 8, 23, 23)
Line $g $pen 28 28 41 41
$pen.Dispose()
Save-Canvas $c 'menu_search.png'

# --- menu_plus.png : plus ---
$c = New-Canvas 48 48
$g = $c.G
$pen = WhitePen 4
Line $g $pen 24 8 24 40
Line $g $pen 8 24 40 24
$pen.Dispose()
Save-Canvas $c 'menu_plus.png'

# --- menu_return.png : return arrow (qaytar) ---
$c = New-Canvas 48 48
$g = $c.G
$pen = WhitePen 3.5
$g.DrawArc($pen, 9, 9, 30, 30, 300, 230)
Line $g $pen 9 9 9 21
Line $g $pen 9 9 21 9
$pen.Dispose()
Save-Canvas $c 'menu_return.png'

$white.Dispose()
Write-Host 'Images created:'
Get-ChildItem $out | Select-Object Name, Length | Format-Table -AutoSize
