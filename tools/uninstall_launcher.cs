using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("GXUST鐢佃垂鍔╂墜 鍗歌浇绋嬪簭")]
[assembly: AssemblyDescription("鍗歌浇 GXUST鐢佃垂鍔╂墜")]
[assembly: AssemblyCompany("smg123")]
[assembly: AssemblyProduct("GXUST鐢佃垂鍔╂墜")]
[assembly: AssemblyCopyright("smg123")]
[assembly: AssemblyFileVersion("1.1.0.0")]
[assembly: AssemblyVersion("1.1.0.0")]

internal static class UninstallLauncher
{
    private const string ProductCode = "{D9C3A7F2-4B61-4E08-9A5D-2F7C1E8B6D43}";

    [STAThread]
    private static void Main()
    {
        try
        {
            Process.Start(new ProcessStartInfo("msiexec.exe",
                "/x " + ProductCode) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show("鍗歌浇绋嬪簭鍚姩澶辫触锛歕\n" + ex.Message, "GXUST鐢佃垂鍔╂墜",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
