using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MikuChat.Models;
using MikuChat.Utility;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace MikuChat.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MikuChatController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public MikuChatController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected string ChannelAccessTokenVal => _configuration["Line:ChannelAccessToken"] ?? "InLrBL/VW2KG06zzrG57mauC03oOtstrDMBeNMs6zNlbRyDkezjeKcCT9oS6BjfCEKqw/By5DFWZ2KsDQ10kpSq8fo2QrkXksvFy/3P9LiWEPoEhKn4U4dMzrRGh2NdI2FhBj69yVyy54bXNwe3X4AdB04t89/1O/w1cDnyilFU=";
        protected string Admin => _configuration["Line:Admin"] ?? "U2626a22b0950d3469647b8f1062547a5";  //KazeChiu
        protected string ChannelID => _configuration["Line:ChannelID"] ?? "1591937719";
        protected string ChannelSecret => _configuration["Line:ChannelSecret"] ?? "8c83f18cae84684f603d8facedddf4b3";

        protected string _channelAccessToken = null;
        protected string ChannelAccessToken
        {
            get => _channelAccessToken ?? ChannelAccessTokenVal;
            set => _channelAccessToken = value;
        }

        [HttpPost]
        public async Task<IActionResult> LinePost()
        {
            try
            {
                string postData;
                using (var reader = new StreamReader(Request.Body, Encoding.UTF8))
                {
                    postData = await reader.ReadToEndAsync();
                }

                DebugLog("postData=" + postData);

                LineUtility LineUtility = new LineUtility();

                #region ChannelAccessToken處理
                try
                {
                    ChannelAccessToken = await LineUtility.GetChannelAccessTokenAsync(ChannelID, ChannelSecret);
                }
                catch (Exception ex)
                {
                    DebugLog("Get Channel Access Token failed, using default: " + ex.Message);
                }
                #endregion

                LineMessage LineMessage = new LineMessage();

                //剖析JSON
                JObject jo = JObject.Parse(postData);
                //LINE平台所傳送的事件是一個陣列
                JArray eventArr = (JArray)jo["events"];
                //解析事件
                foreach (JObject _event in eventArr.Children<JObject>())
                {
                    LineMessage.Event Event = LineUtility.ParsingEvent(_event);
                    LineMessage.events.Add(Event);
                }
                //逐一處理事件
                foreach (LineMessage.Event Event in LineMessage.events)
                {
                    switch (Event.type.ToString().ToLower())
                    {
                        case "join":
                        case "follow":
                        case "leave":
                        case "unfollow":
                        case "postback":
                        case "beacon":
                        case "accountlink":
                            break;
                        case "message":
                            //目前不處理Text以外的其他message type (Image Video Audio File Location Sticker)
                            if (Event.message.type.ToString().ToLower() != "text")
                            {
                                return Ok();
                            }
                            string inMessage = Event.message.text;
                            //Line Admin Use
                            if (Event.source.userId == Admin)
                            {
                                if (await forAdminUseAsync(Event)) { return Ok(); }
                            }
                            //Line id
                            if (inMessage.Equals("uid"))
                            {
                                await LineUtility.ReplyMessageAsync(ChannelAccessToken, Event.replyToken, Event.source.userId);
                                return Ok();
                            }
                            #region 事件處理
                            string result = await MessageHandlerAsync(inMessage);
                            if (result == "")
                            {
                                await LineUtility.ReplyMessageAsync(ChannelAccessToken, Event.replyToken, "??? " + inMessage);
                            }
                            else 
                            { 
                                await LineUtility.ReplyMessageAsync(ChannelAccessToken, Event.replyToken, result);
                            }
                            #endregion
                            return Ok();
                    }
                }
                return Ok();
            }
            catch (Exception ex)
            {
                DebugLog("Catch Exception:" + ex.Message);
                return Ok();
            }
        }

        private async Task<string> MessageHandlerAsync(string inMessage)
        {
            DebugLog("MessageHandler:" + inMessage);
            string result = string.Empty;
            #region 信用卡資料查詢
            if (ConstKeyword.IsOpenData(inMessage))
            {
                string key = inMessage.Replace(ConstKeyword.OpenDataKeywordRegex.Replace("^", ""), "").ToLower();
                result = await CommUtility.getOpenData_CreditCardAsync(key);
                return result;
            }
            #endregion
            #region 天氣資料查詢
            if (ConstKeyword.IsOpenDataWeather(inMessage))
            {
                string key = inMessage.Replace(ConstKeyword.OpenDataWeatherKeywordRegex.Replace("^", ""), "").ToLower();
                key = key.Replace(ConstKeyword.OpenDataWeatherKeywordRegex2.Replace("$", ""), "");
                key = key.Replace("台", "臺");
                return await CommUtility.getOpenData_WeatherAsync(key);
            }
            #endregion
            #region 匯率資料查詢
            if (ConstKeyword.IsOpenDataExchangeRate(inMessage))
            {
                string key = inMessage.Replace(ConstKeyword.OpenDataExchangeRateRegex.Replace("^", ""), "").ToLower();
                key = key.Replace(ConstKeyword.OpenDataExchangeRateRegex2.Replace("$", ""), "");
                return await CommUtility.getOpenData_ExchangeRateAsync(key);
            }
            #endregion
            #region 查地震
            if (ConstKeyword.IsEarthquake(inMessage))
            {
                string key = inMessage.Replace(ConstKeyword.EarthquakeKeywordRegex.Replace("^", ""), "");
                return await CommUtility.getOpenData_EarthquakeAsync(key);
            }
            #endregion
            #region 查警廣路況
            if (ConstKeyword.IsPbsRoadCondition(inMessage))
            {
                string key = inMessage.Replace(ConstKeyword.PbsRoadConditionKeywordRegex.Replace("^", ""), "");
                key = key.Replace(ConstKeyword.PbsRoadConditionKeywordRegex2.Replace("$", ""), "");
                return await CommUtility.getOpenData_PbsRoadConditionAsync(key);
            }
            #endregion
            #region 查郵遞區號
            if (ConstKeyword.IsZip(inMessage))
            {
                string key = inMessage.Replace(ConstKeyword.Zip32KeywordRegex.Replace("^", ""), "");
                key = key.Replace(ConstKeyword.ZIP33KeywordRegex.Replace("^", ""), "");
                return CommUtility.getZIPData(key.Trim());
            }
            #endregion
            return string.Empty;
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

        private async Task<bool> forAdminUseAsync(LineMessage.Event Event)
        {
            LineUtility LineUtility = new LineUtility();
            string inMessage = Event.message.text;
            #region cls 清檔
            if (inMessage.ToLower().StartsWith("cls"))
            {
                string logDir = Path.Combine(AppContext.BaseDirectory, "Log");
                if (inMessage.ToLower().Contains("log"))
                {
                    string[] logFiles = { "debuglog.txt", "Changes.xml", "azurebot.txt", "linechat.txt", "miku.txt", "teams.txt", "jira.txt", "ChatGPT.txt" };
                    foreach (var f in logFiles)
                    {
                        string path = Path.Combine(AppContext.BaseDirectory, f);
                        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                        path = Path.Combine(logDir, f);
                        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
                    }
                }
                if (inMessage.ToLower().Contains("token"))
                {
                    string tokenDir = Path.Combine(AppContext.BaseDirectory, "App_Data", "ChannelAccessToken");
                    if (Directory.Exists(tokenDir))
                    {
                        var files = Directory.GetFiles(tokenDir);
                        foreach (var f in files)
                        {
                            System.IO.File.Delete(f);
                        }
                    }
                }

                return true;
            }
            #endregion
            #region 推播訊息給多人使用者
            if (inMessage.StartsWith("broadcast:"))
            {
                string Msg = inMessage.Replace("broadcast:", "");
                string listFile = Path.Combine(AppContext.BaseDirectory, "App_Data", "MikuChat", "idlist.txt");
                if (System.IO.File.Exists(listFile))
                {
                    List<string> lists = new List<string>(await System.IO.File.ReadAllLinesAsync(listFile));
                    List<string> ids = new List<string>();
                    for (int l = 0; l < lists.Count; l++)
                    {
                        string[] parts = lists[l].Split(',');
                        if (parts.Length >= 4)
                        {
                            string type = parts[0];
                            string id = parts[1];
                            string displayname = parts[2];
                            string sendflag = parts[3];
                            if (sendflag != "Y")
                            {
                                continue;
                            }
                            switch (type.ToLower())
                            {
                                case "user":
                                    ids.Add(id);
                                    break;
                            }
                        }
                    }
                    LineMessage.MulticastMessage broadcastMessage = new LineMessage.MulticastMessage(ids.ToArray()) { };
                    broadcastMessage.messages.Add(new LineMessage.Message() { type = "text", text = Msg });
                    DebugLog(ChannelAccessToken + "|" + string.Join(",", ids.ToArray()) + "|" + JsonConvert.SerializeObject(broadcastMessage));
                    await LineUtility.MulticastMessageAsync(ChannelAccessToken, ids.ToArray(), broadcastMessage);
                }
                return true;
            }
            #endregion
            #region 傳送單一訊息給指定使用者
            if (inMessage.StartsWith("push:"))
            {
                string pushData = inMessage.Replace("push:", "");
                string id = pushData.Split('>')[0].ToString();
                string Msg = pushData.Split('>')[1].ToString();
                await LineUtility.PushMessageAsync(ChannelAccessToken, id, Msg);
                return true;
            }
            #endregion
            #region 查詢使用者
            if (inMessage.StartsWith("whois:"))
            {
                string id = inMessage.Replace("whois:", "");
                string profile = await LineUtility.GetProfileAsync(ChannelAccessToken, id);
                await LineUtility.PushMessageAsync(ChannelAccessToken, Admin, id + " is " + profile);
                return true;
            }
            #endregion
            #region 查詢版本
            if (inMessage.StartsWith("version"))
            {
                await LineUtility.PushMessageAsync(ChannelAccessToken, Admin, "version is 0.0.1 ");
                return true;
            }
            #endregion
            return false;
        }
    }
}
