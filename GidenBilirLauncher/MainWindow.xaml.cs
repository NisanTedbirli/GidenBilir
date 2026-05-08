using System.Diagnostics;
using System.Net.Http;
using System.Windows;
using Microsoft.Web.WebView2.Core;

namespace GidenBilirLauncher;

public partial class MainWindow : Window
{
    private Process? _backendProcess;

    private const string BackendExe = @"C:\Users\HP Victus\OneDrive\Desktop\projelerim\Perspektif\backend\Perspektif.API\publish\Perspektif.API.exe";
    private const string AppUrl     = "http://localhost:5000";

    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await StartupAsync();
    }

    private async Task StartupAsync()
    {
        try
        {
            SetStatus("Giden Bilir başlatılıyor...");
            KillExisting();
            _backendProcess = StartExe(BackendExe);

            SetStatus("Sunucu hazırlanıyor...");
            await WaitForServer(AppUrl, maxSeconds: 90);

            SetStatus("Yükleniyor...");

            // Her açılışta temiz cache ile başlat
            var userDataDir = System.IO.Path.Combine(AppContext.BaseDirectory, "WebView2Data");
            var env = await CoreWebView2Environment.CreateAsync(null, userDataDir);
            await WebView.EnsureCoreWebView2Async(env);

            WebView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            WebView.CoreWebView2.Settings.AreDevToolsEnabled = false;

            // Önbelleği temizle → her zaman güncel dosyalar yüklensin
            await WebView.CoreWebView2.CallDevToolsProtocolMethodAsync(
                "Network.setCacheDisabled", "{\"cacheDisabled\": true}");
            await WebView.CoreWebView2.CallDevToolsProtocolMethodAsync(
                "Network.clearBrowserCache", "{}");

            WebView.Source = new Uri(AppUrl);
        }
        catch (Exception ex)
        {
            SetStatus($"Hata: {ex.Message}");
        }
    }

    private static void KillExisting()
    {
        try
        {
            foreach (var p in Process.GetProcessesByName("Perspektif.API"))
                p.Kill(entireProcessTree: true);
        }
        catch { }
    }

    private static Process StartExe(string exePath)
    {
        var psi = new ProcessStartInfo
        {
            FileName         = exePath,
            WorkingDirectory = System.IO.Path.GetDirectoryName(exePath)!,
            CreateNoWindow   = true,
            UseShellExecute  = false,
            WindowStyle      = ProcessWindowStyle.Hidden,
        };
        return Process.Start(psi)!;
    }

    private static async Task WaitForServer(string url, int maxSeconds)
    {
        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
        var deadline = DateTime.UtcNow.AddSeconds(maxSeconds);
        while (DateTime.UtcNow < deadline)
        {
            try
            {
                var resp = await client.GetAsync(url);
                if ((int)resp.StatusCode < 500) return;
            }
            catch { }
            await Task.Delay(1500);
        }
        throw new Exception("Sunucu başlamadı.");
    }

    private void SetStatus(string msg) =>
        Dispatcher.Invoke(() => StatusText.Text = msg);

    private void WebView_NavigationCompleted(object sender,
        CoreWebView2NavigationCompletedEventArgs e)
    {
        Dispatcher.Invoke(() =>
        {
            LoadingPanel.Visibility = Visibility.Collapsed;
            WebView.Visibility      = Visibility.Visible;
        });
    }

    private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        try { _backendProcess?.Kill(entireProcessTree: true); } catch { }
        try { KillExisting(); } catch { }
    }
}
