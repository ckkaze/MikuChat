using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using OpenAI_API;

namespace AIChat.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ChatGPTController : ControllerBase
    {
        private static readonly string AccessToken = @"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";
        private static readonly string Organization = @"org-LM4DIBAd5BBzbKmlz6BvJR10";  //KazeChiu

        private readonly ILogger<ChatGPTController> _logger;

        public ChatGPTController(ILogger<ChatGPTController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] string postdata)
        {
            AIChat.Models.ChatGPTUtility ChatGPTUtility = new AIChat.Models.ChatGPTUtility();
            DebugLog(DateTime.UtcNow.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss ") + "ChatGPT POST Data=" + postdata);

            //dynamic input = JObject.Parse(postdata) as dynamic;
            //string text = (string)input.text ?? "";
            string text = postdata;
            OpenAIAPI api = new OpenAIAPI(new APIAuthentication(AccessToken, Organization));

            var result = await api.Chat.CreateChatCompletionAsync(text);
            //var response = ChatGPTUtility.ParsingResponse(result);
            DebugLog(DateTime.UtcNow.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss ") + "ChatGPT Response Data=" + result);
            
            await Task.CompletedTask;
            return Ok(result);
        }

        private void DebugLog(string Data)
        {
            try
            {
                //檔案若不存在則Create
                string DebugLogFile = @"C:\CyberCArd\AIChat\Log\ChatGPT.txt";
                if (!System.IO.File.Exists(DebugLogFile))
                {
                    System.IO.FileStream create = new System.IO.FileStream(DebugLogFile, System.IO.FileMode.Create, System.IO.FileAccess.Write, System.IO.FileShare.None);
                    create.Close();
                }
                //寫入檔案Append
                System.IO.FileStream fs = new System.IO.FileStream(DebugLogFile, System.IO.FileMode.Append, System.IO.FileAccess.Write, System.IO.FileShare.None);
                using (System.IO.StreamWriter sr = new System.IO.StreamWriter(fs))
                {
                    sr.WriteLine(DateTime.UtcNow.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss ") + Data);
                    sr.Close();
                }
                fs.Close();
            }
            catch (Exception)
            {
                return;
            }

        }
        
    }
}
