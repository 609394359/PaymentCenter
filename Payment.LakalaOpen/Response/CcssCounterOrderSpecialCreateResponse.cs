/*
* ==============================================================================
*
* FileName: CcssCounterOrderSpecialCreateResponse.cs
* Created: 2024/7/12 12:02:05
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
    /// <summary>
    /// 收银台订单创建
    /// http://open.lakala.com/#/home/document/detail?id=283
    /// </summary>
    public class CcssCounterOrderSpecialCreateResponse
    {
        /// <summary>
        /// M  银联商户号
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// M
        /// </summary>
        [JsonProperty(PropertyName = "channel_id")]
        public string ChannelId { get; set; }

        /// <summary>
        /// M  商户订单号
        /// </summary>
        [JsonProperty(PropertyName = "out_order_no")]
        public string OutOrderNo { get; set; }

        /// <summary>
        /// M  创建订单时间  订单系统创建订单的时间，格式yyyyMMddHHmmss
        /// </summary>
        [JsonProperty(PropertyName = "order_create_time")]
        public DateTime OrderCreateTime { get; set; }

        /// <summary>
        /// M  订单有效截至时间  格式yyyyMMddHHmmss
        /// </summary>
        [JsonProperty(PropertyName = "order_efficient_time")]
        public DateTime OrderEfficientTime { get; set; }

        /// <summary>
        /// M  平台订单号
        /// </summary>
        [JsonProperty(PropertyName = "pay_order_no")]
        public string PayOrderNo { get; set; }

        /// <summary>
        /// M  订单金额，单位：分
        /// </summary>
        [JsonProperty(PropertyName = "total_amount")]
        public long TotalAmount { get; set; }

        /// <summary>
        ///  M  收银台地址信息
        /// </summary>
        [JsonProperty(PropertyName = "counter_url")]
        public string CounterUrl { get; set; }
    }
}
