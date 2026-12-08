/*
* ==============================================================================
*
* FileName: CcssCounterOrderQuery.cs
* Created: 2024/7/13 17:19:29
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
    public class CcssCounterOrderQuery
    {
        /// <summary>
        /// C  商户订单号  12345678
        /// </summary>
        [JsonProperty(PropertyName = "out_order_no")]
        public string OutOrderNo { get; set; }

        /// <summary>
        /// M  银联商户号  822100041120005
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// C  支付订单号  21070211012001970631000383039
        /// </summary>
        [JsonProperty(PropertyName = "pay_order_no")]
        public string PayOrderNo { get; set; }

        /// <summary>
        /// C  渠道号  10
        /// </summary>
        [JsonProperty(PropertyName = "channel_id")]
        public string ChannelId { get; set; }
    }
}
