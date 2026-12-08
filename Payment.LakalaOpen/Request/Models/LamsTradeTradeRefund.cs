/*
* ==============================================================================
*
* FileName: LamsTradeTradeRefund.cs
* Created: 2024/7/13 18:22:30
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
    [Obsolete("该接口已被弃用，请使用 RfdRefundFrontRefundRequest ")]
    public class LamsTradeTradeRefund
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
        /// 是  原业务类型  原交易类型:1 银行卡，2 外卡，3 扫码，4 线上
        /// </summary>
        [JsonProperty(PropertyName = "origin_biz_type")]
        public int OriginBizType { get; set; }

        /// <summary>
        /// 是  原交易日期  原交易日期：yyyyMMdd
        /// </summary>
        [JsonProperty(PropertyName = "origin_trade_date")]
        [JsonConverter(typeof(CustomDateTimeConverter), "yyyyMMdd")]
        public DateTime OriginTradeDate { get; set; }

        /// <summary>
        /// 否  拉卡拉对账单流水号  交易返回的拉卡拉统一交易单号，扫码交易为66开头，POSP交易为年份后两位开头；origin_log_no和origin_trade_no任填其一
        /// </summary>
        [JsonProperty(PropertyName = "origin_log_no")]
        public string OriginLogNo { get; set; }

        /// <summary>
        /// 否  原交易拉卡拉交易订单号  下单成功时，返回的扫码系统生成的送往账户方的交易流水号，在微信或支付宝交易信息界面显示为商户订单号；origin_log_no和origin_trade_no任填其一
        /// </summary>
        [JsonProperty(PropertyName = "origin_trade_no")]
        public string OriginTradeNo { get; set; }

        /// <summary>
        /// 否  原交易银行卡号  原交易银行卡号，银行卡退款必填，如无完整卡号可送交易通知时的脱敏卡号如6226****8223
        /// </summary>
        [JsonProperty(PropertyName = "origin_card_no")]
        public string OriginCardNo { get; set; }

        /// <summary>
        /// 否  地址位置信息  地址位置信息
        /// </summary>
        [JsonProperty(PropertyName = "location_info")]
        public LocationInfo LocationInfo { get; set; }

        ///// <summary>
        ///// 否  退款模式  当商户进件时退货模式配置的为 指定模式退货时，该字段有效。00：退货帐户,05：商户余额退货,06：终端余额退 货
        ///// </summary>
        //[JsonProperty(PropertyName = "refund_type")]
        //public int RefundType { get; set; }
    }
}
