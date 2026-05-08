@echo off
title Giden Bilir - Baslatiliyor...

echo ========================================
echo   Giden Bilir uygulamasi baslatiliyor
echo ========================================
echo.

:: Backend'i ayrı pencerede başlat
echo [1/2] Backend API baslatiliyor...
start "Giden Bilir - Backend" cmd /k "cd /d "%~dp0backend\Perspektif.API" && dotnet run"

:: 3 saniye bekle (backend başlasın)
echo Bekleniyor...
timeout /t 3 /nobreak >nul

:: Web uygulamasını ayrı pencerede başlat
echo [2/2] Web uygulamasi baslatiliyor...
start "Giden Bilir - Web" cmd /k "cd /d "%~dp0mobile\perspektif" && npx expo start --web"

:: 5 saniye bekle sonra tarayıcıyı aç
echo Tarayici aciliyor...
timeout /t 5 /nobreak >nul
start "" "http://localhost:19006"

echo.
echo Uygulama acildi! Tarayicinizda gozukmuyorsa:
echo   http://localhost:19006
echo.
