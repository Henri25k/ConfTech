$root = $PSScriptRoot
$file = Join-Path $root '.processes'
if (Test-Path -LiteralPath $file) {
    Get-Content -LiteralPath $file | ForEach-Object { Stop-Process -Id ([int]$_) -Force -ErrorAction SilentlyContinue }
    Remove-Item -LiteralPath $file -Force
    Write-Host 'Serviços ConfTech encerrados.'
} else { Write-Host 'Nenhum processo ConfTech registrado nesta pasta.' }
