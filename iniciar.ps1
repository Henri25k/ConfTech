$root = $PSScriptRoot
$apiProject = '"' + (Join-Path $root 'src\ConfTech.Api\ConfTech.Api.csproj') + '"'
$webProject = '"' + (Join-Path $root 'src\ConfTech.Web\ConfTech.Web.csproj') + '"'
$mobileProject = '"' + (Join-Path $root 'src\ConfTech.Mobile\ConfTech.Mobile.csproj') + '"'
$api = Start-Process dotnet -ArgumentList @('run','--project',$apiProject) -PassThru -WindowStyle Hidden
$web = Start-Process dotnet -ArgumentList @('run','--project',$webProject,'--','--urls','http://localhost:5081') -PassThru -WindowStyle Hidden
$mobile = Start-Process dotnet -ArgumentList @('run','--project',$mobileProject,'--','--urls','http://0.0.0.0:5082') -PassThru -WindowStyle Hidden
@($api.Id,$web.Id,$mobile.Id) | Set-Content -LiteralPath (Join-Path $root '.processes')
Start-Sleep -Seconds 3
Start-Process 'http://localhost:5081'
Write-Host 'ConfTech iniciado:'
Write-Host 'Painel da empresa: http://localhost:5081'
Write-Host 'App de pedidos:    http://0.0.0.0:5082'
Write-Host 'API:               http://localhost:5080'
Write-Host 'Para encerrar os serviços, execute .\encerrar.ps1.'

