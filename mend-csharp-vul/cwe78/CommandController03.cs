using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe78
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommandController03 : ControllerBase
    {
        [HttpPost("execute")]
        public IActionResult Execute([FromQuery] string action)
        {
            try
            {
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
                    return StatusCode(500, "{\"error\":\"Unsupported system\"}");
                }

                processStartInfo.RedirectStandardOutput = true;
                processStartInfo.UseShellExecute = false;
                processStartInfo.CreateNoWindow = true;

                using (Process process = Process.Start(processStartInfo))
                {
                    process.WaitForExit();

                    return Ok("{\"message\":\"Command executed\"}");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, "{\"error\":\"" + ex.Message + "\"}");
            }
        }
    }
}
