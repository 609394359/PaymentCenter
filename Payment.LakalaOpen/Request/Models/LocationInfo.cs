/*
* ==============================================================================
*
* FileName: LocationInfo.cs
* Created: 2024/7/13 16:03:20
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

namespace Payment.LakalaOpen.Request.Models
{
    public class LocationInfo
    {
        /// <summary>
        /// 请求方IP地址  请求方的IP地址，存在必填，格式如36.45.36.95
        /// </summary>
        [JsonProperty(PropertyName = "request_ip")]
        public string RequestIp { get; set; }

        /// <summary>
        /// 基站信息  客户端设备的基站信息（主扫时基站信息使用该字段）
        /// </summary>
        [JsonProperty(PropertyName = "base_station")]
        public string BaseStation { get; set; }

        /// <summary>
        /// 纬度,经度  商户终端的地理位置，银联二维码交易必填，整体格式：纬度,经度，+表示北纬、东经，-表示南纬、 西经。经度格式 ：1位正负号+3位整数+1位小数点+5位小数；纬度格式：1位正负号+2位整数+1位小数点+6位小数；举例：+31.221345,+121.12345
        /// </summary>
        [JsonProperty(PropertyName = "location")]
        public string Location { get; set; }
    }
}
