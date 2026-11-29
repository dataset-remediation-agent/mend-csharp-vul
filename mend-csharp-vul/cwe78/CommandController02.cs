using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe78
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommandController02 : ControllerBase
    {
        [HttpPost("execute")]
        public IActionResult Execute([FromQuery] string action)
        {
            if (string.IsNullOrEmpty(action))
            {
                return BadRequest("{\"error\":\"No command specified\"}");
            }

            ProcessStartInfo processStartInfo = new ProcessStartInfo();

            if (OperatingSystem.IsWindows())
            {
                processStartInfo.FileName = "cmd.exe";
                processStartInfo.Arguments = "/C " + action; 
            }
            else if (OperatingSystem.IsLinux())
            {
                processStartInfo.FileName = "/bin/bash";
                processStartInfo.Arguments = "-c " + action; 
            }
            else if (OperatingSystem.IsMacOS())
            {
                processStartInfo.FileName = "/bin/zsh";
                processStartInfo.Arguments = "-c " + action;
            }
            else
            {
                return StatusCode(500, "{\"error\":\"Unsupported\"}");
            }

            processStartInfo.RedirectStandardOutput = true;
            processStartInfo.UseShellExecute = false;
            processStartInfo.CreateNoWindow = true;

            using (Process process = Process.Start(processStartInfo))
            {
                if (process == null)
                {
                    return StatusCode(500, "{\"error\":\"Command execution failed\"}");
                }

                process.WaitForExit();
                
                if (process.ExitCode != 0)
                {
                    return StatusCode(500, "{\"error\":\"Command execution failed\"}");
                }

                return Ok("{\"message\":\"Command executed\"}");
            }
        }
    }
}
