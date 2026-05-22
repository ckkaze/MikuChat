using System.Text.RegularExpressions;

namespace MikuChat.Utility
{
    public static class ConstKeyword
    {
        /// <summary>
        /// 這是設定在LINE@ MANAGER後台的 關鍵字回應訊息，所以如果符合就不用再回覆了
        /// https://admin-official.line.me
        /// </summary>
        public static string[] AutoreplyKeyword = { "查詢Jira單", "查詢變更集", "座位表" };

        public static string OpenDataKeywordRegex = "^信用卡-";
        public static bool IsOpenData(string InputString)
        {
            return (InputString != string.Empty && Regex.IsMatch(InputString, OpenDataKeywordRegex)) ? true : false;
        }
        public static string OpenDataWeatherKeywordRegex = "^天氣 ";
        public static string OpenDataWeatherKeywordRegex2 = "天氣$";
        public static bool IsOpenDataWeather(string InputString)
        {
            return (InputString != string.Empty && (Regex.IsMatch(InputString, OpenDataWeatherKeywordRegex) || Regex.IsMatch(InputString, OpenDataWeatherKeywordRegex2))) ? true : false;
        }
        public static string OpenDataExchangeRateRegex = "^匯率";
        public static string OpenDataExchangeRateRegex2 = "匯率$";
        public static bool IsOpenDataExchangeRate(string InputString)
        {
            return (InputString != string.Empty && (Regex.IsMatch(InputString, OpenDataExchangeRateRegex) || Regex.IsMatch(InputString, OpenDataExchangeRateRegex2))) ? true : false;
        }
        public static string LookupExtensionNbrKeywordRegex = "^查分機";
        public static string LookupExtensionNbrKeywordRegex2 = "分機$";
        public static bool IsLookupExtensionNbr(string InputString)
        {
            return (InputString != string.Empty && (Regex.IsMatch(InputString, LookupExtensionNbrKeywordRegex) || Regex.IsMatch(InputString, LookupExtensionNbrKeywordRegex2))) ? true : false;
        }
        public static string EarthquakeKeywordRegex = "^地震";
        public static bool IsEarthquake(string InputString)
        {
            return (InputString != string.Empty && (Regex.IsMatch(InputString, EarthquakeKeywordRegex))) ? true : false;
        }
        public static string PbsRoadConditionKeywordRegex = "^路況";
        public static string PbsRoadConditionKeywordRegex2 = "路況$";
        public static bool IsPbsRoadCondition(string InputString)
        {
            return (InputString != string.Empty && (Regex.IsMatch(InputString, PbsRoadConditionKeywordRegex) || Regex.IsMatch(InputString, PbsRoadConditionKeywordRegex2))) ? true : false;
        }
        public static string Zip32KeywordRegex = "^ZIP32";
        public static string ZIP33KeywordRegex = "^ZIP33";
        public static bool IsZip(string InputString)
        {
            return (InputString != string.Empty && (Regex.IsMatch(InputString, Zip32KeywordRegex) || Regex.IsMatch(InputString, ZIP33KeywordRegex))) ? true : false;
        }
    }
}
