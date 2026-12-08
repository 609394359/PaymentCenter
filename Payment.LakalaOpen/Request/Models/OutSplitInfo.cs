/*
* ==============================================================================
*
* FileName: OutSplitInfo.cs
* Created: 2024/7/13 17:16:16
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
    public class OutSplitInfo
    {
        /// <summary>
        /// M  外部子订单号  商户子订单号
        /// </summary>
        [JsonProperty(PropertyName = "out_sub_order_no")]
        public string OutSubOrderNo { get; set; }

        /// <summary>
        /// M  商户号  拉卡拉分配的银联商户号
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// M  终端号  拉卡拉分配的业务终端号
        /// </summary>
        [JsonProperty(PropertyName = "term_no")]
        public string TermNo { get; set; }

        /// <summary>
        /// M  金额  单位分，整数型字符
        /// </summary>
        [JsonProperty(PropertyName = "amount")]
        public long Amount { get; set; }

        /// <summary>
        /// C  结算类型（合单）  “0”或者空，常规结算方式
        /// </summary>
        [JsonProperty(PropertyName = "settle_type")]
        public string SettleType { get; set; }
    }
}
