using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe78
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommandController04 : ControllerBase
    {
        private void ExecuteCommand(string command)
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
                throw new PlatformNotSupportedException("Sistema operacional não suportado.");
            }

            processStartInfo.RedirectStandardOutput = true;
            processStartInfo.UseShellExecute = false;
            processStartInfo.CreateNoWindow = true;

            using (Process process = Process.Start(processStartInfo))
            {
                process.WaitForExit();
            }
        }

        [HttpPost("execute")]
        public IActionResult Execute([FromQuery] string action)
        {
            ExecuteCommand(action);  
            return Ok("{\"message\":\"Command executed\"}");
        }
    }
}
