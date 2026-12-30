# Posteri A2 boyutunda, baskıya hazır PDF'e dönüştürür (Microsoft Edge ile).
# Kullanım: Bu dosyaya sağ tıklayıp "PowerShell ile çalıştır" deyin
#           ya da PowerShell'de:  .\PDF_OLUSTUR.ps1
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$html = Join-Path $here "poster.html"
$pdf  = Join-Path $here "HaliSaha_Poster_A2.pdf"

$edge = @(
  "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe",
  "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $edge) { Write-Host "Microsoft Edge bulunamadı." -ForegroundColor Red; exit 1 }

$uri = ([System.Uri]$html).AbsoluteUri
$tmp = Join-Path $env:TEMP ("poster_edge_" + [guid]::NewGuid())
& $edge --headless=new --disable-gpu --no-first-run --user-data-dir="$tmp" `
        --no-pdf-header-footer --virtual-time-budget=5000 `
        --print-to-pdf="$pdf" $uri | Out-Null
Start-Sleep -Seconds 1
Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue

if (Test-Path $pdf) { Write-Host "PDF oluşturuldu: $pdf" -ForegroundColor Green }
else { Write-Host "PDF oluşturulamadı." -ForegroundColor Red }
