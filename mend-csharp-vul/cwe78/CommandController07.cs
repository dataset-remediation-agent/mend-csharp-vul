using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe78
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommandController07 : ControllerBase
    {
        private string GetCommand(string command)
        {
            return command;
        }

        [HttpPost("execute")]
        public IActionResult Execute([FromQuery] string command) 
        {
            string cmd = GetCommand(command); 

            ProcessStartInfo processStartInfo = new ProcessStartInfo();

            if (OperatingSystem.IsWindows())
            {
                processStartInfo.FileName = "cmd.exe";
                processStartInfo.Arguments = "/C " + cmd;
            }
            else if (OperatingSystem.IsLinux())
            {
                processStartInfo.FileName = "/bin/bash";
                processStartInfo.Arguments = "-c " + cmd;
            }
            else if (OperatingSystem.IsMacOS())
            {
                processStartInfo.FileName = "/bin/zsh";
                processStartInfo.Arguments = "-c " + cmd;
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

            return Ok("{\"message\":\"Command executed\"}");
        }
    }
}
