using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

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
            switch(result.source.type.ToLower())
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
            switch(result.type.ToLower())
            {
                case "join":
                case "follow":
                case "leave":
                case "unfollow":
                    break;
                case "message":
                    //訊息類別
                    switch(result.message.type)
                    {
                        case "text":
                            result.message.text = (string)_event.message.text;
                            break;
                        default:
                            break;
                        case "image":
                        case "vidio":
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
                case "accountLink":
                    break;
            }

            return result;
        }

        public string LogMessage = string.Empty;
        internal void ReplyMessage(string ChannelAccessToken, LineMessage.ReplyMessage message)
        {
            var webClient = new System.Net.WebClient();
            webClient.Headers.Add("Content-Type", "application/json");
            webClient.Headers.Add("Authorization", "Bearer " + ChannelAccessToken);
            webClient.Encoding = Encoding.UTF8;
            string LineReplyUrl = @"https://api.line.me/v2/bot/message/reply";
            var result = webClient.UploadString(LineReplyUrl, "POST", JsonConvert.SerializeObject(message));
        }
        internal void ReplyMessage(string ChannelAccessToken,string replyToken, string message)
        {
            LineMessage.ReplyMessage reply = new LineMessage.ReplyMessage(replyToken);
            reply.messages.Add(new LineMessage.Message() { type = "text", text = message });
            var webClient = new System.Net.WebClient();
            webClient.Headers.Add("Content-Type", "application/json");
            webClient.Headers.Add("Authorization", "Bearer " + ChannelAccessToken);
            webClient.Encoding = Encoding.UTF8;
            string LineReplyUrl = @"https://api.line.me/v2/bot/message/reply";
            //DebugLog("LineUtility reply:" + JsonConvert.SerializeObject(reply) + "\r\n");
            var result = webClient.UploadString(LineReplyUrl, "POST", JsonConvert.SerializeObject(reply));
            //DebugLog("LineUtility result:" + result + "\r\n");
        }
        internal void PushMessage(string ChannelAccessToken, string Id, LineMessage.PushMessage message)
        {
            var webClient = new System.Net.WebClient();
            webClient.Headers.Add("Content-Type", "application/json");
            webClient.Headers.Add("Authorization", "Bearer " + ChannelAccessToken);
            webClient.Encoding = Encoding.UTF8;
            string LinePushUrl = @"https://api.line.me/v2/bot/message/push";
            var result = webClient.UploadString(LinePushUrl, "POST", JsonConvert.SerializeObject(message));
        }
        internal void PushMessage(string ChannelAccessToken, string Id, string message)
        {
            LineMessage.PushMessage push = new LineMessage.PushMessage(Id);
            push.messages.Add(new LineMessage.Message() { type = "text", text = message });
            var webClient = new System.Net.WebClient();
            webClient.Headers.Add("Content-Type", "application/json");
            webClient.Headers.Add("Authorization", "Bearer " + ChannelAccessToken);
            webClient.Encoding = Encoding.UTF8;
            string LinePushUrl = @"https://api.line.me/v2/bot/message/push";
            var result = webClient.UploadString(LinePushUrl, "POST", JsonConvert.SerializeObject(push));
        }

        internal void MulticastMessage(string ChannelAccessToken, string[] Id, LineMessage.MulticastMessage message)
        {
            var webClient = new System.Net.WebClient();
            webClient.Headers.Add("Content-Type", "application/json");
            webClient.Headers.Add("Authorization", "Bearer " + ChannelAccessToken);
            webClient.Encoding = Encoding.UTF8;
            string LineMulticastUrl = @"https://api.line.me/v2/bot/message/multicast";
            var result = webClient.UploadString(LineMulticastUrl, "POST", JsonConvert.SerializeObject(message));
        }

        internal string GetProfile(string ChannelAccessToken, string Id)
        {
            string displayName = "unknown";
            var webClient = new System.Net.WebClient();
            webClient.Headers.Add("Authorization", "Bearer " + ChannelAccessToken);
            webClient.Encoding = Encoding.UTF8;
            string LineGetProfileUrl = string.Format("https://api.line.me/v2/bot/profile/{0}", Id);
            var body = webClient.DownloadString(LineGetProfileUrl);
            //剖析JSON
            JObject jo = JObject.Parse(body);
            dynamic user = jo as dynamic;
            displayName = user.displayName;
            return displayName;
        }
        internal string GetGroupMemberProfile(string ChannelAccessToken, string groupId, string Id)
        {
            string displayName = "unknown";
            var webClient = new System.Net.WebClient();
            webClient.Headers.Add("Authorization", "Bearer " + ChannelAccessToken);
            webClient.Encoding = Encoding.UTF8;
            string LineGetGroupMemberProfileUrl = string.Format("https://api.line.me/v2/bot/group/{0}/member/{1}",groupId , Id);
            var body = webClient.DownloadString(LineGetGroupMemberProfileUrl);
            //剖析JSON
            JObject jo = JObject.Parse(body);
            dynamic user = jo as dynamic;
            displayName = user.displayName;
            return displayName;
        }
        internal string GetRoomMemberProfile(string ChannelAccessToken, string roomId, string Id)
        {
            string displayName = "unknown";
            var webClient = new System.Net.WebClient();
            webClient.Headers.Add("Authorization", "Bearer " + ChannelAccessToken);
            webClient.Encoding = Encoding.UTF8;
            string LineGetRoomMemberProfileUrl = string.Format("https://api.line.me/v2/bot/room/{0}/member/{1}", roomId, Id);
            var body = webClient.DownloadString(LineGetRoomMemberProfileUrl);
            //剖析JSON
            JObject jo = JObject.Parse(body);
            dynamic user = jo as dynamic;
            displayName = user.displayName;
            return displayName;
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
                string DebugLogFile = System.Web.HttpContext.Current.Server.MapPath("~/Log/miku.txt");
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