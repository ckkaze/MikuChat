using MikuChat.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MikuChat.Utility
{
    public static class CommUtility
    {
        private static readonly HttpClient httpClient = new HttpClient();
        private static DataTable _zipTable = null;
        private static readonly object _lock = new object();

        static CommUtility()
        {
            // 註冊 CodePages 以支援 Big5 編碼下載
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        public static async Task<string> getOpenData_CreditCardAsync(string key)
        {
            string OpenDataCSV = "https://www.banking.gov.tw/webdowndoc?file=/stat/itopendata/banking14.csv";
            StringBuilder result = new StringBuilder();

            try
            {
                var responseBytes = await httpClient.GetByteArrayAsync(OpenDataCSV);
                var big5 = Encoding.GetEncoding("big5");
                var data = big5.GetString(responseBytes);

                if (data.Contains("尚未做過品質檢測"))
                {
                    return "政府開放資料平台來源資料有誤:" + data;
                }

                //剖析CSV
                string[] datas = data.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
                foreach (string bank_data in datas)
                {
                    //判斷檔頭檔尾
                    if (bank_data.StartsWith("金融機構名稱")) //檔頭
                    {
                        continue; 
                    }
                    if (bank_data.StartsWith("單位")) //檔尾
                    {
                        result.AppendLine(bank_data.Replace(",", " "));
                        result.AppendLine("===========================");
                        continue;
                    }
                    if (string.IsNullOrEmpty(bank_data.Trim())) //檔案結束點
                    {
                        continue;
                    }
                    //先取得第一欄是金融機構名稱
                    string[] info = bank_data.Split(',');
                    string bank_name = info[0] ?? "";
                    string Other_Datas = bank_data.Substring(bank_name.Length + 1);
                    string[] AMT_Data = Other_Datas.Split(new string[] { "\",\"" }, StringSplitOptions.None);
                    bool Match = false;
                    if (bank_name.ToLower().Contains(key)) //符合的資料
                    {
                        Match = true;
                    }
                    if (key.ToLower().Contains("cybercard")) //符合cybercard的資料
                    {
                        switch (bank_name.ToLower())
                        {
                            case "臺灣銀行":
                            case "彰化商業銀行":
                            case "台中商業銀行":
                            case "陽信商業銀行":
                            case "元大商業銀行":
                            case "凱基商業銀行":
                            case "台新國際商業銀行":
                            case "第一商業銀行":
                                Match = true;
                                break;
                        }
                    }
                    if (Match)
                    {
                        OpenData_CreditCard keyBank = new OpenData_CreditCard();
                        keyBank.BankName = bank_name; //金融機構名稱
                        keyBank.CardCount = AMT_Data[0].ToString() == "" ? "0" : AMT_Data[0].ToString().Replace("\"", ""); //流通卡數
                        keyBank.CardValid = AMT_Data[1].ToString() == "" ? "0" : AMT_Data[1].ToString().Replace("\"", ""); //有效卡數
                        string CardValid_P = ((Convert.ToDecimal(keyBank.CardValid) / Convert.ToDecimal(keyBank.CardCount)) * 100).ToString("0") + " %"; //動卡率(計算)
                        keyBank.CardIssue = AMT_Data[2].ToString() == "" ? "0" : AMT_Data[2].ToString().Replace("\"", ""); //當月發卡數
                        keyBank.CardStop = AMT_Data[3].ToString() == "" ? "0" : AMT_Data[3].ToString().Replace("\"", ""); //當月停卡數
                        string CardIssue_C = (Convert.ToDecimal(keyBank.CardIssue) - Convert.ToDecimal(keyBank.CardStop)).ToString("0"); //當月淨發卡數(計算)
                        keyBank.TotolPrin1Amt = AMT_Data[4].ToString() == "" ? "0" : AMT_Data[4].ToString().Replace("\"", ""); //循環信用餘額(百萬)
                        //寫出
                        result.AppendLine("金融機構名稱：" + keyBank.BankName);
                        result.AppendLine("流通卡數：" + keyBank.CardCount);
                        result.AppendLine("有效卡數：" + keyBank.CardValid);
                        result.AppendLine("動卡率：" + CardValid_P);
                        result.AppendLine("當月發卡數：" + keyBank.CardIssue);
                        result.AppendLine("當月停卡數：" + keyBank.CardStop);
                        result.AppendLine("當月淨發卡數：" + CardIssue_C);
                        result.AppendLine("循環信用餘額(百萬)：" + keyBank.TotolPrin1Amt);
                        result.AppendLine("===========================");
                    }
                }
            }
            catch (Exception ex)
            {
                return "取得信用卡資料時發生錯誤: " + ex.Message;
            }

            if (string.IsNullOrEmpty(result.ToString()))
            {
                return "目前找不到跟 " + key + " 相似的銀行信用卡業務資訊耶..你要不要再確認一下?";
            }
            else
            {
                return result.ToString();
            }
        }

        public static async Task<string> getOpenData_WeatherAsync(string key)
        {
            //一般天氣預報-今明36小時天氣預報 Url : 政府開放資料平台 (CWB 變更為 CWA)
            string OpenData = "https://opendata.cwa.gov.tw/api/v1/rest/datastore/F-C0032-001?Authorization=rdec-key-123-45678-011121314";
            StringBuilder result = new StringBuilder();

            try
            {
                var json = await httpClient.GetStringAsync(OpenData);
                //剖析JSON
                dynamic post = JObject.Parse(json) as dynamic;
                //location陣列
                JArray array = (JArray)post.records["location"];
                //解析
                foreach (JObject jo in array.Children<JObject>())
                {
                    dynamic _location = jo as dynamic;
                    string locationName = _location.locationName ?? "";
                    if (locationName.ToLower().Contains(key)) //符合縣市名稱的資料
                    {
                        result.AppendLine("以下是 " + locationName + " 的今明 36 小時天氣預報");
                        result.AppendLine("======================================");
                        //weatherElement陣列，共5項 : //Wx 天氣現象  //PoP 降雨機率  //MinT 最低溫度  //CI 舒適度  //MaxT 最高溫度
                        JArray weatherElement = (JArray)_location["weatherElement"];
                        JObject tmp = (JObject)weatherElement[0];
                        dynamic Wx = tmp as dynamic;
                        tmp = (JObject)weatherElement[1];
                        dynamic PoP = tmp as dynamic;
                        tmp = (JObject)weatherElement[2];
                        dynamic MinT = tmp as dynamic;
                        tmp = (JObject)weatherElement[3];
                        dynamic CI = tmp as dynamic;
                        tmp = (JObject)weatherElement[4];
                        dynamic MaxT = tmp as dynamic;
                        //取得時間區段一的訊息
                        string _Time_Start = Convert.ToString((((JArray)Wx["time"])[0] as dynamic).startTime ?? "").Replace(":00:00", ":00");
                        string _Time_End = Convert.ToString((((JArray)Wx["time"])[0] as dynamic).endTime ?? "").Replace(":00:00", ":00");
                        result.AppendLine(_Time_Start + " ～ " + _Time_End);
                        string _MinT = (((JArray)MinT["time"])[0] as dynamic).parameter.parameterName ?? "";
                        string _MaxT = (((JArray)MaxT["time"])[0] as dynamic).parameter.parameterName ?? "";
                        result.AppendLine("氣溫: " + _MaxT + "度" + "～" + _MinT + "度");
                        string _PoP = (((JArray)PoP["time"])[0] as dynamic).parameter.parameterName ?? "";
                        result.AppendLine("降雨機率: " + _PoP + "%");
                        string _CI = (((JArray)CI["time"])[0] as dynamic).parameter.parameterName ?? "";
                        result.AppendLine("舒適度: " + _CI);
                        result.AppendLine("======================================");
                        //取得時間區段二的訊息
                        _Time_Start = Convert.ToString((((JArray)Wx["time"])[1] as dynamic).startTime ?? "").Replace(":00:00", ":00");
                        _Time_End = Convert.ToString((((JArray)Wx["time"])[1] as dynamic).endTime ?? "").Replace(":00:00", ":00");
                        result.AppendLine(_Time_Start + " ～ " + _Time_End);
                        _MinT = (((JArray)MinT["time"])[1] as dynamic).parameter.parameterName ?? "";
                        _MaxT = (((JArray)MaxT["time"])[1] as dynamic).parameter.parameterName ?? "";
                        result.AppendLine("氣溫: " + _MaxT + "度" + "～" + _MinT + "度");
                        _PoP = (((JArray)PoP["time"])[1] as dynamic).parameter.parameterName ?? "";
                        result.AppendLine("降雨機率: " + _PoP + "%");
                        _CI = (((JArray)CI["time"])[1] as dynamic).parameter.parameterName ?? "";
                        result.AppendLine("舒適度: " + _CI);
                        result.AppendLine("======================================");
                        //取得時間區段三的訊息
                        _Time_Start = Convert.ToString((((JArray)Wx["time"])[2] as dynamic).startTime ?? "").Replace(":00:00", ":00");
                        _Time_End = Convert.ToString((((JArray)Wx["time"])[2] as dynamic).endTime ?? "").Replace(":00:00", ":00");
                        result.AppendLine(_Time_Start + " ～ " + _Time_End);
                        _MinT = (((JArray)MinT["time"])[2] as dynamic).parameter.parameterName ?? "";
                        _MaxT = (((JArray)MaxT["time"])[2] as dynamic).parameter.parameterName ?? "";
                        result.AppendLine("氣溫: " + _MaxT + "度" + "～" + _MinT + "度");
                        _PoP = (((JArray)PoP["time"])[2] as dynamic).parameter.parameterName ?? "";
                        result.AppendLine("降雨機率: " + _PoP + "%");
                        _CI = (((JArray)CI["time"])[2] as dynamic).parameter.parameterName ?? "";
                        result.AppendLine("舒適度: " + _CI);
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                return "取得天氣資訊時發生錯誤: " + ex.Message;
            }

            if (string.IsNullOrEmpty(result.ToString()))
            {
                return "目前找不到跟 " + key + " 相似的今明36小時天氣預報資訊耶..你要不要再確認一下?";
            }
            else
            {
                return result.ToString();
            }
        }

        public static async Task<string> getOpenData_ExchangeRateAsync(string key)
        {
            key = key.ToUpper();
            if (key.Equals("RMB"))
            {
                key = "CNY"; 
            }
            string key_Chinese = string.Empty;
            switch (key)
            {
                case "JPY":
                case "日幣":
                    key = "JPY";
                    key_Chinese = "日幣";
                    break;
                case "USD":
                case "美金":
                    key = "USD";
                    key_Chinese = "美金";
                    break;
                case "KRW":
                case "韓元":
                    key = "KRW";
                    key_Chinese = "韓元";
                    break;
                case "CNY":
                case "人民幣":
                    key = "CNY";
                    key_Chinese = "人民幣";
                    break;
                default:
                    return "目前尚未支援您說的幣別: " + key + " 耶..你要不要再確認一下?";
            }

            string OpenData = "https://tw.rter.info/capi.php";
            StringBuilder result = new StringBuilder();

            try
            {
                var json = await httpClient.GetStringAsync(OpenData);
                //剖析JSON
                JObject jo = JObject.Parse(json);
                dynamic _exrate = jo as dynamic;
                //取得美金兌台幣的匯率日期
                DateTime UTC = Convert.ToDateTime(_exrate.USDTWD.UTC ?? DateTime.Now);  //匯率日期
                result.AppendLine("匯率日期時間: " + UTC.ToString("yyyy-MM-dd HH:mm"));
                //先取得美金兌台幣的目前匯率
                decimal USD2TWD = Convert.ToDecimal(_exrate.USDTWD.Exrate ?? "0");  //30.921972
                //再取得美金兌目標幣別的目前匯率
                decimal USD2key = 0;
                if (key != "USD")
                {
                    USD2key = Convert.ToDecimal((jo.Value<JObject>("USD" + key) as dynamic).Exrate ?? "0");
                }
                else
                {
                    USD2key = 1;
                }
                //台幣兌目標幣別 = 美金兌目標幣別的目前匯率 / 美金兌台幣的目前匯率
                decimal TWD2key = USD2key / USD2TWD;
                result.AppendLine("新台幣 兌 " + key_Chinese + " 的簡易匯率換算如下");
                result.AppendLine("   1 新台幣 兌 " + key_Chinese + " 等於 " + TWD2key.ToString("N4"));
                result.AppendLine("1000 新台幣 兌 " + key_Chinese + " 等於 " + (TWD2key * 1000).ToString("N2"));
                decimal key2TWD = USD2TWD / USD2key;
                result.AppendLine("   1 " + key_Chinese + " 兌 新台幣 等於 " + key2TWD.ToString("N4"));
                result.AppendLine("1000 " + key_Chinese + " 兌 新台幣 等於 " + (key2TWD * 1000).ToString("N2"));
            }
            catch (Exception ex)
            {
                return "取得匯率資訊時發生錯誤: " + ex.Message;
            }

            return result.ToString();
        }

        public static async Task<string> getOpenData_EarthquakeAsync(string key)
        {
            //顯著有感地震報告資料 (CWB 變更為 CWA)
            string OpenData = "https://opendata.cwa.gov.tw/api/v1/rest/datastore/E-A0015-001?Authorization=rdec-key-123-45678-011121314";
            StringBuilder result = new StringBuilder();

            try
            {
                var json = await httpClient.GetStringAsync(OpenData);
                JObject jo = JObject.Parse(json);
                dynamic _earthquake = jo as dynamic;
                result.AppendLine(Convert.ToString(_earthquake.records.datasetDescription) ?? "");
                //_earthquake陣列
                JArray array = (JArray)_earthquake.records["earthquake"];
                foreach (JObject _ja in array.Children<JObject>())
                {
                    dynamic _report = _ja as dynamic;
                    result.AppendLine(Convert.ToString(_report.reportContent) ?? "");  //取得地震編號說明
                    result.AppendLine(Convert.ToString(_report.reportImageURI) ?? "");  //取得地震圖片網址
                    result.AppendLine(Convert.ToString(_report.reportRemark) ?? "");
                }
            }
            catch (Exception ex)
            {
                return "取得地震報告時發生錯誤: " + ex.Message;
            }

            if (string.IsNullOrEmpty(result.ToString()))
            {
                return "目前找不到跟 " + key + " 相似的顯著有感地震報告耶..你要不要再確認一下?";
            }
            else
            {
                return result.ToString();
            }
        }

        public static async Task<string> getOpenData_PbsRoadConditionAsync(string key)
        {
            string OpenData = "https://od.moi.gov.tw/MOI/v1/pbs";
            StringBuilder result = new StringBuilder();

            try
            {
                var json = await httpClient.GetStringAsync(OpenData);
                //剖析JSON
                JArray array = JArray.Parse(json);
                //解析
                foreach (JObject jo in array.Children<JObject>())
                {
                    dynamic _RoadCondition = jo as dynamic;
                    string areaNm = _RoadCondition.areaNm ?? "";
                    string comment = _RoadCondition.comment ?? "";
                    string srcdetail = _RoadCondition.srcdetail ?? "";
                    if (areaNm.ToLower().Contains(key) || comment.ToLower().Contains(key)) //符合key名稱的資料
                    {
                        result.AppendLine("以下是來自 " + srcdetail + " 提供的 " + key + " 路況");
                        result.AppendLine("======================================");
                        string happendate = _RoadCondition.happendate ?? "";
                        string happentime = _RoadCondition.happentime ?? "00:00";
                        result.AppendLine(happendate + " " + happentime.Substring(0, 5));
                        result.AppendLine("地區:" + areaNm);
                        result.AppendLine(comment);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                return "取得路況資訊時發生錯誤: " + ex.Message;
            }

            if (string.IsNullOrEmpty(result.ToString()))
            {
                return "目前找不到 " + key + " 的路況資訊耶..你要不要再確認一下?";
            }
            else
            {
                return result.ToString();
            }
        }

        public static string getZIPData(string address)
        {
            string rtnZIP6 = string.Empty;
            string rtnZIP3 = string.Empty;

            string zipFile = Path.Combine(AppContext.BaseDirectory, "App_Data", "MikuChat", "zip33.txt");

            if (File.Exists(zipFile))
            {
                DataTable ziptable = null;
                if (_zipTable == null)
                {
                    lock (_lock)
                    {
                        if (_zipTable == null)
                        {
                            DebugLog("zipTable 未存在，開始讀取 zip33.txt");
                            List<string> lists = new List<string>(File.ReadAllLines(zipFile));
                            DataTable ZIP_TABLE = new DataTable();
                            ZIP_TABLE.Columns.Clear();
                            ZIP_TABLE.Columns.Add("ZIP3", typeof(string));
                            ZIP_TABLE.Columns.Add("ZIP6", typeof(string));
                            ZIP_TABLE.Columns.Add("CITY", typeof(string));
                            ZIP_TABLE.Columns.Add("AREA", typeof(string));
                            ZIP_TABLE.Columns.Add("ROAD", typeof(string));
                            ZIP_TABLE.Columns.Add("SCOPE", typeof(string));
                            for (int l = 0; l < lists.Count; l++)
                            {
                                if (lists[l].StartsWith("office"))
                                {
                                    continue;
                                }
                                string[] DataArray = lists[l].Trim().Split(',');
                                if (DataArray.Length > 0)
                                {
                                    ZIP_TABLE.Rows.Add();
                                    int index = ZIP_TABLE.Rows.Count - 1;
                                    ZIP_TABLE.Rows[index]["ZIP3"] = DataArray[1].ToString().Replace("\"", "");
                                    ZIP_TABLE.Rows[index]["ZIP6"] = DataArray[2].ToString().Replace("\"", "");
                                    ZIP_TABLE.Rows[index]["CITY"] = DataArray[3].ToString().Replace("\"", "").Replace("臺", "台");
                                    ZIP_TABLE.Rows[index]["AREA"] = DataArray[4].ToString().Replace("\"", "").Replace("臺", "台");
                                    ZIP_TABLE.Rows[index]["ROAD"] = DataArray[6].ToString().Replace("\"", "").Replace("臺", "台");
                                    ZIP_TABLE.Rows[index]["SCOPE"] = DataArray[7].ToString().Replace("\"", "").Replace("臺", "台");
                                }
                            }
                            _zipTable = ZIP_TABLE;
                        }
                    }
                }

                ziptable = _zipTable;

                string CITY = string.Empty;
                string ZONE = string.Empty;
                string ROAD = string.Empty;
                ParseByRegex_ADDR(address, out CITY, out ZONE, out ROAD);
                //臺改為台...
                CITY = CITY.Replace("臺", "台");
                ZONE = ZONE.Replace("臺", "台");
                ROAD = ROAD.Replace("臺", "台");

                //ZONE分為City與Area
                string ADDR_City = "";
                string ADDR_Area = "";
                if (ZONE.Length >= 3)
                {
                    ADDR_City = ZONE.Substring(0, 3);
                    ADDR_Area = ZONE.Substring(3);
                }
                else
                {
                    return "地址行政區域解析失敗";
                }

                //開始取6碼ZIP
                //一段改為１段...
                ROAD = ROAD.Replace("一段", "１段").Replace("二段", "２段").Replace("三段", "３段").Replace("四段", "４段").Replace("五段", "５段").Replace("六段", "６段").Replace("七段", "７段").Replace("八段", "８段").Replace("九段", "９段");

                string strROAD_Spilt = "";
                //XX路
                if ((ROAD.LastIndexOf("路") > 0) && (ROAD.LastIndexOf("街") <= 0))
                {
                    strROAD_Spilt = ROAD.Substring(0, ROAD.LastIndexOf("路") + 1);
                    //XX路X段
                    if (ROAD.LastIndexOf("段") > ROAD.LastIndexOf("路"))
                    {
                        strROAD_Spilt = ROAD.Substring(0, ROAD.LastIndexOf("段") + 1);
                    }
                }

                //XX街
                if ((ROAD.LastIndexOf("街") > 0) && (ROAD.LastIndexOf("路") <= 0))
                {
                    strROAD_Spilt = ROAD.Substring(0, ROAD.LastIndexOf("街") + 1);
                    //XX街X段
                    if (ROAD.LastIndexOf("段") > ROAD.LastIndexOf("街"))
                    {
                        strROAD_Spilt = ROAD.Substring(0, ROAD.LastIndexOf("段") + 1);
                    }
                }

                //XX巷  (若路、街皆無時才找巷)
                if ((string.IsNullOrEmpty(strROAD_Spilt)) && (ROAD.LastIndexOf("巷") > 0))
                {
                    strROAD_Spilt = ROAD.Substring(0, ROAD.LastIndexOf("巷") + 1);
                }

                //路名解析不到
                if (strROAD_Spilt.Length <= 0)
                {
                    return $"路名解析不到。ROAD={ROAD}";
                }

                //地址其它部分，巷、弄、號、之、樓、室
                string ROAD_Others = ROAD.Substring(ROAD.LastIndexOf(strROAD_Spilt) + strROAD_Spilt.Length);
                ROAD_Others = ROAD_Others.Replace("之", "-");

                //取5碼
                DataRow[] Zip_Result = ziptable.Select($"CITY = '{ADDR_City}' AND AREA = '{ADDR_Area}' AND ROAD LIKE '{strROAD_Spilt}%' ");
                if (Zip_Result.Length > 0)
                {
                    //預設回第一筆，用5碼郵遞區號蓋過，回傳
                    rtnZIP3 = Zip_Result[0]["ZIP3"].ToString();
                    //正常取得時用5碼郵遞區號蓋過，回傳
                    if (Zip_Result.Length > 1) //僅一筆5碼郵遞區號時，直接回傳，不需解析門牌號碼
                    {
                        //開始解析門牌號碼
                        #region 解析門牌號碼 巷、弄、號、樓、室
                        bool Odd = false; bool Even = false; int Road_Number = 0;
                        string Lane = searchROAD_Others(ROAD_Others, "巷"); //巷
                        if (!string.IsNullOrEmpty(Lane))
                        {
                            Road_Number = Convert.ToInt32(Lane);
                            Odd = (Convert.ToInt32(Road_Number) % 2 != 0); //奇數
                            Even = (Convert.ToInt32(Road_Number) % 2 == 0); //偶數
                        }
                        string Alley = searchROAD_Others(ROAD_Others, "弄"); //弄
                        string Number = searchROAD_Others(ROAD_Others, "號"); //號
                        if (!string.IsNullOrEmpty(Number) && string.IsNullOrEmpty(Lane))
                        {
                            Road_Number = Convert.ToInt32(Number);
                            Odd = (Convert.ToInt32(Road_Number) % 2 != 0);
                            Even = (Convert.ToInt32(Road_Number) % 2 == 0);
                        }
                        string Floor = searchROAD_Others(ROAD_Others, "樓"); //樓
                        string Room = searchROAD_Others(ROAD_Others, "室"); //室

                        #endregion
                        #region 解析ZIP32資料設定
                        foreach (DataRow row in Zip_Result)
                        {
                            string Scope = row["SCOPE"].ToString().Trim();
                            string zip = row["ZIP6"].ToString();
                            bool Scope_Even = Scope.LastIndexOf("雙") >= 0;
                            bool Scope_Odd = Scope.LastIndexOf("單") >= 0;
                            bool Scope_All = Scope.LastIndexOf("全") >= 0;
                            bool Scope_Consecutive = Scope.LastIndexOf("連") >= 0;
                            bool Scope_Below = Scope.LastIndexOf("以下") > 0;
                            bool Scope_Above = Scope.LastIndexOf("以上") > 0;
                            int Scope_Number1 = 0;
                            int Scope_Number2 = 0;
                            if (Scope_Below || Scope_Above)
                            {
                                Scope_Number1 = searchROAD_Others(Scope, "號") == "" ? 0 : Convert.ToInt32(searchROAD_Others(Scope, "號"));
                            }
                            bool Scope_Between = Scope.LastIndexOf("至") > 0;
                            if (Scope_Between)
                            {
                                Scope_Number1 = searchROAD_Others(Scope.Substring(0, Scope.LastIndexOf("至")), "號") == "" ? 0 : Convert.ToInt32(searchROAD_Others(Scope.Substring(0, Scope.LastIndexOf("至")), "號"));
                                Scope_Number2 = searchROAD_Others(Scope.Substring(Scope.LastIndexOf("至")), "號") == "" ? 0 : Convert.ToInt32(searchROAD_Others(Scope.Substring(Scope.LastIndexOf("至")), "號"));
                            }

                            //全
                            if (Scope_All && (!Scope_Even) && (!Scope_Odd))
                            {
                                if (Scope.Replace("全", "").Trim() == "") //僅有 全
                                {
                                    rtnZIP6 = zip;
                                    break;
                                }
                            }

                            //雙
                            if (Scope_Even)
                            {
                                if (Even)
                                {
                                    if ((Scope_Below) && (Road_Number <= Scope_Number1)) //XX號以下
                                    {
                                        rtnZIP6 = zip; break;
                                    }
                                    if ((Scope_Above) && (Road_Number >= Scope_Number1)) //XX號以上
                                    {
                                        rtnZIP6 = zip; break;
                                    }
                                    if ((Scope_Between) && (Road_Number >= Scope_Number1) && (Road_Number <= Scope_Number2)) //XX號至XX號
                                    {
                                        rtnZIP6 = zip; break;
                                    }
                                    rtnZIP6 = zip;
                                }
                            }
                            //單
                            if (Scope_Odd)
                            {
                                if (Odd)
                                {
                                    if ((Scope_Below) && (Road_Number <= Scope_Number1)) //XX號以下
                                    {
                                        rtnZIP6 = zip; break;
                                    }
                                    if ((Scope_Above) && (Road_Number >= Scope_Number1)) //XX號以上
                                    {
                                        rtnZIP6 = zip; break;
                                    }
                                    if ((Scope_Between) && (Road_Number >= Scope_Number1) && (Road_Number <= Scope_Number2)) //XX號至XX號
                                    {
                                        rtnZIP6 = zip; break;
                                    }
                                    rtnZIP6 = zip;
                                }
                            }
                            //連
                            if (Scope_Consecutive)
                            {
                                if ((Scope_Below) && (Road_Number <= Scope_Number1)) //XX號以下
                                {
                                    rtnZIP6 = zip; break;
                                }
                                if ((Scope_Above) && (Road_Number >= Scope_Number1)) //XX號以上
                                {
                                    rtnZIP6 = zip; break;
                                }
                                if ((Scope_Between) && (Road_Number >= Scope_Number1) && (Road_Number <= Scope_Number2)) //XX號至XX號
                                {
                                    rtnZIP6 = zip; break;
                                }
                                rtnZIP6 = zip;
                            }
                            //不含上述字樣 全、雙、單、連
                            if ((!Scope_All) && (!Scope_Even) && (!Scope_Odd) && (!Scope_Consecutive))
                            {
                                if ((Scope_Below) && (Road_Number <= Scope_Number1)) //XX號以下
                                {
                                    rtnZIP6 = zip;
                                }
                                if ((Scope_Above) && (Road_Number >= Scope_Number1)) //XX號以上
                                {
                                    rtnZIP6 = zip;
                                }
                                if ((Scope_Between) && (Road_Number >= Scope_Number1) && (Road_Number <= Scope_Number2)) //XX號至XX號
                                {
                                    rtnZIP6 = zip;
                                }
                            }
                        }
                        #endregion
                    }
                }
                else
                {
                    return $"無法正常取得6碼郵遞區號。ziptable筆數={ziptable.Rows.Count}；City={ADDR_City}；Area={ADDR_Area}；Road={ROAD}";
                }

                return $"查詢取得郵遞區號(6) : {rtnZIP6}" + "\r\n" + $"　　　　郵遞區號(3) : {rtnZIP3}" + "\r\n" + $"　　　　縣市區域    : {ADDR_City} {ADDR_Area}" + "\r\n" + $"　　　　地址(路名)  : {strROAD_Spilt}" + "\r\n" + $"　　　　地址(其它)  : {ROAD_Others} ";
            }
            else
            {
                return "看起來沒有存放郵局郵遞區號資訊檔(zip33.txt)耶..你要不要再確認一下?";
            }
        }

        #region 以正規表達式切割地址
        private static bool ParseByRegex_ADDR(string address, out string OUT_ADDR_CITY, out string OUT_ADDR_ZONE, out string OUT_ADDR)
        {
            bool IsParseSuccessed = false;
            OUT_ADDR_CITY = "";
            OUT_ADDR_ZONE = "";
            OUT_ADDR = "";
            string pattern = @"(?<city>(\D{2}[縣市]))(?<district>(\D{1}區))(?<others>.+)";
            string pattern2 = @"(?<city>(\D{2}[縣市]))(?<district>(\D{2}[鄉鎮市區]))(?<others>.+)";
            string pattern3 = @"(?<city>(\D{2}[縣市]))(?<district>(\D{1}區|\D{3}[鄉鎮市區])?)(?<others>(.+))";
            string City = "";
            string District = "";
            string OtherAddress = "";

            Match match = Regex.Match(address, pattern);
            if (match.Success)
            {
                IsParseSuccessed = true;
                City = match.Groups["city"].ToString();
                District = match.Groups["district"].ToString();
                OtherAddress = match.Groups["others"].ToString();
            }

            if (!IsParseSuccessed)
            {
                match = Regex.Match(address, pattern2);
                if (match.Success)
                {
                    IsParseSuccessed = true;
                    City = match.Groups["city"].ToString();
                    District = match.Groups["district"].ToString();
                    OtherAddress = match.Groups["others"].ToString();
                }
            }

            if (!IsParseSuccessed)
            {
                match = Regex.Match(address, pattern3);
                if (match.Success)
                {
                    IsParseSuccessed = true;
                    City = match.Groups["city"].ToString();
                    District = match.Groups["district"].ToString();
                    OtherAddress = match.Groups["others"].ToString();
                }
            }

            if ((City + District).Length > 10)
            {
                OtherAddress = District + OtherAddress;
                District = "";
            }

            if (IsParseSuccessed)
            {
                OUT_ADDR_CITY = City;
                OUT_ADDR_ZONE = City + District;
                OUT_ADDR = OtherAddress;
            }
            else
            {
                OUT_ADDR_ZONE = "";
                OUT_ADDR = address;
            }

            return IsParseSuccessed;
        }

        private static string searchROAD_Others(string ROAD_Others, string keyWord)
        {
            string rtnResult = "";
            if (ROAD_Others.LastIndexOf(keyWord) <= 0)
            {
                return rtnResult;
            }
            ROAD_Others = ROAD_Others.Trim();
            ROAD_Others = ROAD_Others.Replace("０", "0");
            ROAD_Others = ROAD_Others.Replace("１", "1");
            ROAD_Others = ROAD_Others.Replace("２", "2");
            ROAD_Others = ROAD_Others.Replace("３", "3");
            ROAD_Others = ROAD_Others.Replace("４", "4");
            ROAD_Others = ROAD_Others.Replace("５", "5");
            ROAD_Others = ROAD_Others.Replace("６", "6");
            ROAD_Others = ROAD_Others.Replace("７", "7");
            ROAD_Others = ROAD_Others.Replace("８", "8");
            ROAD_Others = ROAD_Others.Replace("９", "9");

            int spilt_index = ROAD_Others.LastIndexOf(keyWord);   //預設文字中斷點
            int result_length = 0;
            if (spilt_index <= 0)
            {
                return rtnResult;
            }
            string numbers = "0123456789- ";   //若文字中斷點遇到這些字，則將中斷點往前移一個字

            while (numbers.Contains(ROAD_Others.Substring(spilt_index - 1, 1))) //逐個字往前找，直到非數字為止
            {
                if (ROAD_Others.Substring(spilt_index - 1, 1) == "-")
                {
                    result_length = 0; //遇到 之 則取得長度歸0
                }
                else
                {
                    result_length++;
                }
                spilt_index = spilt_index - 1;
                if (spilt_index <= 0)
                {
                    break;
                }
            }

            rtnResult = ROAD_Others.Substring(spilt_index, result_length);
            return rtnResult.Trim();
        }
        #endregion

        private static void DebugLog(string Data)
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
}
