/*
* ==============================================================================
*
* FileName: LabsRelationCloseResponse.cs
* Created: 2024/7/13 17:55:58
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
    public class LabsRelationCloseResponse
    {
        /// <summary>
        /// M  原拉卡拉订单号
        /// </summary>
        [JsonProperty(PropertyName = "origin_trade_no")]
        public string OriginTradeNo { get; set; }

        /// <summary>
        /// M  原商户请求流水号
        /// </summary>
        [JsonProperty(PropertyName = "origin_out_trade_no")]
        public string OriginOutTradeNo { get; set; }

        /// <summary>
        /// C  原订单外部订单来源
        /// </summary>
        [JsonProperty(PropertyName = "origin_out_order_source")]
        public string OriginOutOrderSource { get; set; }

        /// <summary>
        /// C  原订单外部商户订单号
        /// </summary>
        [JsonProperty(PropertyName = "origin_out_order_no")]
        public string OriginOutOrderNo { get; set; }

        /// <summary>
        /// M  交易时间  账户端交易时间yyyyMMddHHmmss
        /// </summary>
        [JsonProperty(PropertyName = "trade_time")]
        public DateTime? TradeTime { get; set; }
    }
}
