/*
* ==============================================================================
*
* FileName: RfdRefundFrontRefundQuery.cs
* Created: 2026/11/6 16:03:49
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
    /// <summary>
    /// 统一退货(新） 退货查询
    /// https://o.lakala.com/open/document/1827
    /// 说明：退货请求，收到响应之后，再发起退货查询。对于退货超时的情况，请30s之后再发起退货查询。
    /// </summary>
    public class RfdRefundFrontRefundQuery
    {
        /// <summary>
        /// 是  商户号  拉卡拉分配的商户号
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// 是  终端号  拉卡拉分配的终端号
        /// </summary>
        [JsonProperty(PropertyName = "term_no")]
        public string TermNo { get; set; }

        /// <summary>
        /// 否  商户请求流水号  商户系统唯一
        /// </summary>
        [JsonProperty(PropertyName = "out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 否  拉卡拉交易流水号
        /// </summary>
        [JsonProperty(PropertyName = "trade_no")]
        public string TradeNo { get; set; }
    }
}
