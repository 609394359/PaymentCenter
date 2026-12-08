/*
* ==============================================================================
*
* FileName: LamsTradeTradeRefundResponse.cs
* Created: 2024/7/13 18:22:36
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
    [Obsolete("该接口已被弃用，请使用 RfdRefundFrontRefundRequest ")]
    public class LamsTradeTradeRefundResponse
    {
        /// <summary>
        /// 是  拉卡拉退款单号  平台交易单号
        /// </summary>
        [JsonProperty(PropertyName = "log_no")]
        public string LogNo { get; set; }

        /// <summary>
        /// 是  平台交易时间  平台交易时间yyyyMMddHHmmss
        /// </summary>
        [JsonProperty(PropertyName = "trade_time")]
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// 否  商户请求流水号  如果请求中携带，则返回
        /// </summary>
        [JsonProperty(PropertyName = "out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 否  交易金额  单位分，整数数字型字符串
        /// </summary>
        [JsonProperty(PropertyName = "total_amount")]
        public long? TotalAmount { get; set; }

        /// <summary>
        /// 否  实际退款金额  单位分，整数数字型字符串
        /// </summary>
        [JsonProperty(PropertyName = "payer_amount")]
        public long? PayerAmount { get; set; }

        /// <summary>
        /// 否  申请退款金额  单位分，整数数字型字符串
        /// </summary>
        [JsonProperty(PropertyName = "refund_amount")]
        public long? RefundAmount { get; set; }

        /// <summary>
        /// 否  账户端交易订单号  账户端交易订单号
        /// </summary>
        [JsonProperty(PropertyName = "acc_trade_no")]
        public string AccTradeNo { get; set; }

        /// <summary>
        /// 否  原拉卡拉统一交易单号  如果请求中携带，则返回
        /// </summary>
        [JsonProperty(PropertyName = "origin_log_no")]
        public string OriginLogNo { get; set; }

        /// <summary>
        /// 是  原交易拉卡拉交易订单号  如果请求中携带，则返回
        /// </summary>
        [JsonProperty(PropertyName = "origin_trade_no")]
        public string OriginTradeNo { get; set; }

        /// <summary>
        /// 否  原商户请求流水号  如果请求中携带，则返回
        /// </summary>
        [JsonProperty(PropertyName = "origin_out_trade_no")]
        public string OriginOutTradeNo { get; set; }
    }
}
