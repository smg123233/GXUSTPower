using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("GXUST电费助手 安装程序")]
[assembly: AssemblyDescription("安装 GXUST电费助手")]
[assembly: AssemblyCompany("smg123")]
[assembly: AssemblyProduct("GXUST电费助手")]
[assembly: AssemblyCopyright("smg123")]
[assembly: AssemblyFileVersion("1.1.0.0")]
[assembly: AssemblyVersion("1.1.0.0")]

internal static class SetupLauncher
{
    [STAThread]
    private static void Main(string[] args)
    {
        bool silent = false;
        string launch = null;
        foreach (string arg in args)
        {
            if (arg.Equals("/S", StringComparison.OrdinalIgnoreCase) ||
                arg.Equals("/silent", StringComparison.OrdinalIgnoreCase) ||
                arg.Equals("/quiet", StringComparison.OrdinalIgnoreCase))
            {
                silent = true;
            }
            else if (arg.StartsWith("/LAUNCH=", StringComparison.OrdinalIgnoreCase))
            {
                launch = arg.Substring("/LAUNCH=".Length).Trim('"');
            }
        }
        try
        {
            string msi = ExtractMsi();
            if (silent)
            {
                RunSilent(msi, launch);
                return;
            }
            Process.Start(new ProcessStartInfo("msiexec.exe", "/i \"" + msi + "\"")
            {
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            if (silent)
            {
                WriteLog("安装程序启动失败：" + ex);
            }
            else
            {
                MessageBox.Show("安装程序启动失败：\\n" + ex.Message, "GXUST电费助手",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private static void RunSilent(string msi, string launch)
    {
        try
        {
            ProcessStartInfo start = new ProcessStartInfo(
                Path.Combine(Environment.SystemDirectory, "msiexec.exe"),
                "/i \"" + msi + "\" /qn /norestart");
            start.UseShellExecute = true;
            start.CreateNoWindow = true;
            using (Process process = Process.Start(start))
            {
                process.WaitForExit();
                int code = process.ExitCode;
                WriteLog("msiexec code=" + code);
                if (code != 0 && code != 3010)
                {
                    WriteLog("msiexec 返回 " + code);
                    StartApp(launch);
                    return;
                }
            }
            StartApp(launch);
        }
        finally
        {
            try { File.Delete(msi); } catch { }
        }
    }

    private static void StartApp(string launch)
    {
        try
        {
            string target = launch;
            if (String.IsNullOrEmpty(target) || !File.Exists(target))
            {
                target = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Programs", "GXUSTPower", "GXUSTPower.exe");
            }
            if (File.Exists(target))
            {
                Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
            }
        }
        catch (Exception ex)
        {
            WriteLog("启动程序失败：" + ex);
        }
    }

    private static void WriteLog(string message)
    {
        string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + message + "\r\n";
        try
        {
            File.AppendAllText(Path.Combine(Path.GetTempPath(), "GXUSTPowerUpdate.log"), line);
        }
        catch
        {
            try
            {
                File.AppendAllText(
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GXUSTPowerUpdate.log"), line);
            }
            catch { }
        }
    }

    private static string ExtractMsi()
    {
        Exception last = null;
        string[] dirs =
        {
            Path.Combine(Path.GetTempPath(), "GXUSTPowerSetup"),
            AppDomain.CurrentDomain.BaseDirectory
        };
        foreach (string dir in dirs)
        {
            try
            {
                Directory.CreateDirectory(dir);
                string msi = Path.Combine(dir,
                    "GXUSTPower-" + Guid.NewGuid().ToString("N") + ".msi");
                using (Stream stream = Assembly.GetExecutingAssembly()
                           .GetManifestResourceStream("GXUSTPower.msi"))
                {
                    if (stream == null) throw new InvalidOperationException("安装包资源缺失");
                    using (FileStream file = File.Create(msi))
                    {
                        stream.CopyTo(file);
                    }
                }
                return msi;
            }
            catch (Exception ex)
            {
                last = ex;
            }
        }
        throw new InvalidOperationException("无法释放安装包", last);
    }
}
