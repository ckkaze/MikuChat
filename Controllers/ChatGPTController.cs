using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MikuChat.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace MikuChat.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatGPTController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ChatGPTController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private string AccessToken => _configuration["ChatGPT:AccessToken"] ?? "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";
        private string Organization => _configuration["ChatGPT:Organization"] ?? "org-LM4DIBAd5BBzbKmlz6BvJR10";

        [HttpPost("chat")]
        public async Task<IActionResult> Chat()
        {
            try
            {
                string postData;
                using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    postData = await reader.ReadToEndAsync();
                }

                DebugLog("ChatGPT POST Data=" + postData);

                ChatGPTUtility chatGPTUtility = new ChatGPTUtility();

                //剖析JSON
                dynamic input = JObject.Parse(postData);
                string text = (string)input.text ?? "";
                
                string result = await chatGPTUtility.CreateChatCompletionsAsync(AccessToken, Organization, text);
                var response = chatGPTUtility.ParsingResponse(result);
                
                DebugLog("ChatGPT Response Data=" + JsonConvert.SerializeObject(response));

                return Ok(response);
            }
            catch (Exception ex)
            {
                DebugLog("Catch Exception: " + ex.Message);
                return Ok(); // Keep legacy behavior where it returns Ok() even on catch
            }
        }

        private void DebugLog(string Data)
        {
            try
            {
                string logDir = Path.Combine(AppContext.BaseDirectory, "Log");
                if (!Directory.Exists(logDir))
                {
                    Directory.CreateDirectory(logDir);
                }
                string DebugLogFile = Path.Combine(logDir, "ChatGPT.txt");
                
                using (var fs = new FileStream(DebugLogFile, FileMode.Append, FileAccess.Write, FileShare.None))
                using (StreamWriter sr = new StreamWriter(fs))
                {
                    sr.WriteLine(DateTime.UtcNow.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss ") + Data);
                }
            }
            catch (Exception)
            {
                return;
            }
        }
    }
}
