/*
* ==============================================================================
*
* FileName: LKLResponse.cs
* Created: 2024/7/9 14:18:00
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
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Response
{
    public class LakalaResponse<T>
    {
        /// <summary>
        /// 返回业务代码
        /// </summary>
        [JsonProperty(PropertyName = "code")]
        public string Code { get; set; }

        /// <summary>
        /// 返回业务代码描述
        /// </summary>
        [JsonProperty(PropertyName = "msg")]
        public string Msg { get; set; }

        /// <summary>
        /// 响应时间  格式yyyyMMddHHmmss
        /// </summary>
        [JsonProperty(PropertyName = "resp_time")]
        public DateTime Time { get; set; }

        /// <summary>
        /// 响应数据
        /// </summary>
        [JsonProperty(PropertyName = "resp_data")]
        public T Data { get; set; }

        /// <summary>
        /// 判断状态码是否成功
        /// </summary>
        public bool IsSuccess => Code == "BBS00000" || Code== "000000";
    }
}
