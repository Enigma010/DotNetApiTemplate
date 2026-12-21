param(
  [string]$Url = "https://localhost:7035",
  [int]$TimeoutSeconds = 30
)

$deadline = (Get-Date).AddSeconds($TimeoutSeconds)
while ((Get-Date) -lt $deadline) {
  try {
    $null = Invoke-WebRequest -Uri $Url -Method Head -SkipCertificateCheck -TimeoutSec 2 -ErrorAction Stop
    break
  } catch {
    Start-Sleep -Milliseconds 500
  }
}

Start-Process $Url
