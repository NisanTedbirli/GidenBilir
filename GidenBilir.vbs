Dim WshShell
Set WshShell = CreateObject("WScript.Shell")

Dim backendDir, webDir
backendDir = "C:\Users\HP Victus\OneDrive\Desktop\projelerim\Perspektif\backend\Perspektif.API"
webDir     = "C:\Users\HP Victus\OneDrive\Desktop\projelerim\Perspektif\mobile\perspektif"

' Backend başlat — terminal yok (0 = gizli)
WshShell.Run "cmd /c cd /d """ & backendDir & """ && dotnet run", 0, False

' Expo web başlat — terminal yok
WshShell.Run "cmd /c cd /d """ & webDir & """ && npx expo start --web", 0, False

' 10 saniye bekle (backend + expo ayağa kalksın)
WScript.Sleep 10000

' Tarayıcıyı aç
WshShell.Run "http://localhost:19006"
