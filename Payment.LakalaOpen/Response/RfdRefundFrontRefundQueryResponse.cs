/*
* ==============================================================================
*
* FileName: RfdRefundFrontRefundQueryResponse.cs
* Created: 2026/11/6 16:05:13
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
    /// 统一退货(新） 退货查询
    /// https://o.lakala.com/open/document/1827
    /// 说明：退货请求，收到响应之后，再发起退货查询。对于退货超时的情况，请30s之后再发起退货查询。
    /// </summary>
    public class RfdRefundFrontRefundQueryResponse
    {
        /// <summary>
        /// 是  商户请求流水号
        /// </summary>
        [JsonProperty(PropertyName = "out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 是  平台交易时间  平台交易时间yyyyMMddHHmmss
        /// </summary>
        [JsonProperty(PropertyName = "trade_time")]
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// 是  交易状态  INIT-初始化（查单确认最终结果）；SUCCESS-交易成功；FAIL-交易失败；DEAL-交易处理中/未知（查单确认最终结果）；PROCESSING-交易已受理（过段时间查单确认最终结果）；TIMEOUT-超时未知（查单确认最终结果）；EXCEPTION-异常（失败）；
        /// </summary>
        [JsonProperty(PropertyName = "trade_state")]
        public string TradeState { get; set; }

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
        /// 否  交易金额  单位分，整数数字型字符串
        /// </summary>
        [JsonProperty(PropertyName = "refund_amount")]
        public long? RefundAmount { get; set; }

        /// <summary>
        /// 是  支付方式  00 借记卡 01 贷记卡 02 准贷记卡 银行卡交易返回
        /// </summary>
        [JsonProperty(PropertyName = "pay_mode")]
        public string PayMode { get; set; }

        /// <summary>
        /// 是  卡号  脱敏卡号，前六后四，中间用*替换
        /// </summary>
        [JsonProperty(PropertyName = "crd_no")]
        public string CrdNo { get; set; }

        /// <summary>
        /// 否  钱包类型  微信：WECHAT支付宝：ALIPAY银联：UQRCODEPAY翼支付:BESTPAY苏宁易付宝:SUNING
        /// </summary>
        [JsonProperty(PropertyName = "account_type")]
        public string AccountType { get; set; }

        /// <summary>
        /// 否  付款人实付金额  单位分，整数数字型字符串
        /// </summary>
        [JsonProperty(PropertyName = "payer_amount")]
        public long? PayerAmount { get; set; }

        /// <summary>
        /// 否  账户端结算金额  单位分，整数数字型字符串
        /// </summary>
        [JsonProperty(PropertyName = "acc_settle_amount")]
        public long? AccSettleAmount { get; set; }

        /// <summary>
        /// 否  商户侧优惠金额（账户端）  单位分，整数数字型字符串
        /// </summary>
        [JsonProperty(PropertyName = "acc_mdiscount_amount")]
        public long? AccMdiscountAmount { get; set; }

        /// <summary>
        /// 否  账户端优惠金额  单位分，整数数字型字符串
        /// </summary>
        [JsonProperty(PropertyName = "acc_discount_amount")]
        public long? AccDiscountAmount { get; set; }

        /// <summary>
        /// 否  返回描述信息
        /// </summary>
        [JsonProperty(PropertyName = "channel_ret_desc")]
        public string ChannelRetDesc { get; set; }

        /// <summary>
        /// 否  退款拆单信息
        /// </summary>
        [JsonProperty(PropertyName = "refund_split_info")]
        public List<RfdRefundFrontRefundQueryRelateOutSplitRspInfo> RefundSplitInfo { get; set; }

        /// <summary>
        /// 否  原拉卡拉统一交易单号  如果请求中携带，则返回
        /// </summary>
        [JsonProperty(PropertyName = "origin_log_no")]
        public string OriginLogNo { get; set; }

        /// <summary>
        /// 否  原商户请求流水号  如果请求中携带，则返回
        /// </summary>
        [JsonProperty(PropertyName = "origin_out_trade_no")]
        public string OriginOutTradeNo { get; set; }

        /// <summary>
        /// 是  原交易拉卡拉交易订单号  如果请求中携带，则返回
        /// </summary>
        [JsonProperty(PropertyName = "origin_trade_no")]
        public string OriginTradeNo { get; set; }

        /// <summary>
        /// 是  原交易金额
        /// </summary>
        [JsonProperty(PropertyName = "origin_total_amount")]
        public long? OriginTotalAmount { get; set; }

        /// <summary>
        /// 是  退货模式
        /// </summary>
        [JsonProperty(PropertyName = "refund_type")]
        public string RefundType { get; set; }

        /// <summary>
        /// 否  退款账户类型  收款账户、待结算账户、退货账户描述
        /// </summary>
        [JsonProperty(PropertyName = "acc_type")]
        public string AccType { get; set; }

    }


    public class RfdRefundFrontRefundQueryRelateOutSplitRspInfo
    {
        /// <summary>
        /// 外部子退款交易流水号
        /// </summary>
        [JsonProperty(PropertyName = "out_sub_trade_no")]
        public string OutSubTradeNo { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// 终端号
        /// </summary>
        [JsonProperty(PropertyName = "term_no")]
        public string TermNo { get; set; }

        /// <summary>
        /// 申请退款金额
        /// </summary>
        [JsonProperty(PropertyName = "refund_amount")]
        public long? RefundAmount { get; set; }

        /// <summary>
        /// 拉卡拉子交易流水号
        /// </summary>
        [JsonProperty(PropertyName = "sub_trade_no")]
        public string SubTradeNo { get; set; }

        /// <summary>
        /// 对账单子流水号
        /// </summary>
        [JsonProperty(PropertyName = "sub_log_no")]
        public string SubLogNo { get; set; }

        /// <summary>
        /// 子交易状态
        /// </summary>
        [JsonProperty(PropertyName = "trade_state")]
        public string TradeState { get; set; }

        /// <summary>
        /// 处理结果码
        /// </summary>
        [JsonProperty(PropertyName = "result_code")]
        public string ResultCode { get; set; }

        /// <summary>
        /// 处理描述
        /// </summary>
        [JsonProperty(PropertyName = "result_msg")]
        public string ResultMsg { get; set; }
    }
}