# Expõe a SmartSearchApi (localhost:8080) via ngrok.
# Uso:
#   1. ngrok config add-authtoken <SEU_TOKEN>   # só uma vez
#   2. .\scripts\start-ngrok.ps1

param(
  [int]$Port = 8080,
  [string]$ConfigPath = (Join-Path $PSScriptRoot "..\ngrok.yml")
)

$ErrorActionPreference = "Stop"

function Get-NgrokPath {
  $cmd = Get-Command ngrok -ErrorAction SilentlyContinue
  if ($cmd) { return $cmd.Source }
  throw "ngrok não encontrado. Instale: winget install Ngrok.Ngrok"
}

function Test-LocalApi {
  param([int]$LocalPort)
  try {
    $tcp = Test-NetConnection -ComputerName localhost -Port $LocalPort -WarningAction SilentlyContinue
    return $tcp.TcpTestSucceeded
  } catch {
    return $false
  }
}

function Get-NgrokPublicUrl {
  param([int]$Retries = 20)

  for ($i = 0; $i -lt $Retries; $i++) {
    Start-Sleep -Seconds 1
    try {
      $tunnels = Invoke-RestMethod -Uri "http://127.0.0.1:4040/api/tunnels" -TimeoutSec 3
      $https = $tunnels.tunnels | Where-Object { $_.public_url -like "https://*" } | Select-Object -First 1
      if ($https) { return $https.public_url }
    } catch {
      # API do ngrok ainda não subiu
    }
  }

  return $null
}

$ngrok = Get-NgrokPath

if (-not (Test-LocalApi -LocalPort $Port)) {
  Write-Warning "Nada respondendo em localhost:$Port. Suba a API (k8s ou dotnet run) antes do túnel."
}

Write-Host "Iniciando ngrok na porta $Port..." -ForegroundColor Cyan
Write-Host "Painel local: http://127.0.0.1:4040" -ForegroundColor DarkGray

$ngrokArgs = @("start", "--config", $ConfigPath, "smart-search-api")

if ($env:NGROK_AUTHTOKEN) {
  $ngrokArgs = @("--authtoken", $env:NGROK_AUTHTOKEN) + $ngrokArgs
}

Start-Process -FilePath $ngrok -ArgumentList $ngrokArgs -WindowStyle Normal | Out-Null

$publicUrl = Get-NgrokPublicUrl

if ($publicUrl) {
  Write-Host ""
  Write-Host "API pública:" -ForegroundColor Green
  Write-Host "  $publicUrl" -ForegroundColor White
  Write-Host ""
  Write-Host "Endpoint de teste:" -ForegroundColor Green
  Write-Host "  POST $publicUrl/api/v1/medhub/smart-search" -ForegroundColor White
  Write-Host ""
  Write-Host "Vercel (Environment Variable):" -ForegroundColor Yellow
  Write-Host "  VITE_API_BASE_URL = $publicUrl" -ForegroundColor White
  Write-Host ""
  Write-Host "Mantenha esta janela do ngrok aberta enquanto o chefe testar." -ForegroundColor DarkGray
} else {
  Write-Host ""
  Write-Host "ngrok iniciado. Abra http://127.0.0.1:4040 para ver a URL pública." -ForegroundColor Yellow
  Write-Host "Se falhou, configure o token:" -ForegroundColor Yellow
  Write-Host "  ngrok config add-authtoken <TOKEN>" -ForegroundColor White
  Write-Host "  https://dashboard.ngrok.com/get-started/your-authtoken" -ForegroundColor DarkGray
}
