using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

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
            public List<Choice> choices { get; set; } = new List<Choice>();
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
        private static readonly HttpClient httpClient = new HttpClient();
        public string LogMessage = string.Empty;

        internal async Task<string> CreateChatCompletionsAsync(string AccessToken, string Organization, string text)
        {
            var msgs = new List<ChatGPT.Message>();
            msgs.Add(new ChatGPT.Message() { role = "user", content = text });
            
            ChatGPT.ChatRequest chat = new ChatGPT.ChatRequest() { model = "gpt-3.5-turbo", messages = msgs };
            string reqdata = JsonConvert.SerializeObject(chat);

            string Url = "https://api.openai.com/v1/chat/completions";
            DebugLog(reqdata);

            var request = new HttpRequestMessage(HttpMethod.Post, Url);
            request.Headers.Add("OpenAI-Organization", Organization);
            request.Headers.Add("Authorization", "Bearer " + AccessToken);
            request.Content = new StringContent(reqdata, Encoding.UTF8, "application/json");

            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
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
            JArray array = (JArray)input.choices;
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

        internal void DebugLog(string Data)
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
