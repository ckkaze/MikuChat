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
    public class LineMessage
    {
        public List<Event> events { get; set; } = new List<Event>();
        
        public class Event
        {
            public string type { get; set; }
            public string replyToken { get; set; }
            public Source source { get; set; }
            public long timestamp { get; set; }
            public Message message { get; set; }
        }

        public class Source
        {
            public string type { get; set; }
            public string userId { get; set; }
            public string groupId { get; set; }
            public string roomId { get; set; }
        }

        public class Message
        {
            public string type { get; set; }
            public string id { get; set; }
            //type=text
            public string text { get; set; }
            //type=sticker
            public string stickerId { get; set; }
            public string packageId { get; set; }
            //type=image,vidio,audio
            public ContentProvider contentProvider { get; set; }
            //type=file
            public string fileName { get; set; }
            public int fileSize { get; set; } = 0;
            //type=location
            public string title { get; set; }
            public string address { get; set; }
            public decimal latitude { get; set; }
            public decimal longitude { get; set; }
            //type=flex,templete
            public string altText { get; set; }
            //type=templete
            public TempleteMessage template { get; set; }
            //type=flex
            public FlexMessage contents { get; set; }

            //quickReply
            public QuickReply quickReply { get; set; }
        }

        public class ContentProvider
        {
            public string type { get; set; }
            public int duration { get; set; } = 0;
            public string originalContentUrl { get; set; }
            public string previewImageUrl { get; set; }
        }
        public class QuickReply
        {
            public List<QuickReplyButton> items { get; set; }  //Max: 13 objects
        }
        public class QuickReplyButton
        {
            //通用欄位
            public string type { get; set; } = "action";
            public string imageUrl { get; set; }
            /// <summary>
            /// Postback action
            /// Message action
            /// Datetime picker action
            /// Camera action
            /// Camera roll action
            /// Location action
            /// </summary>
            public TempleteMessageAction action { get; set; }
        }

        #region TempleteMessage
        public class TempleteMessage
        {
            public string type { get; set; } = string.Empty;
            public string altText { get; set; } = string.Empty;
            //Buttons template
            #region Buttons template
            public string thumbnailImageUrl { get; set; }
            public string imageAspectRatio { get; set; } //(default)rectangle: 1.51:1 , square: 1:1
            public string imageSize { get; set; } //cover, contain
            public string imageBackgroundColor { get; set; } //default #FFFFFF white
            public string title { get; set; } //Max: 40 characters
            public string text { get; set; } //Max: 160 characters (no image or title), Max: 60 characters(message with an image or title)
            public TempleteMessageAction defaultAction { get; set; }
            public List<TempleteMessageAction> actions { get; set; } //Max: 4 Actions
            #endregion
            //Confirm template

            //Carousel template
            //Image Carousel template
            public TempleteMessageColumnforCarousel columns { get; set; } //Max: 10 Columns
        }
        public class TempleteMessageAction
        {
            //通用欄位
            public string type { get; set; } = string.Empty;
            public string label { get; set; } = string.Empty;
            //type=postback
            #region Postback action
            /// <summary>
            /// String returned via webhook in the postback.data property of the postback event。Max: 300 characters
            /// </summary>
            public string data { get; set; }
            /// <summary>
            /// Text displayed in the chat as a message sent by the user when the action is performed. Required for quick reply buttons. Optional for the other message types. 
            /// Max: 300 characters
            /// The displayText and text properties cannot both be used at the same time.
            /// </summary>
            public string displayText { get; set; }
            #endregion
            //type=message
            /// <summary>
            /// Text sent when the action is performed。Max: 300 characters
            /// </summary>
            public string text { get; set; }
            //type=uri
            /// <summary>
            /// URI opened when the action is performed (Max: 1000 characters)
            /// The available schemes are http, https, line, and tel.
            /// </summary>
            public string uri { get; set; }
            
            //type=datetimepicker
            //public string data { get; set; } = string.Empty;
            /// <summary>
            /// date: Pick date
            /// time: Pick time
            /// datetime: Pick date and time
            /// </summary>
            public string mode { get; set; }
            public string initial { get; set; }
            public string max { get; set; }
            public string min { get; set; }
            //type=camera
            //type=cameraRoll
            //type=location

        }
        public class TempleteMessageColumnforCarousel
        {
            //Carousel
            public string thumbnailImageUrl { get; set; }
            public string imageBackgroundColor { get; set; }
            public string title { get; set; }
            public string text { get; set; } = string.Empty;
            public TempleteMessageAction defaultAction { get; set; }
            public TempleteMessageAction actions { get; set; } //Max: 3 Actions

            //image Carousel
            public string imageUrl { get; set; } = string.Empty;
            public string action { get; set; } = string.Empty;
            public string max { get; set; } = string.Empty;
            public string min { get; set; } = string.Empty;
            //type=camera
            //type=cameraRoll
            //type=location

        }
        #endregion
        #region FlexMessage
        public class FlexMessage
        {
            public string type { get; set; } = "bubble";
            public string direction { get; set; } = "ltr";   //ltr:Left to right  rtl:Right to left
            public FlexMessageBox header { get; set; }

            public FlexMessageImage hero { get; set; }
            public FlexMessageBox body { get; set; }
            public FlexMessageBox footer { get; set; }
            public FlexMessageStyle styles { get; set; }
            //type=Carousel

        }
        public class FlexMessageBox
        {
            public string type { get; set; } = "box";
            /// <summary>
            /// The placement style of components in this box. Specify one of the following values:
            /// horizontal, vertical ,baseline 
            /// </summary>
            public string layout { get; set; } = "horizontal";
            public List<FlexMessageBoxContent> contents { get; set; } = new List<FlexMessageBoxContent>();
        }
        public class FlexMessageBoxContent
        {
            public string type { get; set; } = string.Empty;
            public string text { get; set; } = string.Empty;
        }
        public class FlexMessageImage
        {
            public string type { get; set; } = "image";
            public string url { get; set; } = string.Empty;
        }
        public class FlexMessageStyle
        {
            public FlexMessageStyleBlock header { get; set; }
            public FlexMessageStyleBlock hero { get; set; }
            public FlexMessageStyleBlock body { get; set; }
            public FlexMessageStyleBlock footer { get; set; }
        }
        public class FlexMessageStyleBlock
        {
            public string backgroundColor { get; set; } = string.Empty;
            public bool separator { get; set; } = false;
            public string separatorColor { get; set; } = string.Empty;
        }
        #endregion

        public class ReplyMessage
        {
            public ReplyMessage()
            {

            }
            public ReplyMessage(string _replyToken)
            {
                replyToken = _replyToken;
            }

            public string replyToken { get; set; } = string.Empty;

            public List<Message> messages { get; set; } = new List<Message>();
        }
        public class PushMessage
        {
            public PushMessage()
            {

            }
            public PushMessage(string _to)
            {
                to = _to;
            }
            public string to { get; set; } = string.Empty;

            public List<Message> messages { get; set; } = new List<Message>();
        }
        public class MulticastMessage
        {
            public MulticastMessage(string[] _to)
            {
                to = _to;
            }
            public string[] to { get; set; }

            public List<Message> messages { get; set; } = new List<Message>();
        }
    }

    public class LineUtility
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public LineMessage.Event ParsingEvent(dynamic _event)
        {
            LineMessage.Event result = new LineMessage.Event()
            {
                type = _event.type,
                replyToken = _event.replyToken ?? string.Empty,
                source = new LineMessage.Source()
                {
                    type = _event.source.type ?? string.Empty
                },
                timestamp = _event.timestamp ?? 0,
                message = new LineMessage.Message()
                {
                    type = _event.message.type ?? string.Empty,
                    id = _event.message.id ?? string.Empty
                }
            };
            //Source的種類不同，存放的id不同
            switch (result.source.type.ToString().ToLower())
            {
                case "group":
                    result.source.groupId = (string)_event.source.groupId;
                    result.source.userId = (string)_event.source.userId;
                    break;
                case "room":
                    result.source.roomId = (string)_event.source.roomId;
                    result.source.userId = (string)_event.source.userId;
                    break;
                case "user":
                default:
                    result.source.userId = (string)_event.source.userId;
                    break;
            }
            //type的種類不同，Message不同
            switch (result.type.ToString().ToLower())
            {
                case "join":
                case "follow":
                case "leave":
                case "unfollow":
                    break;
                case "message":
                    //訊息類別
                    switch (result.message.type.ToString().ToLower())
                    {
                        case "text":
                            result.message.text = (string)_event.message.text;
                            break;
                        default:
                            break;
                        case "image":
                        case "video":
                            result.message.contentProvider.type = (string)_event.message.contentProvider.type;
                            result.message.contentProvider.duration = _event.message.contentProvider.duration ?? 0;
                            result.message.contentProvider.originalContentUrl = (string)_event.message.contentProvider.originalContentUrl;
                            result.message.contentProvider.previewImageUrl = (string)_event.message.contentProvider.previewImageUrl;
                            break;
                        case "audio":
                            result.message.contentProvider.type = (string)_event.message.contentProvider.ContentProviderType;
                            result.message.contentProvider.duration = _event.message.contentProvider.duration ?? 0;
                            result.message.contentProvider.originalContentUrl = (string)_event.message.contentProvider.originalContentUrl;
                            break;
                        case "file":
                            result.message.fileName = (string)_event.message.fileName;
                            result.message.fileSize = _event.message.fileSize ?? 0;
                            break;
                        case "location":
                            result.message.title = (string)_event.message.title;
                            result.message.address = (string)_event.message.address;
                            result.message.latitude = _event.message.latitude ?? 0;
                            result.message.longitude = _event.message.longitude ?? 0;
                            break;
                        case "sticker":
                            result.message.packageId = (string)_event.message.packageId;
                            result.message.stickerId = (string)_event.message.stickerId;
                            break;
                    }
                    break;
                case "postback":
                    break;
                case "beacon":
                case "accountlink":
                    break;
            }

            return result;
        }

        public string LogMessage = string.Empty;

        internal async Task ReplyMessageAsync(string ChannelAccessToken, LineMessage.ReplyMessage message)
        {
            string LineReplyUrl = "https://api.line.me/v2/bot/message/reply";
            var request = new HttpRequestMessage(HttpMethod.Post, LineReplyUrl);
            request.Headers.Add("Authorization", "Bearer " + ChannelAccessToken);
            string json = JsonConvert.SerializeObject(message);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }

        internal async Task ReplyMessageAsync(string ChannelAccessToken, string replyToken, string message)
        {
            LineMessage.ReplyMessage reply = new LineMessage.ReplyMessage(replyToken);
            reply.messages.Add(new LineMessage.Message() { type = "text", text = message });
            await ReplyMessageAsync(ChannelAccessToken, reply);
        }

        internal async Task PushMessageAsync(string ChannelAccessToken, string Id, LineMessage.PushMessage message)
        {
            string LinePushUrl = "https://api.line.me/v2/bot/message/push";
            var request = new HttpRequestMessage(HttpMethod.Post, LinePushUrl);
            request.Headers.Add("Authorization", "Bearer " + ChannelAccessToken);
            string json = JsonConvert.SerializeObject(message);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }

        internal async Task PushMessageAsync(string ChannelAccessToken, string Id, string message)
        {
            LineMessage.PushMessage push = new LineMessage.PushMessage(Id);
            push.messages.Add(new LineMessage.Message() { type = "text", text = message });
            await PushMessageAsync(ChannelAccessToken, Id, push);
        }

        internal async Task MulticastMessageAsync(string ChannelAccessToken, string[] Id, LineMessage.MulticastMessage message)
        {
            string LineMulticastUrl = "https://api.line.me/v2/bot/message/multicast";
            var request = new HttpRequestMessage(HttpMethod.Post, LineMulticastUrl);
            request.Headers.Add("Authorization", "Bearer " + ChannelAccessToken);
            string json = JsonConvert.SerializeObject(message);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }

        internal async Task<string> GetProfileAsync(string ChannelAccessToken, string Id)
        {
            string LineGetProfileUrl = $"https://api.line.me/v2/bot/profile/{Id}";
            var request = new HttpRequestMessage(HttpMethod.Get, LineGetProfileUrl);
            request.Headers.Add("Authorization", "Bearer " + ChannelAccessToken);

            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string body = await response.Content.ReadAsStringAsync();

            JObject jo = JObject.Parse(body);
            return (string)jo["displayName"] ?? "unknown";
        }

        internal async Task<string> GetGroupMemberProfileAsync(string ChannelAccessToken, string groupId, string Id)
        {
            string LineGetGroupMemberProfileUrl = $"https://api.line.me/v2/bot/group/{groupId}/member/{Id}";
            var request = new HttpRequestMessage(HttpMethod.Get, LineGetGroupMemberProfileUrl);
            request.Headers.Add("Authorization", "Bearer " + ChannelAccessToken);

            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string body = await response.Content.ReadAsStringAsync();

            JObject jo = JObject.Parse(body);
            return (string)jo["displayName"] ?? "unknown";
        }

        internal async Task<string> GetRoomMemberProfileAsync(string ChannelAccessToken, string roomId, string Id)
        {
            string LineGetRoomMemberProfileUrl = $"https://api.line.me/v2/bot/room/{roomId}/member/{Id}";
            var request = new HttpRequestMessage(HttpMethod.Get, LineGetRoomMemberProfileUrl);
            request.Headers.Add("Authorization", "Bearer " + ChannelAccessToken);

            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            string body = await response.Content.ReadAsStringAsync();

            JObject jo = JObject.Parse(body);
            return (string)jo["displayName"] ?? "unknown";
        }

        internal async Task<string> GetChannelAccessTokenAsync(string ChannelID, string ChannelSecret)
        {
            string _Token = string.Empty;

            string tokenDir = Path.Combine(AppContext.BaseDirectory, "App_Data", "ChannelAccessToken");
            if (!Directory.Exists(tokenDir))
            {
                Directory.CreateDirectory(tokenDir);
            }
            string TokenFile = Path.Combine(tokenDir, $"{ChannelID}_{ChannelSecret}");
            string ExpireDate = "0";

            if (File.Exists(TokenFile))
            {
                string data = await File.ReadAllTextAsync(TokenFile);
                if (data.Contains(","))
                {
                    ExpireDate = data.Split(',')[0];
                    _Token = data.Split(',')[1].Trim();
                }
            }

            // 沒有Token或是Token過期，則重新Issue一個 short-lived token
            if (string.IsNullOrEmpty(_Token) || Convert.ToInt64(DateTime.UtcNow.AddHours(8).ToString("yyyyMMddHHmmss")) >= Convert.ToInt64(ExpireDate))
            {
                string LineIssueChannelAccessTokenUrl = "https://api.line.me/v2/oauth/accessToken";
                var values = new Dictionary<string, string>
                {
                    { "grant_type", "client_credentials" },
                    { "client_id", ChannelID },
                    { "client_secret", ChannelSecret }
                };
                var content = new FormUrlEncodedContent(values);

                var response = await httpClient.PostAsync(LineIssueChannelAccessTokenUrl, content);
                response.EnsureSuccessStatusCode();
                string result = await response.Content.ReadAsStringAsync();

                JObject jo = JObject.Parse(result);
                _Token = (string)jo["access_token"];
                int ExpireSeconds = (int)(jo["expires_in"] ?? 0);

                string NewExpireDate = DateTime.UtcNow.AddHours(8).AddSeconds(ExpireSeconds).ToString("yyyyMMddHHmmss");
                await File.WriteAllTextAsync(TokenFile, $"{NewExpireDate},{_Token}");
                return _Token;
            }
            return _Token;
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
                string DebugLogFile = Path.Combine(logDir, "miku.txt");
                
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

    public static class ConstMessage
    {
        public static LineMessage.TempleteMessage WelcomeMenu_Templete
        {
            get
            {
                var WelcomeActions = new List<LineMessage.TempleteMessageAction>();
                WelcomeActions.Add(new LineMessage.TempleteMessageAction() { type = "message", label = "查詢Jira單", text = "查詢Jira單" });
                WelcomeActions.Add(new LineMessage.TempleteMessageAction() { type = "message", label = "查詢變更集", text = "查詢變更集" });
                WelcomeActions.Add(new LineMessage.TempleteMessageAction() { type = "message", label = "查分機", text = "查分機" });

                var ButtonsTemplate = new LineMessage.TempleteMessage()
                {
                    type = "buttons",
                    text = WelcomeMenu_Text,
                    title = "CyberSoft LineBot",
                    actions = WelcomeActions //設定回覆動作
                };

                return ButtonsTemplate;
            }
        }
        public static string TempleteMessageAltText = @"電腦版可能不支援選單..可輸入查詢Jira單或查詢變更集";
        public static string[] CallBotKeyword = { "@cybersoftlinebot", "@bot", "@cyberlinebot", "@linebot", "@line", "@cyberbot", "@cyberline" };
        public static string WelcomeMenu_Text = @"歡迎使用Line Bot，有任何問題，請找3691。目前支援下方功能，可直接輸入對應字來取得功能選單";
        public static List<LineMessage.QuickReplyButton> WelcomeMenu_QuickReply
        {
            get
            {
                var WelcomeActions = new List<LineMessage.QuickReplyButton>();
                WelcomeActions.Add(new LineMessage.QuickReplyButton() { action = new LineMessage.TempleteMessageAction() { type = "message", label = "查詢Jira單", text = "查詢Jira單" } });
                WelcomeActions.Add(new LineMessage.QuickReplyButton() { action = new LineMessage.TempleteMessageAction() { type = "message", label = "查詢變更集", text = "查詢變更集" } });
                WelcomeActions.Add(new LineMessage.QuickReplyButton() { action = new LineMessage.TempleteMessageAction() { type = "message", label = "查分機", text = "查分機" } });
                return WelcomeActions;
            }
        }
    }
}
