using MikuChat.Models;
using MikuChat.Utility;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Web.Http;

namespace MikuChat.Controllers
{
    public class ChatGPTController : ApiController
    {
        protected string AccessToken = @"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";
        protected const string Organization = @"org-LM4DIBAd5BBzbKmlz6BvJR10";  //KazeChiu
        
        [HttpPost,ActionName("chat")]
        public IHttpActionResult Chat()
        {
            try
            {
                string postData = Request.Content.ReadAsStringAsync().Result;

                DebugLog(DateTime.UtcNow.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss ") + "ChatGPT POST Data=" + postData);

                MikuChat.Models.ChatGPTUtility ChatGPTUtility = new MikuChat.Models.ChatGPTUtility();

                //剖析JSON
                dynamic input = JObject.Parse(postData) as dynamic;
                string text = (string)input.text ?? "";
                string result = ChatGPTUtility.CreateChatCompletions(AccessToken, Organization, text);
                var response = ChatGPTUtility.ParsingResponse(result);
                DebugLog(DateTime.UtcNow.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss ") + "ChatGPT Response Data=" + response);

                return Ok(response);

            }
            catch (Exception ex)
            {
                DebugLog("Catch Exception:" + ex.Message);
                return Ok();
            }

        }

        private void DebugLog(string Data)
        {
            try
            {
                //檔案若不存在則Create
                string DebugLogFile = System.Web.HttpContext.Current.Server.MapPath("~/Log/ChatGPT.txt");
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
