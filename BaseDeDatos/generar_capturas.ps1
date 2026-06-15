# Genera capturas de pantalla del sitio (paginas publicas y con login) usando Edge headless.
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing
$base = "http://localhost:50777"

# Recorta el espacio vacio inferior de la captura (fondo oscuro 15,17,21)
function Crop-Bottom($path, $margin) {
    $bmp = New-Object System.Drawing.Bitmap($path)
    $w = $bmp.Width; $h = $bmp.Height
    $last = 0
    for ($y = $h - 1; $y -ge 0; $y -= 2) {
        $content = $false
        for ($x = 0; $x -lt $w; $x += 16) {
            $px = $bmp.GetPixel($x, $y)
            if ([math]::Abs($px.R - 15) -gt 14 -or [math]::Abs($px.G - 17) -gt 14 -or [math]::Abs($px.B - 21) -gt 14) { $content = $true; break }
        }
        if ($content) { $last = $y; break }
    }
    $newH = [math]::Min($h, $last + $margin)
    if ($newH -lt 60) { $bmp.Dispose(); return }
    $rect = New-Object System.Drawing.Rectangle(0, 0, $w, $newH)
    $crop = $bmp.Clone($rect, $bmp.PixelFormat)
    $bmp.Dispose()
    $crop.Save($path)
    $crop.Dispose()
}
$edge = @("C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
          "C:\Program Files\Microsoft\Edge\Application\msedge.exe") |
        Where-Object { Test-Path $_ } | Select-Object -First 1
$outDir = "C:\UAI\Desarrollo Web\PWB_2026-master\Capturas"
$tmpDir = Join-Path $env:TEMP "aflos_caps"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
New-Item -ItemType Directory -Force -Path $tmpDir | Out-Null

function Hidden($html, $n) { if ($html -match "name=`"$n`"[^>]*value=`"([^`"]*)`"") { return $matches[1] } return "" }

function Login-Role($base, $user, $pass) {
    $lg = Invoke-WebRequest "$base/login.aspx" -SessionVariable s -UseBasicParsing
    $form = @{
        "__VIEWSTATE"          = (Hidden $lg.Content "__VIEWSTATE")
        "__VIEWSTATEGENERATOR" = (Hidden $lg.Content "__VIEWSTATEGENERATOR")
        "__EVENTVALIDATION"    = (Hidden $lg.Content "__EVENTVALIDATION")
        "txtUsername"          = $user
        "txtPassword"          = $pass
        "btnEnviar"            = "Loguearse"
    }
    try { Invoke-WebRequest "$base/login.aspx" -Method Post -Body $form -WebSession $s -UseBasicParsing -MaximumRedirection 0 | Out-Null } catch {}
    return $s
}

# CSS para incrustar en cada captura
$css = (Invoke-WebRequest "$base/Estilos/custom.css" -UseBasicParsing).Content

# Sesiones por rol
$sAdmin   = Login-Role $base "admin"   "admin123"
$sCliente = Login-Role $base "cliente" "cliente123"
$sCreador = Login-Role $base "creador" "creador123"

# Lista de capturas: nombre archivo, pagina, sesion (null = anonimo)
$paginas = @(
    @{ N = "01_login";          U = "login.aspx";          S = $null },
    @{ N = "02_servicios";      U = "servicios.aspx";      S = $null },
    @{ N = "03_registro";       U = "registro.aspx";       S = $null },
    @{ N = "04_inicio_admin";   U = "default.aspx";        S = $sAdmin },
    @{ N = "05_reservar";       U = "reservar.aspx";       S = $sCliente },
    @{ N = "06_misreservas";    U = "misreservas.aspx";    S = $sCliente },
    @{ N = "07_gestionreservas";U = "gestionreservas.aspx";S = $sAdmin },
    @{ N = "08_misasignaciones";U = "misasignaciones.aspx";S = $sCreador },
    @{ N = "09_bitacora";       U = "bitacora.aspx";       S = $sAdmin },
    @{ N = "10_configuracion";  U = "configuracion.aspx";  S = $sAdmin }
)

foreach ($p in $paginas) {
    # Traer el HTML renderizado (decodificando como UTF-8 desde los bytes crudos)
    if ($p.S) { $resp = Invoke-WebRequest "$base/$($p.U)" -WebSession $p.S -UseBasicParsing }
    else      { $resp = Invoke-WebRequest "$base/$($p.U)" -UseBasicParsing }
    $bytes = $resp.RawContentStream.ToArray()
    $html = [System.Text.Encoding]::UTF8.GetString($bytes)

    # Incrustar el CSS (reemplazar el <link ... custom.css ...>)
    $html = [regex]::Replace($html, "<link[^>]*custom\.css[^>]*>", "<style>`r`n$css`r`n</style>")

    # Guardar HTML temporal
    $tmpHtml = Join-Path $tmpDir ($p.N + ".html")
    Set-Content -Path $tmpHtml -Value $html -Encoding UTF8

    # Capturar con Edge headless
    $png = Join-Path $outDir ($p.N + ".png")
    if (Test-Path $png) { Remove-Item $png -Force }
    $fileUri = ([System.Uri]$tmpHtml).AbsoluteUri
    $argline = "--headless=new --disable-gpu --hide-scrollbars --force-device-scale-factor=1 --window-size=1366,1500 --default-background-color=0f1115ff --screenshot=`"$png`" `"$fileUri`""
    $proc = Start-Process -FilePath $edge -ArgumentList $argline -PassThru -WindowStyle Hidden
    if (-not $proc.WaitForExit(25000)) { $proc.Kill() }

    Start-Sleep -Milliseconds 300
    if (Test-Path $png) {
        Crop-Bottom $png 28
        $kb = [math]::Round((Get-Item $png).Length / 1KB, 1)
        Write-Output ("{0,-22} -> {1} ({2} KB)" -f $p.U, ($p.N + ".png"), $kb)
    } else {
        Write-Output ("{0,-22} -> ERROR: no se genero la imagen" -f $p.U)
    }
}

Write-Output "Capturas en: $outDir"
