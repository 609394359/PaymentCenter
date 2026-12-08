/*
* ==============================================================================
*
* FileName: BaseRequest.cs
* Created: 2024/7/13 16:38:32
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Config;
using Payment.LakalaOpen.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Request
{
    public abstract class BaseRequest<TReq, TRes>
    {
        /// <summary>
        /// 接口地址
        /// </summary>
        [JsonIgnore]
        public abstract string Api { get; }

        /// <summary>
        /// 时间戳   接入方交易请求发起的系统时间（秒） long timestamp = System.currentTimeMillis()/1000【必传】
        /// </summary>
        [JsonIgnore]
        public string TimeStamp { get; set; }

        /// <summary>
        /// 随机字符串  12个字符的随机字符串【必传】
        /// </summary>
        [JsonIgnore]
        public string NonceStr { get; set; }

        /// <summary>
        /// 请求时间，格式yyyyMMddHHmmss
        /// </summary>
        [JsonProperty(PropertyName = "req_time")]
        public DateTime Time { get; set; }

        /// <summary>
        /// 版本号3.0
        /// </summary>
        [JsonProperty(PropertyName = "version")]
        public string Version { get; set; }

        /// <summary>
        /// 请求参数 参见各个接口的请求参数格式
        /// </summary>
        [JsonProperty(PropertyName = "req_data")]
        public TReq Data { get; set; }

        /// <summary>
        /// 设置请求参数
        /// </summary>
        public virtual void SetValue(LakalaOptionItem optionItem)
        {
            Time = DateTime.Now;
            Version = "3.0";
            NonceStr = StringUtility.GetNonceStr(12);
            TimeStamp = DateTimeOffset.Now.ToUnixTimeSeconds().ToString();
        }

        /// <summary>
        /// 校验
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public virtual bool Validate(out string msg)
        {
            StringBuilder sb = new StringBuilder();
            bool flag = true;

            if (string.IsNullOrWhiteSpace(TimeStamp))
            {
                sb.Append("TimeStamp 为空，请调用SetValue()设置请求参数；");
                flag = false;
            }
            if (string.IsNullOrWhiteSpace(NonceStr))
            {
                sb.Append("NonceStr 为空，请调用SetValue()设置请求参数；");
                flag = false;
            }
            if (string.IsNullOrWhiteSpace(Version))
            {
                sb.Append("Version 为空，请调用SetValue()设置请求参数；");
                flag = false;
            }

            msg = sb.ToString();
            return flag;
        }
    }
}
