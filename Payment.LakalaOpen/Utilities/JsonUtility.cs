/*
* ==============================================================================
*
* FileName: JsonUtility.cs
* Created: 2024/7/9 16:55:36
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Utilities
{
    internal class JsonUtility
    {
        //序列化请求数据
        public static string Serialize<T>(T request)
        {
            JsonSerializerSettings settings = new JsonSerializerSettings();
            settings.NullValueHandling = NullValueHandling.Ignore;
            settings.DateFormatString = "yyyyMMddHHmmss";
            return JsonConvert.SerializeObject(request, settings);
        }

        //反序列化
        public static T DeserializeObject<T>(string jsonStr)
        {
            JsonSerializerSettings settings = new JsonSerializerSettings();
            settings.NullValueHandling = NullValueHandling.Ignore;
            settings.DateFormatString = "yyyyMMddHHmmss";
            return JsonConvert.DeserializeObject<T>(jsonStr, settings);
        }

        /// <summary>
        /// 解析字符串到数据字典,a="",b="",c=""
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static Dictionary<string, string> DeserializeDict(string str)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>();

            if (string.IsNullOrWhiteSpace(str)) return dict;

            var matchs = Regex.Matches(str, "[^,][\\s\\S]*?\\=\\\"[\\s\\S]*?\\\"");

            foreach (var item in matchs)
            {
                var itemStr = item.ToString();

                var key = Regex.Match(itemStr, "^[\\s\\S]*?\\=").ToString().Trim().Trim('=');
                var val = Regex.Match(itemStr, "\\\"[\\s\\S]*?\\\"").ToString().Trim().Trim('"');

                dict.Add(key, val);
            }

            return dict;
        }
    }
}
