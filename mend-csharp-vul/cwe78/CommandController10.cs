using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe78
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommandController10 : ControllerBase
    {
        [HttpPost("execute")]
        public IActionResult Execute([FromQuery] string command)
        {
            if (!string.IsNullOrEmpty(command))
            {
                try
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

                    return Ok("{\"message\":\"Command executed\"}");
                }
                catch (Exception e)
                {
                    return StatusCode(500, "{\"error\":\"An error occurred: " + e.Message + "\"}");
                }
            }
            else
            {
                return BadRequest("{\"error\":\"No command specified\"}");
            }
        }
    }
}
