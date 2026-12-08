/*
* ==============================================================================
*
* FileName: RfdRefundFrontRefundResponse.cs
* Created: 2026/11/6 15:42:27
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
    /// 统一退货(新） 退货
    /// https://o.lakala.com/open/document/1826
    /// </summary>
    public class RfdRefundFrontRefundResponse
    {
        /// <summary>
        /// 是  交易状态  INIT-初始化（查单确认最终结果）；SUCCESS-交易成功；FAIL-交易失败；DEAL-交易处理中/未知（查单确认最终结果）；PROCESSING-交易已受理（过段时间查单确认最终结果）；TIMEOUT-超时未知（查单确认最终结果）；EXCEPTION-异常（失败）；
        /// </summary>
        [JsonProperty(PropertyName = "trade_state")]
        public string TradeState { get; set; }

        /// <summary>
        /// 是  退货模式
        /// </summary>
        [JsonProperty(PropertyName = "refund_type")]
        public string RefundType { get; set; }

        /// <summary>
        /// 是  商户号
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// 是  商户请求流水号
        /// </summary>
        [JsonProperty(PropertyName = "out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 是  拉卡拉交易流水号
        /// </summary>
        [JsonProperty(PropertyName = "trade_no")]
        public string TradeNo { get; set; }

        /// <summary>
        /// 是  拉卡拉退款单号  平台交易单号
        /// </summary>
        [JsonProperty(PropertyName = "log_no")]
        public string LogNo { get; set; }

        /// <summary>
        /// 否  账户端交易订单号
        /// </summary>
        [JsonProperty(PropertyName = "acc_trade_no")]
        public string AccTradeNo { get; set; }

        /// <summary>
        /// 否  钱包类型  微信：WECHAT支付宝：ALIPAY银联：UQRCODEPAY翼支付:BESTPAY苏宁易付宝:SUNING
        /// </summary>
        [JsonProperty(PropertyName = "account_type")]
        public string AccountType { get; set; }

        /// <summary>
        /// 否  交易金额  单位分，整数数字型字符串
        /// </summary>
        [JsonProperty(PropertyName = "total_amount")]
        public long? TotalAmount { get; set; }

        /// <summary>
        /// 否  申请退款金额  单位分，整数数字型字符串
        /// </summary>
        [JsonProperty(PropertyName = "refund_amount")]
        public long? RefundAmount { get; set; }

        /// <summary>
        /// 否  实际退款金额  单位分，整数数字型字符串
        /// </summary>
        [JsonProperty(PropertyName = "payer_amount")]
        public long? PayerAmount { get; set; }

        /// <summary>
        /// 是  平台交易时间  平台交易时间yyyyMMddHHmmss
        /// </summary>
        [JsonProperty(PropertyName = "trade_time")]
        public DateTime? TradeTime { get; set; }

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

        /// <summary>
        /// 否  单品营销附加数据
        /// </summary>
        [JsonProperty(PropertyName = "up_iss_add_data")]
        public string UpIssAddData { get; set; }

        /// <summary>
        /// 否  银联优惠信息
        /// </summary>
        [JsonProperty(PropertyName = "up_coupon_info")]
        public string UpCouponInfo { get; set; }

        /// <summary>
        /// 否  出资方信息
        /// </summary>
        [JsonProperty(PropertyName = "trade_info")]
        public string TradeInfo { get; set; }

        /// <summary>
        /// 否  返回描述信息
        /// </summary>
        [JsonProperty(PropertyName = "channel_ret_desc")]
        public string ChannelRetDesc { get; set; }

        /// <summary>
        /// 否  退款账户类型  收款账户、待结算账户、退货账户描述
        /// </summary>
        [JsonProperty(PropertyName = "acc_type")]
        public string AccType { get; set; }
    }
}
