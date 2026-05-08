# Giden Bilir — Güncelleme Scripti
# Çalıştırmak için: PowerShell'de sağ tık → "PowerShell ile Çalıştır"

$base = "C:\Users\HP Victus\OneDrive\Desktop\projelerim\Perspektif"
$backendDir = "$base\backend\Perspektif.API"
$mobileDir  = "$base\mobile\perspektif"
$publishDir = "$backendDir\publish"

Write-Host "=== Giden Bilir Güncelleniyor ===" -ForegroundColor Cyan

# 1. Çalışan süreçleri kapat
Write-Host "`n[1/5] Çalışan süreçler kapatılıyor..." -ForegroundColor Yellow
Start-Process "taskkill" -ArgumentList "/F /IM Perspektif.API.exe" -NoNewWindow -Wait 2>$null
Start-Process "taskkill" -ArgumentList "/F /IM GidenBilirLauncher.exe" -NoNewWindow -Wait 2>$null
Start-Sleep -Seconds 2

# 2. Backend publish
Write-Host "`n[2/5] Backend derleniyor..." -ForegroundColor Yellow
Set-Location $backendDir
$result = dotnet publish -c Release -o publish --no-self-contained 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "HATA: Backend derlenemedi!" -ForegroundColor Red
    $result | Select-Object -Last 5
    Read-Host "Enter'a bas çıkmak için"
    exit 1
}
Write-Host "Backend hazır." -ForegroundColor Green

# 3. Eski DB sil (yeni milliyet/ülke verileri için)
$dbPath = "$publishDir\perspektif.db"
if (Test-Path $dbPath) {
    Remove-Item $dbPath -Force
    Write-Host "Veritabanı sıfırlandı (yeni veriler gelecek)." -ForegroundColor Gray
}

# 4. Web build
Write-Host "`n[3/5] Web uygulaması derleniyor..." -ForegroundColor Yellow
Set-Location $mobileDir
$result = npx expo export --platform web 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "HATA: Web derlenemedi!" -ForegroundColor Red
    $result | Select-Object -Last 5
    Read-Host "Enter'a bas çıkmak için"
    exit 1
}
Write-Host "Web uygulaması hazır." -ForegroundColor Green

# 5. Web dosyalarını kopyala
Write-Host "`n[4/5] Dosyalar kopyalanıyor..." -ForegroundColor Yellow
$wwwroot = "$publishDir\wwwroot"
New-Item -ItemType Directory -Path $wwwroot -Force | Out-Null
Copy-Item -Path "$mobileDir\dist\*" -Destination $wwwroot -Recurse -Force
Write-Host "wwwroot güncellendi." -ForegroundColor Green

# 6. Launcher'ı derle
Write-Host "`n[5/5] Launcher derleniyor..." -ForegroundColor Yellow
Set-Location "$base\GidenBilirLauncher"
$result = dotnet build 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "HATA: Launcher derlenemedi!" -ForegroundColor Red
    exit 1
}
Write-Host "Launcher hazır." -ForegroundColor Green

Write-Host "`n=== GÜNCELLEME TAMAMLANDI ===" -ForegroundColor Cyan
Write-Host "Masaüstündeki 'Giden Bilir' kısayoluna çift tıklayabilirsin." -ForegroundColor White
Read-Host "`nEnter'a bas çıkmak için"
