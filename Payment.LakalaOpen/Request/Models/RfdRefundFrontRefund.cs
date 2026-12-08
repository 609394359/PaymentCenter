/*
* ==============================================================================
*
* FileName: RfdRefundFrontRefund.cs
* Created: 2026/11/6 15:41:58
* Author: yangqingde
* Description: 
*
* ==============================================================================
*/
using Payment.LakalaOpen.Converters;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.LakalaOpen.Request.Models
{
    /// <summary>
    /// 统一退货(新） 退货
    /// https://o.lakala.com/open/document/1826
    /// </summary>
    public class RfdRefundFrontRefund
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
        /// 是  商户请求流水号  商户系统唯一
        /// </summary>
        [JsonProperty(PropertyName = "out_trade_no")]
        public string OutTradeNo { get; set; }

        /// <summary>
        /// 是  退款金额  单位分，整数数字型字符
        /// </summary>
        [JsonProperty(PropertyName = "refund_amount")]
        public long RefundAmount { get; set; }

        /// <summary>
        /// 否  退货原因
        /// </summary>
        [JsonProperty(PropertyName = "refund_reason")]
        public string RefundReason { get; set; }

        /// <summary>
        /// 否  拉卡拉对账单流水号  交易返回的拉卡拉统一交易单号，扫码交易为66开头，POSP交易为年份后两位开头；origin_log_no和origin_trade_no任填其一
        /// </summary>
        [JsonProperty(PropertyName = "origin_log_no")]
        public string OriginLogNo { get; set; }

        /// <summary>
        /// 否  原商户交易流水号  origin_out_trade_no、origin_log_no、origin_trade_no至少一个必填（调用收银台下单接口拉起交易后发起退款时至少要传两个，同时存在时优先级顺序如下：origin_trade_no、origin_log_no、origin_out_trade_no
        /// </summary>
        [JsonProperty(PropertyName = "origin_out_trade_no")]
        public string OriginOutTradeNo { get; set; }

        /// <summary>
        /// 否  原交易拉卡拉交易订单号  下单成功时，返回的扫码系统生成的送往账户方的交易流水号，在微信或支付宝交易信息界面显示为商户订单号；origin_log_no和origin_trade_no任填其一
        /// </summary>
        [JsonProperty(PropertyName = "origin_trade_no")]
        public string OriginTradeNo { get; set; }

        /// <summary>
        /// 是  地址位置信息  地址位置信息
        /// </summary>
        [JsonProperty(PropertyName = "location_info")]
        public LocationInfo LocationInfo { get; set; }

        /// <summary>
        /// 否  退货账户模式  00退货账户余额 05商户余额 06终端余额 30终点账户
        /// </summary>
        [JsonProperty(PropertyName = "refund_acc_mode")]
        public string RefundAccMode { get; set; }

        /// <summary>
        /// 否  交易结果通知地址
        /// </summary>
        [JsonProperty(PropertyName = "notify_url")]
        public string NotifyUrl { get; set; }

        /// <summary>
        /// 否  退货资金状态  00 分账前，01 分账后；分账交易部分退货的情况，需要前端上送交易的分账状态。分账核心，处理部分退货时，根据这个判断，按分账前规则处理，还是分账后规则处理
        /// </summary>
        [JsonProperty(PropertyName = "refund_amt_sts")]
        public string RefundAmtSts { get; set; }

    }
}
