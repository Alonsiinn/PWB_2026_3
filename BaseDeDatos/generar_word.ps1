# Reconstruye el Word con el orden del ejemplo MaiTienda.
# Conserva la portada y el indice del documento original; reemplaza todo el cuerpo.

$ErrorActionPreference = "Stop"
$orig     = "C:\UAI\Desarrollo Web\Proyecto Pagina Web.docx"
$out      = "C:\UAI\Desarrollo Web\AFLOS Films - Informe Reorganizado.docx"
$dataTxt  = "C:\UAI\Desarrollo Web\PWB_2026-master\BaseDeDatos\word_content.txt"
$capDir   = "C:\UAI\Desarrollo Web\PWB_2026-master\Capturas"
$projRoot = "C:\UAI\Desarrollo Web\PWB_2026-master"

Copy-Item $orig $out -Force

# ---- Parsear el archivo de contenido (UTF-8) ----
$lines  = Get-Content $dataTxt -Encoding UTF8
$body   = New-Object System.Collections.ArrayList
$tables = New-Object System.Collections.Specialized.OrderedDictionary
$mode = ""; $curMarker = $null

foreach ($ln in $lines) {
    if ($ln.Trim() -eq "") { continue }
    if ($ln -eq "#TABLES") { $mode = "TABLES"; continue }
    if ($ln -eq "#BODY")   { $mode = "BODY";   continue }

    if ($mode -eq "TABLES") {
        if ($ln -like "T|*") {
            $p = $ln -split "\|"; $curMarker = $p[1]
            $tables[$curMarker] = @{ headers = ($p[2] -split ";"); rows = (New-Object System.Collections.ArrayList) }
        }
        elseif ($ln -eq "E") { $curMarker = $null }
        elseif ($ln -like "R|*") { [void]$tables[$curMarker].rows.Add( ($ln.Substring(2) -split ";") ) }
    }
    elseif ($mode -eq "BODY") {
        $p = $ln -split "\|", 3
        $blk = @{ Type = $p[0]; A = $(if ($p.Count -gt 1) { $p[1] } else { "" }); B = $(if ($p.Count -gt 2) { $p[2] } else { "" }) }
        [void]$body.Add($blk)
    }
}

# ---- Abrir Word ----
$word = New-Object -ComObject Word.Application
$word.Visible = $false
$word.DisplayAlerts = 0
$BULLET = [char]0x2022

try {
    $doc = $word.Documents.Open($out)

    $styH1 = $doc.Styles.Item(-2)
    $styH2 = $doc.Styles.Item(-3)
    $styH3 = $doc.Styles.Item(-4)
    $styP  = $doc.Styles.Item(-1)

    # ---- Borrar el cuerpo viejo (desde el primer Titulo 1 hasta el final) ----
    $startPara = $null
    foreach ($p in $doc.Paragraphs) {
        if ($p.Range.ParagraphStyle.NameLocal -like "T*tulo 1") { $startPara = $p; break }
    }
    if ($startPara -ne $null) {
        $rng = $doc.Range($startPara.Range.Start, $doc.Content.End)
        $rng.Delete()
    }

    # ---- Reconstruir el cuerpo al final del documento ----
    $sel = $word.Selection
    $sel.EndKey(6) | Out-Null   # wdStory

    foreach ($b in $body) {
        switch ($b.Type) {
            "H1"   { $sel.Style = $styH1; $sel.TypeText($b.A); $sel.TypeParagraph() }
            "H2"   { $sel.Style = $styH2; $sel.TypeText($b.A); $sel.TypeParagraph() }
            "H3"   { $sel.Style = $styH3; $sel.TypeText($b.A); $sel.TypeParagraph() }
            "P"    { $sel.Style = $styP;  $sel.TypeText($b.A); $sel.TypeParagraph() }
            "B"    { $sel.Style = $styP;  $sel.TypeText($BULLET + "  " + $b.A); $sel.TypeParagraph() }
            "MARK" { $sel.Style = $styP;  $sel.TypeText("[[" + $b.A + "]]"); $sel.TypeParagraph() }
            "IMG"  {
                $imgPath = Join-Path $capDir $b.A
                if (Test-Path $imgPath) {
                    $sel.Style = $styP
                    $sel.ParagraphFormat.Alignment = 1
                    $shape = $sel.InlineShapes.AddPicture($imgPath)
                    $shape.LockAspectRatio = -1
                    $shape.Width = 450
                    $sel.TypeParagraph()
                    $sel.Font.Italic = $true; $sel.Font.Size = 9
                    $sel.TypeText($b.B)
                    $sel.Font.Italic = $false; $sel.Font.Size = 11
                    $sel.TypeParagraph()
                    $sel.ParagraphFormat.Alignment = 0
                }
            }
            "CODE" {
                $codePath = Join-Path $projRoot $b.B
                $sel.Style = $styH3
                $sel.TypeText($b.A)
                $sel.TypeParagraph()
                if (Test-Path $codePath) {
                    $raw = Get-Content $codePath -Raw -Encoding UTF8
                    $raw = $raw -replace "`t", "    "
                    $raw = $raw -replace "`r`n", "`n"
                    $code = $raw -replace "`n", [char]11
                    $sel.Style = $styP
                    $sel.Font.Name = "Consolas"; $sel.Font.Size = 8.5
                    $sel.TypeText($code)
                    $sel.Font.Size = 11
                    $sel.TypeParagraph()
                }
            }
        }
    }

    # ---- Construir las tablas en los marcadores ----
    foreach ($marker in $tables.Keys) {
        $rng = $doc.Content
        $ft = $rng.Find
        $ft.ClearFormatting(); $ft.Forward = $true; $ft.Wrap = 0
        $ft.Text = "[[" + $marker + "]]"
        if ($ft.Execute()) {
            $rng.Text = ""
            $headers = $tables[$marker].headers
            $rows = $tables[$marker].rows
            $nCols = $headers.Count
            $tbl = $doc.Tables.Add($rng, $rows.Count + 1, $nCols)
            $tbl.Borders.Enable = $true
            for ($c = 0; $c -lt $nCols; $c++) { $tbl.Cell(1, $c + 1).Range.Text = $headers[$c] }
            $tbl.Rows.Item(1).Range.Bold = $true
            for ($r = 0; $r -lt $rows.Count; $r++) {
                $cells = $rows[$r]
                for ($c = 0; $c -lt $nCols; $c++) {
                    $val = if ($c -lt $cells.Count) { $cells[$c] } else { "" }
                    $tbl.Cell($r + 2, $c + 1).Range.Text = $val
                }
            }
            try { $tbl.AutoFitBehavior(2) } catch {}
        }
    }

    # ---- Actualizar el indice ----
    if ($doc.TablesOfContents.Count -gt 0) { $doc.TablesOfContents.Item(1).Update() }

    $doc.Save()
    $doc.Close()
    Write-Output "OK: documento regenerado en $out"
}
catch {
    Write-Output ("ERROR: " + $_.Exception.Message)
}
finally {
    $word.Quit()
    [System.Runtime.Interopservices.Marshal]::ReleaseComObject($word) | Out-Null
}
