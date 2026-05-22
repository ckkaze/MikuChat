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
    public class MikuChatController : ApiController
    {
        protected string ChannelAccessToken = @"InLrBL/VW2KG06zzrG57mauC03oOtstrDMBeNMs6zNlbRyDkezjeKcCT9oS6BjfCEKqw/By5DFWZ2KsDQ10kpSq8fo2QrkXksvFy/3P9LiWEPoEhKn4U4dMzrRGh2NdI2FhBj69yVyy54bXNwe3X4AdB04t89/1O/w1cDnyilFU=";
        protected const string Admin = @"U2626a22b0950d3469647b8f1062547a5";  //KazeChiu
        protected const string ChannelID = @"1591937719";
        protected const string ChannelSecret = @"8c83f18cae84684f603d8facedddf4b3";
        
        [HttpPost,ActionName("LinePost")]
        public IHttpActionResult LinePost()
        {
            try
            {
                string postData = Request.Content.ReadAsStringAsync().Result;

                DebugLog(DateTime.UtcNow.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss ") + "postData=" + postData);

                //LineUtility
                LineUtility LineUtility = new LineUtility();

                #region ChannelAccessToken處理
                //檔案若不存在則Create
                //LineUtility.GetChannelAccessToken(ChannelID, ChannelSecret, out ChannelAccessToken);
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
                    switch (Event.type.ToLower())
                    {
                        case "join":
                        case "follow":
                        case "leave":
                        case "unfollow":
                        case "postback":
                        case "beacon":
                        case "accountLink":
                            break;
                        case "message":
                            //目前不處理Text以外的其他message type (Image Video Audio File Location Sticker)
                            if (Event.message.type.ToLower() != "text")
                            {
                                return Ok();
                            }
                            string inMessage = Event.message.text;
                            //Line Admin Use
                            if (Event.source.userId == Admin)
                            {
                                if (forAdminUse(Event)) { return Ok(); }
                            }
                            //Line id
                            if (inMessage.Equals("uid"))
                            {
                                LineUtility.ReplyMessage(ChannelAccessToken, Event.replyToken, Event.source.userId);
                                return Ok();
                            }
                            #region 事件處理
                            string result = MessageHandler(inMessage);
                            if (result == "")
                            {
                                LineUtility.ReplyMessage(ChannelAccessToken, Event.replyToken, "??? " + inMessage);
                                                            }
                            else { LineUtility.ReplyMessage(ChannelAccessToken, Event.replyToken, result);}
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

        private string MessageHandler(string inMessage)
        {
            DebugLog("MessageHandler:" + inMessage);
            string result = string.Empty;
            #region 信用卡資料查詢
            if (ConstKeyword.IsOpenData(inMessage))
            {
                string key = inMessage.Replace(ConstKeyword.OpenDataKeywordRegex.Replace("^", ""), "").ToLower();
                result = CommUtility.getOpenData_CreditCard(key);
                return result;
            }
            #endregion
            #region 天氣資料查詢
            if (ConstKeyword.IsOpenDataWeather(inMessage))
            {
                string key = inMessage.Replace(ConstKeyword.OpenDataWeatherKeywordRegex.Replace("^", ""), "").ToLower();
                key = key.Replace(ConstKeyword.OpenDataWeatherKeywordRegex2.Replace("$", ""), "");
                key = key.Replace("台", "臺");
                return CommUtility.getOpenData_Weather(key);
            }
            #endregion
            #region 匯率資料查詢
            if (ConstKeyword.IsOpenDataExchangeRate(inMessage))
            {
                string key = inMessage.Replace(ConstKeyword.OpenDataExchangeRateRegex.Replace("^", ""), "").ToLower();
                key = key.Replace(ConstKeyword.OpenDataExchangeRateRegex2.Replace("$", ""), "");
                return CommUtility.getOpenData_ExchangeRate(key);
            }
            #endregion
            #region 查地震
            if (ConstKeyword.IsEarthquake(inMessage))
            {
                string key = inMessage.Replace(ConstKeyword.EarthquakeKeywordRegex.Replace("^", ""), "");
                return CommUtility.getOpenData_Earthquake(key);
            }
            #endregion
            #region 查警廣路況
            if (ConstKeyword.IsPbsRoadCondition(inMessage))
            {
                string key = inMessage.Replace(ConstKeyword.PbsRoadConditionKeywordRegex.Replace("^", ""), "");
                key = key.Replace(ConstKeyword.PbsRoadConditionKeywordRegex2.Replace("$", ""), "");
                return CommUtility.getOpenData_PbsRoadCondition(key);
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

        
        public void ForAnthorApiPushMessage(string PushMsg, string PushTarget)
        {
            LineUtility LineUtility = new LineUtility();
            string r = LineUtility.GetChannelAccessToken(ChannelID, ChannelSecret, out ChannelAccessToken);
            #region 廣播
            if (PushTarget == "broadcast")
            {
                if (System.IO.File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/broadcastlist.txt")))
                {
                    List<string> lists = new List<string>(System.IO.File.ReadAllLines(System.Web.HttpContext.Current.Server.MapPath("~/broadcastlist.txt")));
                    for (int l = 0; l < lists.Count; l++)
                    {
                        string type = lists[l].Split(',')[0].ToString();
                        string id = lists[l].Split(',')[1].ToString();
                        string displayname = lists[l].Split(',')[2].ToString();
                        string sendflag = lists[l].Split(',')[3].ToString();
                        if (sendflag != "Y")
                        {
                            continue;
                        }
                        switch (type)
                        {
                            case "user":
                            case "room":
                            case "group":
                                DebugLog("PushMessage Before:" + ChannelAccessToken + "," + id + "," + PushMsg);
                                LineUtility.PushMessage(ChannelAccessToken, id, PushMsg);
                                DebugLog("PushMessage After :" + ChannelAccessToken + "," + id + "," + PushMsg);
                                break;
                            default:
                                break;
                        }
                    }
                }
            }
            #endregion
            #region 單一發話
            if (PushTarget != "broadcast")
            {
                //還沒有User Name 對應User Id 的實際做法，先發給Admin就好
                LineUtility.PushMessage(ChannelAccessToken, Admin, PushMsg);
            }
            #endregion
        }

        private bool forAdminUse(LineMessage.Event Event)
        {
            LineUtility LineUtility = new LineUtility();
            string inMessage = Event.message.text;
            #region cls 清檔
            if (inMessage.ToLower().StartsWith("cls"))
            {
                if (inMessage.ToLower().Contains("log"))
                {
                    if (System.IO.File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/debuglog.txt")))
                    {
                        System.IO.File.Delete(System.Web.HttpContext.Current.Server.MapPath("~/debuglog.txt"));
                    }
                    if (System.IO.File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Changes.xml")))
                    {
                        System.IO.File.Delete(System.Web.HttpContext.Current.Server.MapPath("~/Changes.xml"));
                    }
                    if (System.IO.File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Log/azurebot.txt")))
                    {
                        System.IO.File.Delete(System.Web.HttpContext.Current.Server.MapPath("~/Log/azurebot.txt"));
                    }
                    if (System.IO.File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Log/linechat.txt")))
                    {
                        System.IO.File.Delete(System.Web.HttpContext.Current.Server.MapPath("~/Log/linechat.txt"));
                    }
                    
                    if (System.IO.File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Log/miku.txt")))
                    {
                        System.IO.File.Delete(System.Web.HttpContext.Current.Server.MapPath("~/Log/miku.txt"));
                    }
                    if (System.IO.File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Log/teams.txt")))
                    {
                        System.IO.File.Delete(System.Web.HttpContext.Current.Server.MapPath("~/Log/teams.txt"));
                    }
                    if (System.IO.File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/Log/jira.txt")))
                    {
                        System.IO.File.Delete(System.Web.HttpContext.Current.Server.MapPath("~/Log/jira.txt"));
                    }
                }
                if (inMessage.ToLower().Contains("token"))
                {
                    if (System.IO.File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/App_Data/ChannelAccessToken/1591507631_0856ad5ab0d285d2f751b84b20cf4715")))
                    {
                        System.IO.File.Delete(System.Web.HttpContext.Current.Server.MapPath("~/App_Data/ChannelAccessToken/1591507631_0856ad5ab0d285d2f751b84b20cf4715"));
                    }
                    if (System.IO.File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/App_Data/ChannelAccessToken/1591507631_0856ad5ab0d285d2f751b84b20cf4715.txt")))
                    {
                        System.IO.File.Delete(System.Web.HttpContext.Current.Server.MapPath("~/App_Data/ChannelAccessToken/1591507631_0856ad5ab0d285d2f751b84b20cf4715.txt"));
                    }
                }

                return true;
            }
            #endregion
            #region 推播訊息給多人使用者
            if (inMessage.StartsWith("broadcast:"))
            {
                string Msg = inMessage.Replace("broadcast:", "");
                if (System.IO.File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/App_Data/MikuChat/idlist.txt")))
                {
                    List<string> lists = new List<string>(System.IO.File.ReadAllLines(System.Web.HttpContext.Current.Server.MapPath("~/App_Data/MikuChat/idlist.txt")));
                    List<string> ids = new List<string>();
                    for (int l = 0; l < lists.Count; l++)
                    {
                        string type = lists[l].Split(',')[0].ToString();
                        string id = lists[l].Split(',')[1].ToString();
                        string displayname = lists[l].Split(',')[2].ToString();
                        string sendflag = lists[l].Split(',')[3].ToString();
                        if (sendflag != "Y")
                        {
                            continue;
                        }
                        switch (type)
                        {
                            case "user":
                                ids.Add(id);
                                break;
                            case "room":
                            case "group":
                            default:
                                break;
                        }
                    }
                    LineMessage.MulticastMessage broadcastMessage = new LineMessage.MulticastMessage(ids.ToArray()) { };
                    broadcastMessage.messages.Add(new LineMessage.Message() { type = "text", text = Msg });
                    DebugLog(ChannelAccessToken + "|" + ids.ToArray() + "|" + JsonConvert.SerializeObject(broadcastMessage));
                    LineUtility.MulticastMessage(ChannelAccessToken, ids.ToArray(), broadcastMessage);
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
                LineUtility.PushMessage(ChannelAccessToken, id, Msg);
                return true;
            }
            #endregion
            #region 查詢使用者
            if (inMessage.StartsWith("whois:"))
            {
                string id = inMessage.Replace("whois:", "");
                LineUtility.PushMessage(ChannelAccessToken, Admin, id + " is " + LineUtility.GetProfile(ChannelAccessToken, id));
                return true;
            }
            #endregion
            #region 查詢使用者
            if (inMessage.StartsWith("version"))
            {
                LineUtility.PushMessage(ChannelAccessToken, Admin, "version is 0.0.1 " );
                return true;
            }
            #endregion
            return false;
        }

    }
}
