using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace MikuChat.Models
{
    public class ChatGPT
    {
        public class ChatRequest
        {
            /// <summary>
            /// Required
            /// ID of the model to use. See the model endpoint compatibility table for details on which models work with the Chat API.
            /// </summary>
            public string model { get; set; }
            /// <summary>
            /// Required
            /// The messages to generate chat completions for, in the chat format.
            /// </summary>
            public List<Message> messages { get; set; } = new List<Message>();
            /// <summary>
            /// What sampling temperature to use, between 0 and 2. Higher values like 0.8 will make the output more random, while lower values like 0.2 will make it more focused and deterministic.
            /// We generally recommend altering this or top_p but not both.
            /// </summary>
            public decimal temperature { get; set; } = 1;
            /// <summary>
            /// An alternative to sampling with temperature, called nucleus sampling, where the model considers the results of the tokens with top_p probability mass. So 0.1 means only the tokens comprising the top 10% probability mass are considered.
            /// </summary>
            //public decimal top_p { get; set; } = 1;
            /// <summary>
            /// How many chat completion choices to generate for each input message.
            /// </summary>
            public int n { get; set; } = 1;
            public bool stream { get; set; }
            public string stop { get; set; }
            //public int max_tokens { get; set; }
            public decimal presence_penalty { get; set; }
            public decimal frequency_penalty { get; set; }
            public string user { get; set; } = string.Empty;
        }
        public class ChatResponse
        {
            public string id { get; set; }
            public int created { get; set; }
            public string model { get; set; }
            public List<Choice> choices { get; set; }
            public Usage usage { get; set; }
        }
        public class Message
        {
            public string role { get; set; }
            public string content { get; set; }
        }
        public class Choice
        {
            public int index { get; set; }
            public Message message { get; set; }
            public string finish_reason { get; set; }
        }
        public class Usage
        {
            public int prompt_tokens { get; set; }
            public int completion_tokens { get; set; }
            public int total_tokens { get; set; }
        }
    }

    public class ChatGPTUtility
    {
        public string LogMessage = string.Empty;
        internal string CreateChatCompletions(string AccessToken, string Organization, string text)
        {
            //Given a chat conversation, the model will return a chat completion response.
            //說明 : https://platform.openai.com/docs/api-reference/completions
            //Api Url : https://api.openai.com/v1/chat/completions
            var msgs = new List<ChatGPT.Message>();
            msgs.Add(new ChatGPT.Message() { role = "user", content = text });
            
            ChatGPT.Message message = new ChatGPT.Message();
            ChatGPT.ChatRequest chat = new ChatGPT.ChatRequest() { model = "gpt-3.5-turbo", messages = msgs };
            string reqdata = JsonConvert.SerializeObject(chat);
            System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Ssl3 | System.Net.SecurityProtocolType.Tls;
            var webClient = new System.Net.WebClient();
            webClient.Headers.Add("Content-Type", "application/json");
            webClient.Headers.Add("OpenAI-Organization", Organization);
            webClient.Headers.Add("Authorization", "Bearer " + AccessToken);            
            webClient.Headers.Add("Host", Environment.MachineName);
            //webClient.Encoding = Encoding.UTF8;
            string Url = @"https://api.openai.com/v1/chat/completions";
            DebugLog(reqdata);
            DebugLog(webClient.Headers["Content-Length"]);
            var result = webClient.UploadString(Url, "POST", JsonConvert.SerializeObject(chat));
            return result;
        }

        public ChatGPT.ChatResponse ParsingResponse(string data)
        {
            dynamic input = JObject.Parse(data) as dynamic;
            ChatGPT.ChatResponse result = new ChatGPT.ChatResponse()
            {
                id = input.id ?? string.Empty,
                created = input.created ?? 0,
                model = input.model ?? string.Empty,
                usage = new ChatGPT.Usage()
                {
                    prompt_tokens = input.usage.prompt_tokens ?? 0,
                    completion_tokens = input.usage.completion_tokens ?? 0,
                    total_tokens = input.usage.total_tokens ?? 0
                }
            };

            //choices陣列
            JArray array = (JArray)input.choices["choices"];
            foreach (JObject _ja in array.Children<JObject>())
            {
                dynamic _choice = _ja as dynamic;
                result.choices.Add(
                    new ChatGPT.Choice() { 
                        index = _choice.index, 
                        finish_reason = _choice.finish_reason, 
                        message = new ChatGPT.Message() { 
                            role = _choice.message.role, 
                            content = _choice.message.content 
                        } 
                    }
                    );
            }

            return result;
        }

        internal string GetChannelAccessToken(string ChannelID,string ChannelSecret, out string Token)
        {
            string _Token = string.Empty;

            //檔案若不存在則Create
            string TokenFile = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/ChannelAccessToken/" + ChannelID + "_" + ChannelSecret);
            string ExpireDate = "0";
            
            if (!System.IO.File.Exists(TokenFile))
            {
                System.IO.FileStream create = new System.IO.FileStream(TokenFile, System.IO.FileMode.Create, System.IO.FileAccess.Write, System.IO.FileShare.None);
                create.Close();
            }
            else
            {
                string data = (System.IO.File.ReadAllText(TokenFile));
                ExpireDate = data.Split(',')[0];
                _Token = data.Split(',')[1];
            }

            //沒有Token或是Token過期，則重新Issue一個 short-lived token
            if (string.IsNullOrEmpty(_Token) || Convert.ToInt64(DateTime.UtcNow.AddHours(8).ToString("yyyyMMddHHmmss")) >= Convert.ToInt64(ExpireDate))
            {
                int ExpireSeconds = 0;
                
                var webClient = new System.Net.WebClient();
                webClient.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
                webClient.Encoding = Encoding.UTF8;
                string LineIssueChannelAccessTokenUrl = @"https://api.line.me/v2/oauth/accessToken";
                string body = string.Format("grant_type=client_credentials&client_id={0}&client_secret={1}", ChannelID, ChannelSecret);
                var result = webClient.UploadString(LineIssueChannelAccessTokenUrl, "POST", body);
                //剖析JSON
                JObject jo = JObject.Parse(result);
                dynamic rt = jo as dynamic;
                _Token = rt.access_token;
                ExpireSeconds = rt.expires_in;

                string NewExpireDate = DateTime.UtcNow.AddHours(8).AddSeconds(ExpireSeconds).ToString("yyyyMMddHHmmss");
                //寫入檔案 替代
                System.IO.FileStream fs = new System.IO.FileStream(TokenFile, System.IO.FileMode.Create, System.IO.FileAccess.Write, System.IO.FileShare.None);
                using (System.IO.StreamWriter sr = new System.IO.StreamWriter(fs))
                {
                    sr.WriteLine(NewExpireDate + "," + _Token);
                    sr.Close();
                }
                fs.Close();
                Token = _Token;
                return "new token:" + NewExpireDate + "," + _Token;
            }
            Token = _Token;
            return "return:" + ExpireDate + "," + _Token;
        }

        internal void DebugLog(string Data)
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