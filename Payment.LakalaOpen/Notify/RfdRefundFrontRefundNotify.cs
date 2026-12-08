/*
* ==============================================================================
*
* FileName: RfdRefundFrontRefundNotify.cs
* Created: 2026/11/6 17:14:01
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

namespace Payment.LakalaOpen.Notify
{
    /// <summary>
    /// 统一退货(新） 结果通知
    /// https://o.lakala.com/open/document/1904
    /// </summary>
    public class RfdRefundFrontRefundNotify
    {
        /// <summary>
        /// 是  交易状态  SUCCESS-成功 FAIL-失败
        /// </summary>
        [JsonProperty(PropertyName = "trade_state")]
        public string TradeState { get; set; }

        /// <summary>
        /// 是  商户号
        /// </summary>
        [JsonProperty(PropertyName = "merchant_no")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// 是  终端号
        /// </summary>
        [JsonProperty(PropertyName = "term_no")]
        public string TermNo { get; set; }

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
        /// 否  原交易金额  单位分，整数数字型字符串
        /// </summary>
        [JsonProperty(PropertyName = "origin_total_amount")]
        public long? OriginTotalAmount { get; set; }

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
        /// 否  单品营销附加数据
        /// </summary>
        [JsonProperty(PropertyName = "up_iss_addn_data")]
        public string UpIssAddnData { get; set; }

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
        /// 否  合单拆单域
        /// </summary>
        [JsonProperty(PropertyName = "refund_split_info")]
        public List<RfdRefundFrontRefundNotifySplitInfo> RefundSplitInfo { get; set;}

        /// <summary>
        /// 否  退款账户类型  收款账户、待结算账户、退货账户描述
        /// </summary>
        [JsonProperty(PropertyName = "acc_type")]
        public string AccType { get; set; }

        /// <summary>
        /// 否  交易金额  单位分，整数数字型字符串
        /// </summary>
        [JsonProperty(PropertyName = "total_amount")]
        public long? TotalAmount { get; set; }

        /// <summary>
        ///  交易状态描述
        /// </summary>
        [JsonProperty(PropertyName = "trade_desc")]
        public string TradeDesc { get; set; }

        /// <summary>
        /// 原商户交易流水号
        /// </summary>
        [JsonProperty(PropertyName = "ori_out_trade_no")]
        public string OriOutTradeNo { get; set; }

        /// <summary>
        /// 通知地址
        /// </summary>
        [JsonProperty(PropertyName = "notify_url")]
        public string NotifyUrl { get; set; }

        /// <summary>
        /// 优惠金额
        /// </summary>
        [JsonProperty(PropertyName = "discount_amt")]
        public long? DiscountAmt { get; set; }

        /// <summary>
        /// 商户优惠金额
        /// </summary>
        [JsonProperty(PropertyName = "mcht_discount_amt")]
        public long? MchtDiscountAmt { get; set; }

        /// <summary>
        /// 营销活动名称
        /// </summary>
        [JsonProperty(PropertyName = "activity_nm")]
        public string ActivityNm { get; set; }

        /// <summary>
        /// 营销活动 ID
        /// </summary>
        [JsonProperty(PropertyName = "discount_id")]
        public string DiscountId { get; set; }

        /// <summary>
        /// 子活动明细信息列表  jsonArray字符串
        /// </summary>
        [JsonProperty(PropertyName = "sub_coupon_list")]
        public string SubCouponList { get; set; }

        /// <summary>
        /// 交易拆单信息
        /// </summary>
        [JsonProperty(PropertyName = "split_info")]
        public List<RfdRefundFrontRefundNotifySplitInfo> SplitInfo { get; set; }
    }


    public class RfdRefundFrontRefundNotifySplitInfo
    {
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
        /// 外部子订单号
        /// </summary>
        [JsonProperty(PropertyName = "out_sub_order_no")]
        public string out_sub_order_no { get; set; }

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
        /// 金额
        /// </summary>
        [JsonProperty(PropertyName = "amount")]
        public long? Amount { get; set; }
    }
}
