using System.Diagnostics;

namespace mend_csharp_vul.cwe78
{
    public class CommandExecutor
    {
        public static void Execute(string command)
        {
            ProcessStartInfo processStartInfo = new ProcessStartInfo();

            if (OperatingSystem.IsWindows())
            {
                processStartInfo.FileName = "cmd.exe";
                processStartInfo.Arguments = "/C " + command;
            }
            else if (OperatingSystem.IsLinux())
            {
                processStartInfo.FileName = "/bin/bash";
                processStartInfo.Arguments = "-c " + command;
            }
            else if (OperatingSystem.IsMacOS())
            {
                processStartInfo.FileName = "/bin/zsh";
                processStartInfo.Arguments = "-c " + command;
            }
            else
            {
                throw new PlatformNotSupportedException("Unsuported system.");
            }

            processStartInfo.RedirectStandardOutput = true;
            processStartInfo.UseShellExecute = false;
            processStartInfo.CreateNoWindow = true;

            using (Process process = Process.Start(processStartInfo))
            {
                process.WaitForExit();
            }
        }
    }
}
