using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace mend_csharp_vul.cwe78
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommandController09 : ControllerBase
    {
        [HttpPost("execute")]
        public IActionResult Execute([FromQuery] string command)
        {
            try
            {
                string userCommand = command;

                if (string.IsNullOrEmpty(userCommand))
                {
                    return BadRequest("{\"error\":\"No command specified\"}");
                }

                ProcessStartInfo processStartInfo = new ProcessStartInfo();

                if (OperatingSystem.IsWindows())
                {
                    processStartInfo.FileName = "cmd.exe";
                    processStartInfo.Arguments = "/C " + userCommand;
                }
                else if (OperatingSystem.IsLinux())
                {
                    processStartInfo.FileName = "/bin/bash";
                    processStartInfo.Arguments = "-c " + userCommand;
                }
                else if (OperatingSystem.IsMacOS())
                {
                    processStartInfo.FileName = "/bin/zsh";
                    processStartInfo.Arguments = "-c " + userCommand;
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
    }
}
